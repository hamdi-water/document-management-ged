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

  cin text NULL, -- ØªÙˆÙ†Ø³: CIN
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
