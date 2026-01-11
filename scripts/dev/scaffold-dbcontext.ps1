<#
scripts/dev/scaffold-dbcontext.ps1

OBJECTIF (DEV reset + DB-first EF Core)
- Reset DEV (DROP SCHEMA ged + DROP __EFMigrationsHistory) pour éliminer les conflits
- Recréer la base "bank-grade" (DDL complet) dans Postgres (schema ged)
- Scaffold DB-first (EF Core) => BankGradeDbContext + Entities
- Créer une migration baseline (no-op) pour gérer des updates ensuite
  (NOTE: --ignore-changes n'est plus supporté par dotnet-ef récent, donc on génère puis on vide Up/Down)
- Appliquer migrations (enregistre la baseline dans __EFMigrationsHistory)
- Support Postgres Local OU Docker

USAGE (Local)
powershell -ExecutionPolicy Bypass -File .\scripts\dev\scaffold-dbcontext.ps1 `
  -RepoRoot . `
  -PostgresMode Local `
  -DbHost localhost -DbPort 5432 `
  -DbName gedbanque -DbUser postgres -DbPassword postgres `
  -AdminUser postgres -AdminPassword postgres `
  -RecreateSchema:$true `
  -AutoMigrate:$true

USAGE (Docker)
powershell -ExecutionPolicy Bypass -File .\scripts\dev\scaffold-dbcontext.ps1 `
  -RepoRoot . `
  -PostgresMode Docker `
  -DbHost localhost -DbPort 5432 `
  -DbName gedbanque -DbUser postgres -DbPassword postgres `
  -AdminUser postgres -AdminPassword postgres `
  -DockerContainerName gedbanque-postgres `
  -DockerImage postgres:16 `
  -RecreateSchema:$true `
  -AutoMigrate:$true
#>

[CmdletBinding()]
param(
  [Parameter(Mandatory = $false)][string]$RepoRoot = ".",

  [Parameter(Mandatory = $false)]
  [ValidateSet("Local","Docker")]
  [string]$PostgresMode = "Local",

  [Parameter(Mandatory = $false)][string]$DbHost = "localhost",
  [Parameter(Mandatory = $false)][int]$DbPort = 5432,
  [Parameter(Mandatory = $false)][string]$DbName = "gedbanque",
  [Parameter(Mandatory = $false)][string]$DbUser = "postgres",
  [Parameter(Mandatory = $false)][string]$DbPassword = "postgres",

  [Parameter(Mandatory = $false)][string]$AdminUser = "postgres",
  [Parameter(Mandatory = $false)][string]$AdminPassword = "postgres",

  # IMPORTANT: true par défaut => supprime schema + EF history (évite conflits)
  [Parameter(Mandatory = $false)][switch]$RecreateSchema = $true,

  # Nettoyage du code généré (évite doublons)
  [Parameter(Mandatory = $false)][switch]$CleanGenerated = $true,

  # Nettoyage bin/obj (recommandé)
  [Parameter(Mandatory = $false)][switch]$DeepClean = $true,

  # Scaffold EF DB-first
  [Parameter(Mandatory = $false)][switch]$Scaffold = $true,

  # Créer migration baseline (no-op)
  [Parameter(Mandatory = $false)][switch]$CreateBaselineMigration = $true,
  [Parameter(Mandatory = $false)][string]$BaselineMigrationName = "BankGradeSchema",

  # Appliquer migrations (enregistre baseline dans __EFMigrationsHistory)
  [Parameter(Mandatory = $false)][switch]$AutoMigrate = $true,

  # Docker-only
  [Parameter(Mandatory = $false)][string]$DockerContainerName = "gedbanque-postgres",
  [Parameter(Mandatory = $false)][string]$DockerImage = "postgres:16"
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

# PS7 only: native stderr shouldn't trigger PowerShell exceptions
if ($PSVersionTable.PSVersion.Major -ge 7) { $PSNativeCommandUseErrorActionPreference = $false }

# --------------------------
# Helpers (safe native exec)
# --------------------------
function Write-Step([string]$msg) { Write-Host $msg -ForegroundColor Cyan }
function Write-Warn([string]$msg) { Write-Host $msg -ForegroundColor Yellow }
function Write-Ok([string]$msg)   { Write-Host $msg -ForegroundColor Green }

function Ensure-Dir([string]$p) {
  if ([string]::IsNullOrWhiteSpace($p)) { return }
  if (!(Test-Path -LiteralPath $p)) { New-Item -ItemType Directory -Force -Path $p | Out-Null }
}

function Remove-IfExists([string]$path) {
  if (Test-Path -LiteralPath $path) { Remove-Item -LiteralPath $path -Recurse -Force }
}

function Set-File([string]$path, [string]$content) {
  $dir = Split-Path $path -Parent
  if ($dir) { Ensure-Dir $dir }
  Set-Content -LiteralPath $path -Value $content -Encoding utf8
}

# Exécute une commande native en tolérant stderr (NOTICE psql, etc.)
# => on se base uniquement sur $LASTEXITCODE.
function Exec([string]$file, [string[]]$arguments) {
  $arguments = @($arguments)
  $cmdLine = "$file " + ($arguments -join " ")
  Write-Step ">> $cmdLine"

  $old = $ErrorActionPreference
  $ErrorActionPreference = "Continue"
  $out = & $file @arguments 2>&1
  $exit = $LASTEXITCODE
  $ErrorActionPreference = $old

  if ($out) { $out | ForEach-Object { Write-Host $_ } }
  if ($exit -ne 0) { throw "Command failed ($exit): $cmdLine`n$($out -join "`n")" }
  return $out
}

function Exec-Capture([string]$file, [string[]]$arguments) {
  $arguments = @($arguments)
  $cmdLine = "$file " + ($arguments -join " ")
  Write-Step ">> $cmdLine"

  $old = $ErrorActionPreference
  $ErrorActionPreference = "Continue"
  $out = & $file @arguments 2>&1
  $exit = $LASTEXITCODE
  $ErrorActionPreference = $old

  if ($exit -ne 0) { throw "Command failed ($exit): $cmdLine`n$($out -join "`n")" }
  return ($out | Out-String)
}

function Find-Exe([string]$name) {
  $cmd = Get-Command $name -ErrorAction SilentlyContinue
  if ($cmd -and $cmd.Source) { return $cmd.Source }
  return $null
}

function Find-DotNet {
  $p = Find-Exe "dotnet"
  if (!$p) { throw "dotnet introuvable. Installe .NET SDK ou ajoute dotnet au PATH." }
  return $p
}

function Find-Psql {
  $cmd = Get-Command psql -ErrorAction SilentlyContinue
  if ($cmd) { return $cmd.Source }

  $base = "C:\Program Files\PostgreSQL"
  if (Test-Path -LiteralPath $base) {
    $dirs = Get-ChildItem -LiteralPath $base -Directory | Sort-Object Name -Descending
    foreach ($d in $dirs) {
      $candidate = Join-Path $d.FullName "bin\psql.exe"
      if (Test-Path -LiteralPath $candidate) { return $candidate }
    }
  }
  throw "psql.exe introuvable. Installe PostgreSQL ou ajoute psql au PATH."
}

function Csproj-HasPackage([string]$csproj, [string]$packageName) {
  if (!(Test-Path -LiteralPath $csproj)) { return $false }
  $xml = Get-Content -LiteralPath $csproj -Raw
  return ($xml -match "PackageReference\s+Include\s*=\s*`"$([regex]::Escape($packageName))`"")
}

function Add-PackageIfMissing([string]$csproj, [string]$package, [string]$version) {
  if (Csproj-HasPackage $csproj $package) { return }
  Exec $dotnetPath @("add", $csproj, "package", $package, "--version", $version) | Out-Null
}

# --------------------------
# Docker helper
# --------------------------
function Docker-EnsurePostgres {
  $docker = Find-Exe "docker"
  if (!$docker) { throw "Docker introuvable. Installe Docker Desktop ou utilise -PostgresMode Local." }

  Exec $docker @("version") | Out-Null

  $exists = Exec-Capture $docker @("ps","-a","--filter","name=$DockerContainerName","--format","{{.Names}}")
  $exists = $exists.Trim()

  if ([string]::IsNullOrWhiteSpace($exists)) {
    Write-Step "Creating docker container '$DockerContainerName' ($DockerImage) ..."
    Exec $docker @(
      "run","-d",
      "--name",$DockerContainerName,
      "-e","POSTGRES_USER=$AdminUser",
      "-e","POSTGRES_PASSWORD=$AdminPassword",
      "-e","POSTGRES_DB=postgres",
      "-p","$DbPort`:5432",
      $DockerImage
    ) | Out-Null
  } else {
    $running = Exec-Capture $docker @("ps","--filter","name=$DockerContainerName","--format","{{.Names}}")
    if ([string]::IsNullOrWhiteSpace($running.Trim())) {
      Write-Step "Starting docker container '$DockerContainerName' ..."
      Exec $docker @("start",$DockerContainerName) | Out-Null
    }
  }

  Write-Step "Waiting for Postgres to be ready (docker) ..."
  for ($i=0; $i -lt 60; $i++) {
    try {
      $null = Exec-Capture $docker @("exec",$DockerContainerName,"pg_isready","-U",$AdminUser,"-d","postgres")
      return
    } catch {
      Start-Sleep -Seconds 1
    }
  }
  throw "Postgres (docker) not ready."
}

function Invoke-Psql([string]$db, [string]$sql, [switch]$Scalar, [string]$asUser, [string]$asPassword) {
  if ([string]::IsNullOrWhiteSpace($asUser)) { $asUser = $AdminUser }
  if ([string]::IsNullOrWhiteSpace($asPassword)) { $asPassword = $AdminPassword }

  if ($PostgresMode -eq "Docker") {
    $docker = Find-Exe "docker"
    if (!$docker) { throw "Docker introuvable." }

    $args = @("exec","-e","PGPASSWORD=$asPassword",$DockerContainerName,"psql","-U",$asUser,"-d",$db,"-v","ON_ERROR_STOP=1")
    if ($Scalar) { $args += @("-t","-A") }
    $args += @("-c",$sql)

    return Exec-Capture $docker $args
  } else {
    $psql = Find-Psql
    $old = $env:PGPASSWORD
    $env:PGPASSWORD = $asPassword
    try {
      $args = @("-h",$DbHost,"-p","$DbPort","-U",$asUser,"-d",$db,"-v","ON_ERROR_STOP=1")
      if ($Scalar) { $args += @("-t","-A") }
      $args += @("-c",$sql)
      return Exec-Capture $psql $args
    } finally {
      $env:PGPASSWORD = $old
    }
  }
}

# --------------------------
# Baseline migration patcher (make Up/Down no-op)
# --------------------------
function Replace-MigrationMethodBody([string]$content, [string]$methodName) {
  $sig = "protected override void $methodName(MigrationBuilder migrationBuilder)"
  $sigIdx = $content.IndexOf($sig, [System.StringComparison]::Ordinal)
  if ($sigIdx -lt 0) { throw "Cannot find method '$methodName' in migration file." }

  $lineStart = $content.LastIndexOf("`n", $sigIdx)
  if ($lineStart -lt 0) { $lineStart = 0 } else { $lineStart++ }
  $methodIndent = $content.Substring($lineStart, $sigIdx - $lineStart)

  $braceStart = $content.IndexOf("{", $sigIdx)
  if ($braceStart -lt 0) { throw "Cannot find opening brace for '$methodName'." }

  $depth = 0
  $braceEnd = -1
  for ($i = $braceStart; $i -lt $content.Length; $i++) {
    $c = $content[$i]
    if ($c -eq "{") { $depth++ }
    elseif ($c -eq "}") {
      $depth--
      if ($depth -eq 0) { $braceEnd = $i; break }
    }
  }
  if ($braceEnd -lt 0) { throw "Cannot find closing brace for '$methodName'." }

  $nl = "`r`n"
  $bodyIndent = $methodIndent + "    "
  $newBlock = "{${nl}${bodyIndent}// Baseline (no-op): schema already applied via SQL${nl}${methodIndent}}"

  return $content.Substring(0, $braceStart) + $newBlock + $content.Substring($braceEnd + 1)
}

function Make-BaselineMigrationNoOp([string]$migrationsDir, [string]$migrationName) {
  if (!(Test-Path -LiteralPath $migrationsDir)) {
    throw "Migrations directory not found: $migrationsDir"
  }

  $main = Get-ChildItem -LiteralPath $migrationsDir -File -Filter "*_$migrationName.cs" |
    Where-Object { $_.Name -notlike "*.Designer.cs" } |
    Sort-Object LastWriteTime -Descending |
    Select-Object -First 1

  if (!$main) {
    # fallback: search by class name in all migration .cs files
    $main = Get-ChildItem -LiteralPath $migrationsDir -File -Filter "*.cs" |
      Where-Object { $_.Name -notlike "*.Designer.cs" -and $_.Name -notlike "*ModelSnapshot.cs" } |
      Where-Object { (Get-Content -LiteralPath $_.FullName -Raw) -match "partial\s+class\s+$([regex]::Escape($migrationName))\b" } |
      Sort-Object LastWriteTime -Descending |
      Select-Object -First 1
  }

  if (!$main) { throw "Migration file for '$migrationName' not found in $migrationsDir" }

  Write-Warn "Patching baseline migration to NO-OP: $($main.FullName)"
  $content = Get-Content -LiteralPath $main.FullName -Raw

  $content = Replace-MigrationMethodBody $content "Up"
  $content = Replace-MigrationMethodBody $content "Down"

  Set-Content -LiteralPath $main.FullName -Value $content -Encoding utf8
}

# --------------------------
# Paths / repo
# --------------------------
$RepoRoot = (Resolve-Path -LiteralPath $RepoRoot).Path
Set-Location -LiteralPath $RepoRoot

$Sln          = "GedBanque.sln"
$InfraCsproj  = "src/GedBanque.Infrastructure/GedBanque.Infrastructure.csproj"
$ApiCsproj    = "src/GedBanque.Api/GedBanque.Api.csproj"

if (!(Test-Path -LiteralPath $Sln))         { throw "Solution introuvable: $Sln" }
if (!(Test-Path -LiteralPath $InfraCsproj)) { throw "Projet introuvable: $InfraCsproj" }
if (!(Test-Path -LiteralPath $ApiCsproj))   { throw "Projet introuvable: $ApiCsproj" }

$dotnetPath = Find-DotNet
Write-Host "Using dotnet: $dotnetPath" -ForegroundColor Yellow
Exec $dotnetPath @("--version") | Out-Null

# Conn string (app)
$ConnApp = "Host=$DbHost;Port=$DbPort;Database=$DbName;Username=$DbUser;Password=$DbPassword;Include Error Detail=true"
$env:GEDBANQUE_CONNECTION = $ConnApp

# --------------------------
# 0) Clean generated artifacts
# --------------------------
if ($CleanGenerated) {
  Write-Step ""
  Write-Step "Cleaning generated artifacts"
  Write-Step "----------------------------"

  Remove-IfExists "src/GedBanque.Infrastructure/Persistence/DbFirst"
  Remove-IfExists "src/GedBanque.Infrastructure/Persistence/Scaffolded"
  Remove-IfExists "src/GedBanque.Infrastructure/Persistence/Migrations"

  # Le fichier qui te casse le build (propriétés inexistantes)
  $badCfg = "src/GedBanque.Infrastructure/Persistence/Configurations/AllConfigurations.cs"
  if (Test-Path -LiteralPath $badCfg) {
    Write-Warn "Removing stale file: $badCfg"
    Remove-Item -LiteralPath $badCfg -Force
  }
}

if ($DeepClean) {
  Write-Step ""
  Write-Step "Deep clean bin/obj"
  Write-Step "------------------"
  Get-ChildItem -Path . -Recurse -Directory -Force |
    Where-Object { $_.Name -in @("bin","obj") } |
    ForEach-Object { try { Remove-Item -LiteralPath $_.FullName -Recurse -Force -ErrorAction SilentlyContinue } catch {} }
}

# --------------------------
# 1) Provision Postgres + schema reset
# --------------------------
Write-Step ""
Write-Step "Postgres provisioning ($PostgresMode)"
Write-Step "-------------------------------------"

if ($PostgresMode -eq "Docker") {
  Docker-EnsurePostgres
  $null = Invoke-Psql -db "postgres" -sql "SELECT 1;" -asUser $AdminUser -asPassword $AdminPassword
} else {
  if ([string]::IsNullOrWhiteSpace($AdminPassword)) {
    throw "AdminPassword est vide (Local). Fournis -AdminPassword pour éviter un prompt interactif."
  }
  $null = Invoke-Psql -db "postgres" -sql "SELECT 1;" -asUser $AdminUser -asPassword $AdminPassword
}

# Ensure role exists (DbUser)
$roleExists = (Invoke-Psql -db "postgres" -sql "SELECT 1 FROM pg_roles WHERE rolname='$DbUser';" -Scalar -asUser $AdminUser -asPassword $AdminPassword).Trim()
if ($roleExists -ne "1") {
  Write-Step "Creating role '$DbUser' ..."
  $null = Invoke-Psql -db "postgres" -sql "CREATE ROLE $DbUser WITH LOGIN PASSWORD '$DbPassword';" -asUser $AdminUser -asPassword $AdminPassword
} else {
  Write-Ok "Role '$DbUser' exists."
}

# Ensure database exists
$dbExists = (Invoke-Psql -db "postgres" -sql "SELECT 1 FROM pg_database WHERE datname='$DbName';" -Scalar -asUser $AdminUser -asPassword $AdminPassword).Trim()
if ($dbExists -ne "1") {
  Write-Step "Creating database '$DbName' owned by '$DbUser' ..."
  $null = Invoke-Psql -db "postgres" -sql "CREATE DATABASE $DbName OWNER $DbUser;" -asUser $AdminUser -asPassword $AdminPassword
}
$null = Invoke-Psql -db "postgres" -sql "GRANT ALL PRIVILEGES ON DATABASE $DbName TO $DbUser;" -asUser $AdminUser -asPassword $AdminPassword

if ($RecreateSchema) {
  Write-Warn "RecreateSchema=ON => DROP SCHEMA ged CASCADE + drop __EFMigrationsHistory (DEV reset)"
  $null = Invoke-Psql -db $DbName -sql "DROP SCHEMA IF EXISTS ged CASCADE;" -asUser $DbUser -asPassword $DbPassword
  $null = Invoke-Psql -db $DbName -sql "DROP TABLE IF EXISTS public.""__EFMigrationsHistory"" CASCADE;" -asUser $DbUser -asPassword $DbPassword
}

$null = Invoke-Psql -db $DbName -sql "CREATE SCHEMA IF NOT EXISTS ged AUTHORIZATION $DbUser;" -asUser $DbUser -asPassword $DbPassword
$null = Invoke-Psql -db $DbName -sql "CREATE EXTENSION IF NOT EXISTS pgcrypto;" -asUser $DbUser -asPassword $DbPassword

# --------------------------
# 2) BANK-GRADE BASELINE DDL (COMPLET)
# --------------------------
Write-Step ""
Write-Step "Applying BANK-GRADE baseline DDL"
Write-Step "--------------------------------"

$BankGradeSql = @'
-- ==========================================================
-- GED Banque - Bank-Grade baseline schema (Postgres)
-- Schema: ged
-- UUID: gen_random_uuid() via pgcrypto
-- IMPORTANT: jsonb columns are created as jsonb (no ALTER cast)
-- ==========================================================

CREATE SCHEMA IF NOT EXISTS ged;
CREATE EXTENSION IF NOT EXISTS pgcrypto;

-- ---------------------------
-- TENANCY
-- ---------------------------
CREATE TABLE ged.banks (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  code text NOT NULL,
  name text NOT NULL,
  created_at timestamptz NOT NULL DEFAULT now(),
  updated_at timestamptz NOT NULL DEFAULT now()
);
CREATE UNIQUE INDEX ux_banks_code ON ged.banks (code);

CREATE TABLE ged.agencies (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  code text NOT NULL,
  name text NOT NULL,
  address text NULL,
  created_at timestamptz NOT NULL DEFAULT now(),
  updated_at timestamptz NOT NULL DEFAULT now()
);
CREATE UNIQUE INDEX ux_agencies_bank_code ON ged.agencies (bank_id, code);
CREATE INDEX ix_agencies_bank ON ged.agencies (bank_id);

CREATE TABLE ged.branches (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  agency_id uuid NOT NULL REFERENCES ged.agencies(id) ON DELETE CASCADE,
  code text NOT NULL,
  name text NOT NULL,
  address text NULL,
  created_at timestamptz NOT NULL DEFAULT now(),
  updated_at timestamptz NOT NULL DEFAULT now()
);
CREATE UNIQUE INDEX ux_branches_agency_code ON ged.branches (agency_id, code);
CREATE INDEX ix_branches_agency ON ged.branches (agency_id);

-- ---------------------------
-- USERS / IAM (Keycloak linkage)
-- ---------------------------
CREATE TABLE ged.user_profiles (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  agency_id uuid NULL REFERENCES ged.agencies(id) ON DELETE SET NULL,
  branch_id uuid NULL REFERENCES ged.branches(id) ON DELETE SET NULL,

  keycloak_user_id text NOT NULL, -- sub (Keycloak)
  username text NULL,
  email text NULL,
  phone text NULL,

  cin text NULL, -- تونس: CIN
  first_name text NULL,
  last_name text NULL,
  locale text NULL DEFAULT 'fr',

  is_active boolean NOT NULL DEFAULT true,

  created_at timestamptz NOT NULL DEFAULT now(),
  updated_at timestamptz NOT NULL DEFAULT now()
);
CREATE UNIQUE INDEX ux_user_profiles_keycloak_user_id ON ged.user_profiles (keycloak_user_id);
CREATE INDEX ix_user_profiles_bank ON ged.user_profiles (bank_id);
CREATE INDEX ix_user_profiles_agency ON ged.user_profiles (agency_id);
CREATE INDEX ix_user_profiles_branch ON ged.user_profiles (branch_id);
CREATE UNIQUE INDEX ux_user_profiles_bank_cin ON ged.user_profiles (bank_id, cin) WHERE cin IS NOT NULL;

CREATE TABLE ged.user_delegations (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  from_user_id uuid NOT NULL REFERENCES ged.user_profiles(id) ON DELETE CASCADE,
  to_user_id uuid NOT NULL REFERENCES ged.user_profiles(id) ON DELETE CASCADE,
  starts_at timestamptz NOT NULL,
  ends_at timestamptz NOT NULL,
  scopes jsonb NOT NULL DEFAULT '{}'::jsonb,
  created_at timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX ix_user_delegations_bank ON ged.user_delegations(bank_id);
CREATE INDEX ix_user_delegations_from ON ged.user_delegations(from_user_id);
CREATE INDEX ix_user_delegations_to ON ged.user_delegations(to_user_id);

CREATE TABLE ged.approval_requests (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  requested_by_user_id uuid NOT NULL REFERENCES ged.user_profiles(id) ON DELETE RESTRICT,
  approved_by_user_id uuid NULL REFERENCES ged.user_profiles(id) ON DELETE SET NULL,

  type text NOT NULL,            -- ex: "HardDelete", "PublishDecision"
  resource_type text NOT NULL,   -- ex: "Document", "LoanFile"
  resource_id uuid NULL,
  status smallint NOT NULL DEFAULT 0, -- 0=pending 1=approved 2=rejected 3=cancelled
  reason text NULL,

  payload_json jsonb NOT NULL DEFAULT '{}'::jsonb,

  created_at timestamptz NOT NULL DEFAULT now(),
  decided_at timestamptz NULL
);
CREATE INDEX ix_approval_requests_bank ON ged.approval_requests(bank_id);
CREATE INDEX ix_approval_requests_status ON ged.approval_requests(status);

-- ---------------------------
-- AUDIT
-- ---------------------------
CREATE TABLE ged.audit_events (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,

  actor_user_id uuid NULL REFERENCES ged.user_profiles(id) ON DELETE SET NULL,
  actor_keycloak_id text NULL,
  action text NOT NULL,
  entity_type text NULL,
  entity_id uuid NULL,

  occurred_at timestamptz NOT NULL DEFAULT now(),
  ip inet NULL,
  user_agent text NULL,
  correlation_id uuid NULL,

  details_json jsonb NOT NULL DEFAULT '{}'::jsonb
);
CREATE INDEX ix_audit_events_bank ON ged.audit_events(bank_id);
CREATE INDEX ix_audit_events_entity ON ged.audit_events(entity_type, entity_id);
CREATE INDEX ix_audit_events_occurred ON ged.audit_events(occurred_at);

-- ---------------------------
-- CASE MANAGEMENT
-- ---------------------------
CREATE TABLE ged.case_files (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  agency_id uuid NULL REFERENCES ged.agencies(id) ON DELETE SET NULL,
  branch_id uuid NULL REFERENCES ged.branches(id) ON DELETE SET NULL,

  case_type smallint NOT NULL DEFAULT 0,  -- 0=generic 1=loan 2=kyc 3=request ...
  reference text NULL,
  title text NULL,

  customer_cif text NULL,
  customer_cin text NULL,

  status smallint NOT NULL DEFAULT 0, -- 0=open 1=in_progress 2=closed 3=archived
  owner_user_id uuid NULL REFERENCES ged.user_profiles(id) ON DELETE SET NULL,

  created_at timestamptz NOT NULL DEFAULT now(),
  updated_at timestamptz NOT NULL DEFAULT now(),
  closed_at timestamptz NULL
);
CREATE INDEX ix_case_files_bank ON ged.case_files(bank_id);
CREATE INDEX ix_case_files_customer_cif ON ged.case_files(customer_cif);
CREATE INDEX ix_case_files_customer_cin ON ged.case_files(customer_cin);

CREATE TABLE ged.case_timeline_events (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  case_file_id uuid NOT NULL REFERENCES ged.case_files(id) ON DELETE CASCADE,
  event_type text NOT NULL,
  message text NULL,
  data_json jsonb NOT NULL DEFAULT '{}'::jsonb,
  created_at timestamptz NOT NULL DEFAULT now(),
  created_by_user_id uuid NULL REFERENCES ged.user_profiles(id) ON DELETE SET NULL
);
CREATE INDEX ix_case_timeline_case ON ged.case_timeline_events(case_file_id);
CREATE INDEX ix_case_timeline_created ON ged.case_timeline_events(created_at);

-- ---------------------------
-- GED CORE (Documents)
-- ---------------------------
CREATE TABLE ged.documents (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  case_file_id uuid NULL REFERENCES ged.case_files(id) ON DELETE SET NULL,

  document_type smallint NOT NULL DEFAULT 0,
  title text NULL,
  status smallint NOT NULL DEFAULT 0, -- 0=draft 1=active 2=archived 3=deleted

  owner_user_id uuid NULL REFERENCES ged.user_profiles(id) ON DELETE SET NULL,
  confidentiality_level smallint NOT NULL DEFAULT 0, -- 0=normal 1=restricted 2=secret

  current_version_id uuid NULL, -- FK added after versions table

  created_at timestamptz NOT NULL DEFAULT now(),
  updated_at timestamptz NOT NULL DEFAULT now(),
  deleted_at timestamptz NULL
);
CREATE INDEX ix_documents_bank ON ged.documents(bank_id);
CREATE INDEX ix_documents_case ON ged.documents(case_file_id);

CREATE TABLE ged.document_versions (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  document_id uuid NOT NULL REFERENCES ged.documents(id) ON DELETE CASCADE,

  version_number int NOT NULL,
  storage_provider smallint NOT NULL DEFAULT 0, -- 0=local 1=s3/minio
  storage_key text NOT NULL,

  file_name text NOT NULL,
  mime_type text NOT NULL,
  file_size bigint NOT NULL,
  sha256 text NOT NULL,

  is_text_pdf boolean NOT NULL DEFAULT false,
  ocr_status smallint NOT NULL DEFAULT 0,        -- 0=none 1=pending 2=done 3=failed
  extraction_status smallint NOT NULL DEFAULT 0, -- 0=none 1=pending 2=done 3=failed

  created_at timestamptz NOT NULL DEFAULT now(),
  created_by_user_id uuid NULL REFERENCES ged.user_profiles(id) ON DELETE SET NULL,

  metadata_json jsonb NOT NULL DEFAULT '{}'::jsonb
);
CREATE UNIQUE INDEX ux_document_versions_doc_ver ON ged.document_versions(document_id, version_number);
CREATE INDEX ix_document_versions_doc ON ged.document_versions(document_id);

ALTER TABLE ged.documents
  ADD CONSTRAINT fk_documents_current_version
  FOREIGN KEY (current_version_id) REFERENCES ged.document_versions(id) ON DELETE SET NULL;

CREATE TABLE ged.document_tags (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  name text NOT NULL,
  color text NULL,
  created_at timestamptz NOT NULL DEFAULT now()
);
CREATE UNIQUE INDEX ux_document_tags_bank_name ON ged.document_tags(bank_id, name);

CREATE TABLE ged.document_tag_links (
  document_id uuid NOT NULL REFERENCES ged.documents(id) ON DELETE CASCADE,
  tag_id uuid NOT NULL REFERENCES ged.document_tags(id) ON DELETE CASCADE,
  PRIMARY KEY (document_id, tag_id)
);

CREATE TABLE ged.document_metadata (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  document_id uuid NOT NULL REFERENCES ged.documents(id) ON DELETE CASCADE,
  key text NOT NULL,
  value_text text NULL,
  value_number numeric(24,6) NULL,
  value_date date NULL,
  value_json jsonb NULL,
  created_at timestamptz NOT NULL DEFAULT now()
);
CREATE UNIQUE INDEX ux_document_metadata_doc_key ON ged.document_metadata(document_id, key);

CREATE TABLE ged.document_access_logs (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  document_id uuid NOT NULL REFERENCES ged.documents(id) ON DELETE CASCADE,
  version_id uuid NULL REFERENCES ged.document_versions(id) ON DELETE SET NULL,
  user_id uuid NULL REFERENCES ged.user_profiles(id) ON DELETE SET NULL,
  action smallint NOT NULL, -- 0=view 1=download 2=update 3=delete 4=share
  occurred_at timestamptz NOT NULL DEFAULT now(),
  ip inet NULL,
  user_agent text NULL,
  details_json jsonb NOT NULL DEFAULT '{}'::jsonb
);
CREATE INDEX ix_doc_access_bank ON ged.document_access_logs(bank_id);
CREATE INDEX ix_doc_access_doc ON ged.document_access_logs(document_id);
CREATE INDEX ix_doc_access_time ON ged.document_access_logs(occurred_at);

CREATE TABLE ged.document_share_links (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  document_id uuid NOT NULL REFERENCES ged.documents(id) ON DELETE CASCADE,
  token text NOT NULL,
  expires_at timestamptz NULL,
  max_downloads int NULL,
  downloads int NOT NULL DEFAULT 0,
  watermark_text text NULL,
  created_by_user_id uuid NULL REFERENCES ged.user_profiles(id) ON DELETE SET NULL,
  created_at timestamptz NOT NULL DEFAULT now(),
  revoked_at timestamptz NULL
);
CREATE UNIQUE INDEX ux_document_share_links_token ON ged.document_share_links(token);
CREATE INDEX ix_document_share_links_doc ON ged.document_share_links(document_id);

CREATE TABLE ged.document_checkouts (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  document_id uuid NOT NULL UNIQUE REFERENCES ged.documents(id) ON DELETE CASCADE,
  checked_out_by_user_id uuid NOT NULL REFERENCES ged.user_profiles(id) ON DELETE RESTRICT,
  checked_out_at timestamptz NOT NULL DEFAULT now(),
  expires_at timestamptz NULL
);

-- ---------------------------
-- PREVIEW / THUMBNAILS
-- ---------------------------
CREATE TABLE ged.document_previews (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  document_version_id uuid NOT NULL UNIQUE REFERENCES ged.document_versions(id) ON DELETE CASCADE,
  pages int NOT NULL DEFAULT 0,
  preview_status smallint NOT NULL DEFAULT 0, -- 0=pending 1=ready 2=failed
  created_at timestamptz NOT NULL DEFAULT now(),
  updated_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE ged.document_preview_pages (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  document_preview_id uuid NOT NULL REFERENCES ged.document_previews(id) ON DELETE CASCADE,
  page_number int NOT NULL,
  storage_key text NOT NULL,
  width int NULL,
  height int NULL,
  created_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE (document_preview_id, page_number)
);

-- ---------------------------
-- OCR + EXTRACTION + QUALITY
-- ---------------------------
CREATE TABLE ged.ocr_results (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  document_version_id uuid NOT NULL UNIQUE REFERENCES ged.document_versions(id) ON DELETE CASCADE,
  language text NULL, -- fr/ar/en...
  engine text NULL,
  text_content text NULL,
  confidence numeric(5,2) NULL,
  created_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE ged.extraction_results (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  document_version_id uuid NOT NULL REFERENCES ged.document_versions(id) ON DELETE CASCADE,
  extractor_version text NULL,
  status smallint NOT NULL DEFAULT 0, -- 0=pending 1=done 2=failed
  created_at timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX ix_extraction_results_version ON ged.extraction_results(document_version_id);

CREATE TABLE ged.extraction_fields (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  extraction_result_id uuid NOT NULL REFERENCES ged.extraction_results(id) ON DELETE CASCADE,
  field_key text NOT NULL,     -- ex: CIN_NUMBER, IBAN, MRZ...
  field_label text NULL,
  value_text text NULL,
  value_json jsonb NULL,
  confidence numeric(5,2) NULL,
  page_number int NULL,
  bbox_json jsonb NULL,        -- {x,y,w,h}
  created_at timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX ix_extraction_fields_result ON ged.extraction_fields(extraction_result_id);
CREATE INDEX ix_extraction_fields_key ON ged.extraction_fields(field_key);

CREATE TABLE ged.scan_quality_assessments (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  document_version_id uuid NOT NULL UNIQUE REFERENCES ged.document_versions(id) ON DELETE CASCADE,
  blur_score numeric(5,2) NULL,
  angle_degrees numeric(6,2) NULL,
  contrast_score numeric(5,2) NULL,
  overall_score numeric(5,2) NULL,
  passed boolean NOT NULL DEFAULT true,
  details_json jsonb NOT NULL DEFAULT '{}'::jsonb,
  created_at timestamptz NOT NULL DEFAULT now()
);

-- ---------------------------
-- INGEST (email/zip/scan)
-- ---------------------------
CREATE TABLE ged.ingest_jobs (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  source_type smallint NOT NULL, -- 0=upload 1=email 2=zip 3=scan
  status smallint NOT NULL DEFAULT 0, -- 0=pending 1=running 2=done 3=failed
  created_by_user_id uuid NULL REFERENCES ged.user_profiles(id) ON DELETE SET NULL,
  data_json jsonb NOT NULL DEFAULT '{}'::jsonb,
  created_at timestamptz NOT NULL DEFAULT now(),
  started_at timestamptz NULL,
  finished_at timestamptz NULL
);
CREATE INDEX ix_ingest_jobs_bank ON ged.ingest_jobs(bank_id);
CREATE INDEX ix_ingest_jobs_status ON ged.ingest_jobs(status);

CREATE TABLE ged.ingest_items (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  ingest_job_id uuid NOT NULL REFERENCES ged.ingest_jobs(id) ON DELETE CASCADE,
  original_name text NOT NULL,
  mime_type text NULL,
  size bigint NULL,
  status smallint NOT NULL DEFAULT 0, -- 0=pending 1=ingested 2=rejected 3=failed
  document_id uuid NULL REFERENCES ged.documents(id) ON DELETE SET NULL,
  errors_json jsonb NOT NULL DEFAULT '{}'::jsonb,
  created_at timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX ix_ingest_items_job ON ged.ingest_items(ingest_job_id);

CREATE TABLE ged.email_messages (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  ingest_job_id uuid NOT NULL REFERENCES ged.ingest_jobs(id) ON DELETE CASCADE,
  message_id text NULL,
  from_address text NULL,
  to_addresses text NULL,
  subject text NULL,
  received_at timestamptz NULL,
  raw_storage_key text NULL,
  created_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE ged.zip_archives (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  ingest_job_id uuid NOT NULL REFERENCES ged.ingest_jobs(id) ON DELETE CASCADE,
  archive_name text NOT NULL,
  raw_storage_key text NOT NULL,
  entries int NULL,
  created_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE ged.scan_sessions (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  ingest_job_id uuid NOT NULL REFERENCES ged.ingest_jobs(id) ON DELETE CASCADE,
  device_id text NULL,
  device_type text NULL, -- TWAIN/WIA/CAMERA
  operator_user_id uuid NULL REFERENCES ged.user_profiles(id) ON DELETE SET NULL,
  created_at timestamptz NOT NULL DEFAULT now()
);

-- ---------------------------
-- SEARCH INDEXING (OpenSearch)
-- ---------------------------
CREATE TABLE ged.indexing_jobs (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  status smallint NOT NULL DEFAULT 0, -- 0=pending 1=running 2=done 3=failed
  created_at timestamptz NOT NULL DEFAULT now(),
  started_at timestamptz NULL,
  finished_at timestamptz NULL,
  error text NULL
);

CREATE TABLE ged.document_index_entries (
  document_id uuid PRIMARY KEY REFERENCES ged.documents(id) ON DELETE CASCADE,
  version_id uuid NULL REFERENCES ged.document_versions(id) ON DELETE SET NULL,
  indexed_at timestamptz NULL,
  index_status smallint NOT NULL DEFAULT 0, -- 0=pending 1=indexed 2=failed
  opensearch_id text NULL,
  content_hash text NULL
);

-- ---------------------------
-- LOANS
-- ---------------------------
CREATE TABLE ged.loan_product_templates (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  code text NOT NULL,
  name text NOT NULL,
  description text NULL,
  sla_days int NULL,
  created_at timestamptz NOT NULL DEFAULT now()
);
CREATE UNIQUE INDEX ux_loan_templates_bank_code ON ged.loan_product_templates(bank_id, code);

CREATE TABLE ged.loan_required_documents (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  template_id uuid NOT NULL REFERENCES ged.loan_product_templates(id) ON DELETE CASCADE,
  document_type smallint NOT NULL,
  is_mandatory boolean NOT NULL DEFAULT true,
  rules_json jsonb NOT NULL DEFAULT '{}'::jsonb,
  sort_order int NOT NULL DEFAULT 0
);
CREATE INDEX ix_loan_required_docs_template ON ged.loan_required_documents(template_id);

CREATE TABLE ged.loan_files (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  case_file_id uuid NOT NULL UNIQUE REFERENCES ged.case_files(id) ON DELETE CASCADE,
  template_id uuid NULL REFERENCES ged.loan_product_templates(id) ON DELETE SET NULL,

  customer_cif text NULL,
  amount numeric(18,3) NULL,
  currency text NULL DEFAULT 'TND',

  status smallint NOT NULL DEFAULT 0, -- 0=draft 1=submitted 2=kyc 3=risk 4=committee 5=contracting 6=disbursed 7=closed
  submitted_at timestamptz NULL,

  created_at timestamptz NOT NULL DEFAULT now(),
  updated_at timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX ix_loan_files_bank ON ged.loan_files(bank_id);
CREATE INDEX ix_loan_files_status ON ged.loan_files(status);

CREATE TABLE ged.loan_checklist_items (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  loan_file_id uuid NOT NULL REFERENCES ged.loan_files(id) ON DELETE CASCADE,
  requirement_id uuid NULL REFERENCES ged.loan_required_documents(id) ON DELETE SET NULL,
  status smallint NOT NULL DEFAULT 0, -- 0=missing 1=ok 2=invalid 3=waived
  notes text NULL,
  updated_at timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX ix_loan_checklist_loan ON ged.loan_checklist_items(loan_file_id);

CREATE TABLE ged.loan_workflow_steps (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  loan_file_id uuid NOT NULL REFERENCES ged.loan_files(id) ON DELETE CASCADE,
  step_key text NOT NULL, -- Draft/Submitted/Kyc/Risk/Committee/...
  status smallint NOT NULL DEFAULT 0, -- 0=pending 1=running 2=done 3=blocked 4=failed
  started_at timestamptz NULL,
  finished_at timestamptz NULL,
  assigned_to_user_id uuid NULL REFERENCES ged.user_profiles(id) ON DELETE SET NULL,
  data_json jsonb NOT NULL DEFAULT '{}'::jsonb
);
CREATE INDEX ix_loan_steps_loan ON ged.loan_workflow_steps(loan_file_id);
CREATE INDEX ix_loan_steps_key ON ged.loan_workflow_steps(step_key);

CREATE TABLE ged.loan_guarantees (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  loan_file_id uuid NOT NULL REFERENCES ged.loan_files(id) ON DELETE CASCADE,
  type smallint NOT NULL, -- 0=mortgage 1=guarantee 2=pledge ...
  details_json jsonb NOT NULL DEFAULT '{}'::jsonb,
  due_date date NULL,
  released_at date NULL
);
CREATE INDEX ix_loan_guarantees_loan ON ged.loan_guarantees(loan_file_id);

CREATE TABLE ged.loan_committee_meetings (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  meeting_date date NOT NULL,
  title text NULL,
  status smallint NOT NULL DEFAULT 0, -- 0=planned 1=ongoing 2=closed
  created_at timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX ix_committee_meetings_bank ON ged.loan_committee_meetings(bank_id);

CREATE TABLE ged.loan_committee_agenda_items (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  meeting_id uuid NOT NULL REFERENCES ged.loan_committee_meetings(id) ON DELETE CASCADE,
  loan_file_id uuid NOT NULL REFERENCES ged.loan_files(id) ON DELETE CASCADE,
  sort_order int NOT NULL DEFAULT 0
);
CREATE UNIQUE INDEX ux_committee_agenda_meeting_loan ON ged.loan_committee_agenda_items(meeting_id, loan_file_id);

CREATE TABLE ged.loan_committee_decisions (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  meeting_id uuid NOT NULL REFERENCES ged.loan_committee_meetings(id) ON DELETE CASCADE,
  loan_file_id uuid NOT NULL REFERENCES ged.loan_files(id) ON DELETE CASCADE,
  decision smallint NOT NULL, -- 0=approved 1=adjourned 2=rejected
  reasons text NULL,
  decided_by_user_id uuid NULL REFERENCES ged.user_profiles(id) ON DELETE SET NULL,
  decided_at timestamptz NOT NULL DEFAULT now(),
  minutes_document_id uuid NULL REFERENCES ged.documents(id) ON DELETE SET NULL
);
CREATE UNIQUE INDEX ux_committee_decision_meeting_loan ON ged.loan_committee_decisions(meeting_id, loan_file_id);

CREATE TABLE ged.loan_contract_packets (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  loan_file_id uuid NOT NULL REFERENCES ged.loan_files(id) ON DELETE CASCADE,
  status smallint NOT NULL DEFAULT 0, -- 0=pending 1=generated 2=signed 3=archived
  generated_at timestamptz NULL,
  document_id uuid NULL REFERENCES ged.documents(id) ON DELETE SET NULL
);

CREATE TABLE ged.e_signature_requests (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  loan_file_id uuid NOT NULL REFERENCES ged.loan_files(id) ON DELETE CASCADE,
  provider text NULL,
  external_id text NULL,
  status smallint NOT NULL DEFAULT 0, -- 0=pending 1=sent 2=completed 3=failed
  requested_at timestamptz NOT NULL DEFAULT now(),
  completed_at timestamptz NULL,
  payload_json jsonb NOT NULL DEFAULT '{}'::jsonb
);

-- ---------------------------
-- KYC / COMPLIANCE
-- ---------------------------
CREATE TABLE ged.kyc_profiles (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  case_file_id uuid NOT NULL UNIQUE REFERENCES ged.case_files(id) ON DELETE CASCADE,
  customer_cif text NULL,
  customer_cin text NULL,
  risk_level smallint NOT NULL DEFAULT 0, -- 0=low 1=med 2=high
  status smallint NOT NULL DEFAULT 0, -- 0=draft 1=validated 2=locked 3=expired
  created_at timestamptz NOT NULL DEFAULT now(),
  updated_at timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX ix_kyc_profiles_bank ON ged.kyc_profiles(bank_id);
CREATE INDEX ix_kyc_profiles_cin ON ged.kyc_profiles(customer_cin);

CREATE TABLE ged.kyc_identity_documents (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  kyc_profile_id uuid NOT NULL REFERENCES ged.kyc_profiles(id) ON DELETE CASCADE,
  doc_type smallint NOT NULL, -- 0=CIN 1=passport 2=residence ...
  number text NULL,           -- CIN number
  issued_by text NULL,
  issue_date date NULL,
  expiry_date date NULL,
  document_id uuid NULL REFERENCES ged.documents(id) ON DELETE SET NULL,
  created_at timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX ix_kyc_id_docs_profile ON ged.kyc_identity_documents(kyc_profile_id);

CREATE TABLE ged.kyc_screening_hits (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  kyc_profile_id uuid NOT NULL REFERENCES ged.kyc_profiles(id) ON DELETE CASCADE,
  source text NULL, -- sanctions/blacklist provider
  hit_score numeric(5,2) NULL,
  matched_name text NULL,
  details_json jsonb NOT NULL DEFAULT '{}'::jsonb,
  created_at timestamptz NOT NULL DEFAULT now(),
  resolved_at timestamptz NULL,
  resolved_by_user_id uuid NULL REFERENCES ged.user_profiles(id) ON DELETE SET NULL
);

CREATE TABLE ged.kyc_locks (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  kyc_profile_id uuid NOT NULL UNIQUE REFERENCES ged.kyc_profiles(id) ON DELETE CASCADE,
  locked_by_user_id uuid NOT NULL REFERENCES ged.user_profiles(id) ON DELETE RESTRICT,
  locked_at timestamptz NOT NULL DEFAULT now(),
  reason text NULL
);

CREATE TABLE ged.kyc_access_logs (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  kyc_profile_id uuid NOT NULL REFERENCES ged.kyc_profiles(id) ON DELETE CASCADE,
  user_id uuid NULL REFERENCES ged.user_profiles(id) ON DELETE SET NULL,
  purpose text NULL,
  occurred_at timestamptz NOT NULL DEFAULT now(),
  ip inet NULL,
  user_agent text NULL
);
CREATE INDEX ix_kyc_access_profile ON ged.kyc_access_logs(kyc_profile_id);
CREATE INDEX ix_kyc_access_time ON ged.kyc_access_logs(occurred_at);

-- ---------------------------
-- NOTIFICATIONS
-- ---------------------------
CREATE TABLE ged.notification_templates (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  key text NOT NULL,
  channel smallint NOT NULL, -- 0=inapp 1=email 2=sms 3=push 4=webhook
  locale text NOT NULL DEFAULT 'fr',
  subject text NULL,
  body text NOT NULL,
  created_at timestamptz NOT NULL DEFAULT now()
);
CREATE UNIQUE INDEX ux_notif_templates_key ON ged.notification_templates(bank_id, key, channel, locale);

CREATE TABLE ged.notification_preferences (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  user_id uuid NOT NULL REFERENCES ged.user_profiles(id) ON DELETE CASCADE,
  channel smallint NOT NULL,
  is_enabled boolean NOT NULL DEFAULT true,
  created_at timestamptz NOT NULL DEFAULT now(),
  updated_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE (user_id, channel)
);

CREATE TABLE ged.notification_messages (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  user_id uuid NULL REFERENCES ged.user_profiles(id) ON DELETE SET NULL,
  channel smallint NOT NULL,
  template_key text NULL,
  subject text NULL,
  body text NOT NULL,
  data_json jsonb NOT NULL DEFAULT '{}'::jsonb,
  status smallint NOT NULL DEFAULT 0, -- 0=pending 1=sent 2=failed 3=cancelled
  scheduled_at timestamptz NULL,
  sent_at timestamptz NULL,
  created_at timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX ix_notif_messages_bank ON ged.notification_messages(bank_id);
CREATE INDEX ix_notif_messages_status ON ged.notification_messages(status);

CREATE TABLE ged.notification_attempts (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  message_id uuid NOT NULL REFERENCES ged.notification_messages(id) ON DELETE CASCADE,
  attempt_no int NOT NULL DEFAULT 1,
  status smallint NOT NULL DEFAULT 0, -- 0=try 1=ok 2=fail
  provider_response text NULL,
  error text NULL,
  created_at timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX ix_notif_attempts_message ON ged.notification_attempts(message_id);

CREATE TABLE ged.notification_rules (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  key text NOT NULL,
  rule_json jsonb NOT NULL DEFAULT '{}'::jsonb,
  is_active boolean NOT NULL DEFAULT true,
  created_at timestamptz NOT NULL DEFAULT now()
);
CREATE UNIQUE INDEX ux_notif_rules_bank_key ON ged.notification_rules(bank_id, key);

CREATE TABLE ged.notification_digests (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  user_id uuid NULL REFERENCES ged.user_profiles(id) ON DELETE SET NULL,
  period smallint NOT NULL, -- 0=daily 1=weekly
  locale text NOT NULL DEFAULT 'fr',
  status smallint NOT NULL DEFAULT 0, -- 0=pending 1=sent 2=failed
  window_start timestamptz NOT NULL,
  window_end timestamptz NOT NULL,
  created_at timestamptz NOT NULL DEFAULT now(),
  sent_at timestamptz NULL
);

-- ---------------------------
-- RETENTION / RECORDS MANAGEMENT
-- ---------------------------
CREATE TABLE ged.retention_policies (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  code text NOT NULL,
  name text NOT NULL,
  is_active boolean NOT NULL DEFAULT true,
  created_at timestamptz NOT NULL DEFAULT now()
);
CREATE UNIQUE INDEX ux_retention_policies_bank_code ON ged.retention_policies(bank_id, code);

CREATE TABLE ged.retention_rules (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  policy_id uuid NOT NULL REFERENCES ged.retention_policies(id) ON DELETE CASCADE,
  applies_to_entity text NOT NULL, -- "Document", "CaseFile", ...
  filter_json jsonb NOT NULL DEFAULT '{}'::jsonb,
  retention_days int NOT NULL,
  event_trigger text NULL, -- "Created", "Closed", "Signed", ...
  created_at timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX ix_retention_rules_policy ON ged.retention_rules(policy_id);

CREATE TABLE ged.record_states (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  entity_type text NOT NULL,
  entity_id uuid NOT NULL,
  state smallint NOT NULL DEFAULT 0, -- 0=active 1=archived 2=pending_disposal 3=disposed
  state_changed_at timestamptz NOT NULL DEFAULT now(),
  policy_id uuid NULL REFERENCES ged.retention_policies(id) ON DELETE SET NULL,
  next_action_at timestamptz NULL,
  created_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE (entity_type, entity_id)
);
CREATE INDEX ix_record_states_bank ON ged.record_states(bank_id);
CREATE INDEX ix_record_states_state ON ged.record_states(state);

CREATE TABLE ged.legal_holds (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  reason text NOT NULL,
  created_by_user_id uuid NULL REFERENCES ged.user_profiles(id) ON DELETE SET NULL,
  created_at timestamptz NOT NULL DEFAULT now(),
  released_at timestamptz NULL
);

CREATE TABLE ged.legal_hold_items (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  legal_hold_id uuid NOT NULL REFERENCES ged.legal_holds(id) ON DELETE CASCADE,
  entity_type text NOT NULL,
  entity_id uuid NOT NULL
);
CREATE INDEX ix_legal_hold_items_hold ON ged.legal_hold_items(legal_hold_id);

CREATE TABLE ged.disposal_jobs (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NOT NULL REFERENCES ged.banks(id) ON DELETE CASCADE,
  status smallint NOT NULL DEFAULT 0, -- 0=pending 1=running 2=done 3=failed
  created_at timestamptz NOT NULL DEFAULT now(),
  run_at timestamptz NULL,
  completed_at timestamptz NULL,
  summary_json jsonb NOT NULL DEFAULT '{}'::jsonb
);

CREATE TABLE ged.disposal_certificates (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  disposal_job_id uuid NOT NULL REFERENCES ged.disposal_jobs(id) ON DELETE CASCADE,
  certificate_no text NOT NULL,
  pdf_document_id uuid NULL REFERENCES ged.documents(id) ON DELETE SET NULL,
  sha256 text NULL,
  created_at timestamptz NOT NULL DEFAULT now()
);
CREATE UNIQUE INDEX ux_disposal_certificates_no ON ged.disposal_certificates(certificate_no);

-- ---------------------------
-- OUTBOX (reliability)
-- ---------------------------
CREATE TABLE ged.outbox_messages (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  bank_id uuid NULL REFERENCES ged.banks(id) ON DELETE SET NULL,

  aggregate_type text NULL,
  aggregate_id uuid NULL,
  message_type text NOT NULL,

  payload_json jsonb NOT NULL,
  headers_json jsonb NOT NULL DEFAULT '{}'::jsonb,

  occurred_at timestamptz NOT NULL DEFAULT now(),
  available_at timestamptz NOT NULL DEFAULT now(),
  processed_at timestamptz NULL,

  status smallint NOT NULL DEFAULT 0, -- 0=pending 1=processing 2=done 3=failed
  error text NULL
);
CREATE INDEX ix_outbox_status_available ON ged.outbox_messages(status, available_at);
CREATE INDEX ix_outbox_processed_at ON ged.outbox_messages(processed_at);

-- ==========================================================
-- END
-- ==========================================================
'@

$ddlPath = Join-Path $RepoRoot "scripts\db\bankgrade_baseline.sql"
Ensure-Dir (Split-Path $ddlPath -Parent)
Set-File $ddlPath $BankGradeSql

if ($PostgresMode -eq "Docker") {
  $docker = Find-Exe "docker"
  if (!$docker) { throw "Docker introuvable." }

  $containerSqlPath = "/tmp/bankgrade_baseline.sql"
  Write-Step "Copy baseline SQL into container: $containerSqlPath"
  Exec $docker @("cp", $ddlPath, "$DockerContainerName`:$containerSqlPath") | Out-Null

  Write-Step "Apply baseline SQL (docker)"
  Exec $docker @(
    "exec","-e","PGPASSWORD=$DbPassword",
    $DockerContainerName,
    "psql","-U",$DbUser,"-d",$DbName,"-v","ON_ERROR_STOP=1","-f",$containerSqlPath
  ) | Out-Null
} else {
  $psql = Find-Psql
  Write-Host "Using psql: $psql" -ForegroundColor Yellow
  $old = $env:PGPASSWORD
  $env:PGPASSWORD = $DbPassword
  try {
    Exec $psql @("-h",$DbHost,"-p","$DbPort","-U",$DbUser,"-d",$DbName,"-v","ON_ERROR_STOP=1","-f",$ddlPath) | Out-Null
  } finally {
    $env:PGPASSWORD = $old
  }
}

# --------------------------
# 3) Ensure EF/Npgsql packages
# --------------------------
Write-Step ""
Write-Step "Ensuring NuGet packages"
Write-Step "-----------------------"

# EF Core 10.0.1 (tooling), Npgsql EF Core provider 10.0.0
$EfCoreVersion = "10.0.1"
$DotnetEfVersion = "10.0.1"
$NpgsqlEfCoreVersion = "10.0.0"

Add-PackageIfMissing $ApiCsproj   "Microsoft.EntityFrameworkCore.Design" $EfCoreVersion
Add-PackageIfMissing $InfraCsproj "Microsoft.EntityFrameworkCore.Design" $EfCoreVersion
Add-PackageIfMissing $InfraCsproj "Npgsql.EntityFrameworkCore.PostgreSQL" $NpgsqlEfCoreVersion

# dotnet-ef global tool (if missing)
Write-Step ""
Write-Step "Ensuring dotnet-ef tool"
Write-Step "-----------------------"
try {
  Exec $dotnetPath @("ef","--version") | Out-Null
} catch {
  Write-Warn "dotnet-ef not available. Installing/updating global tool..."
  Exec $dotnetPath @("tool","update","-g","dotnet-ef","--version",$DotnetEfVersion) | Out-Null
  Exec $dotnetPath @("ef","--version") | Out-Null
}

# --------------------------
# 4) Restore + Build (must succeed)
# --------------------------
Write-Step ""
Write-Step "Restore"
Write-Step "-------"
Exec $dotnetPath @("restore") | Out-Null

Write-Step ""
Write-Step "Build solution"
Write-Step "--------------"
Exec $dotnetPath @("build", $Sln, "-c", "Debug") | Out-Null

# --------------------------
# 5) Scaffold DB-first => BankGradeDbContext
# --------------------------
if ($Scaffold) {
  Write-Step ""
  Write-Step "Scaffolding DbContext + entities (DB-first)"
  Write-Step "------------------------------------------"

  $DbFirstRoot = "src/GedBanque.Infrastructure/Persistence/DbFirst"
  $DbFirstEntitiesRel = "Persistence/DbFirst/Entities"
  $ContextDirRel = "Persistence/DbFirst"

  Remove-IfExists $DbFirstRoot
  Ensure-Dir $DbFirstRoot
  Ensure-Dir (Join-Path $RepoRoot "src/GedBanque.Infrastructure/$DbFirstEntitiesRel")

  $ContextName = "BankGradeDbContext"
  $ContextNs   = "GedBanque.Infrastructure.Persistence.DbFirst"
  $EntityNs    = "GedBanque.Infrastructure.Persistence.DbFirst.Entities"

  # scaffold (no build since we built)
  Exec $dotnetPath @(
    "ef","dbcontext","scaffold",$ConnApp,
    "Npgsql.EntityFrameworkCore.PostgreSQL",
    "--project",$InfraCsproj,
    "--startup-project",$ApiCsproj,
    "--schema","ged",
    "--context",$ContextName,
    "--context-dir",$ContextDirRel,
    "--output-dir",$DbFirstEntitiesRel,
    "--namespace",$EntityNs,
    "--context-namespace",$ContextNs,
    "--no-onconfiguring",
    "--force",
    "--no-build"
  ) | Out-Null

  # Design-time factory (avoid Program.cs hacks)
  $factoryPath = "src/GedBanque.Infrastructure/Persistence/DbFirst/BankGradeDbContextFactory.cs"
  $factory = @"
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace $ContextNs;

public sealed class BankGradeDbContextFactory : IDesignTimeDbContextFactory<$ContextName>
{
    public $ContextName CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("GEDBANQUE_CONNECTION");
        if (string.IsNullOrWhiteSpace(cs))
            throw new InvalidOperationException("Missing env var GEDBANQUE_CONNECTION for design-time DbContext.");

        var optionsBuilder = new DbContextOptionsBuilder<$ContextName>();
        optionsBuilder.UseNpgsql(cs);

        return new $ContextName(optionsBuilder.Options);
    }
}
"@
  Set-File $factoryPath $factory
}

# Build again after scaffold
Write-Step ""
Write-Step "Build after scaffold"
Write-Step "--------------------"
Exec $dotnetPath @("build", $Sln, "-c", "Debug") | Out-Null

# --------------------------
# 6) Baseline migration (NO-OP)
# --------------------------
if ($CreateBaselineMigration) {
  Write-Step ""
  Write-Step "Creating baseline migration (NO-OP) => $BaselineMigrationName"
  Write-Step "------------------------------------------------------------"

  $migrationsRel = "src/GedBanque.Infrastructure/Persistence/Migrations"
  Ensure-Dir $migrationsRel

  # NOTE: --ignore-changes is no longer available in recent dotnet-ef.
  # We create the migration normally (to get Snapshot), then patch Up/Down to empty.
  Exec $dotnetPath @(
    "ef","migrations","add",$BaselineMigrationName,
    "--project",$InfraCsproj,
    "--startup-project",$ApiCsproj,
    "--context","BankGradeDbContext",
    "--output-dir","Persistence/Migrations",
    "--no-build"
  ) | Out-Null

  Make-BaselineMigrationNoOp -migrationsDir (Join-Path $RepoRoot $migrationsRel) -migrationName $BaselineMigrationName
}

# --------------------------
# 7) Apply migrations (records baseline in __EFMigrationsHistory)
# --------------------------
if ($AutoMigrate) {
  Write-Step ""
  Write-Step "Applying migrations (database update)"
  Write-Step "------------------------------------"

  Exec $dotnetPath @(
    "ef","database","update",
    "--project",$InfraCsproj,
    "--startup-project",$ApiCsproj,
    "--context","BankGradeDbContext",
    "--no-build"
  ) | Out-Null
}

# --------------------------
# 8) Verify tables
# --------------------------
Write-Step ""
Write-Step "Verify DB schema (tables in ged)"
Write-Step "--------------------------------"

$tables = Invoke-Psql -db $DbName -sql "SELECT table_schema, table_name FROM information_schema.tables WHERE table_schema='ged' AND table_type='BASE TABLE' ORDER BY table_name;" -asUser $DbUser -asPassword $DbPassword
Write-Host $tables

Write-Ok ""
Write-Ok "OK: Bank-grade schema created + DB-first scaffolded + baseline migration created/applied."
Write-Host "DbContext => BankGradeDbContext (src/GedBanque.Infrastructure/Persistence/DbFirst)" -ForegroundColor Yellow
Write-Host "Entities  => src/GedBanque.Infrastructure/Persistence/DbFirst/Entities" -ForegroundColor Yellow
Write-Host "Migrations => src/GedBanque.Infrastructure/Persistence/Migrations" -ForegroundColor Yellow
Write-Host "Connection => GEDBANQUE_CONNECTION=$ConnApp" -ForegroundColor Yellow
Write-Host ""
