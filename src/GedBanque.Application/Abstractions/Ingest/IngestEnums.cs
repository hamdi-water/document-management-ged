
namespace GedBanque.Application.Abstractions.Ingest;

public enum IngestSourceType : short
{
    Upload = 0,
    Email = 1,
    Zip = 2,
    Scan = 3
}

public enum IngestJobStatus : short
{
    Pending = 0,
    Running = 1,
    Done = 2,
    Failed = 3
}

public enum IngestItemStatus : short
{
    Pending = 0,
    Ingested = 1,
    Rejected = 2,
    Failed = 3
}
