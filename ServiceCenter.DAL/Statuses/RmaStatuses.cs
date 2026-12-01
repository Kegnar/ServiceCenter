namespace ServiceCenter.DAL.Statuses;

public enum RmaStatuses : short
{
    DraftOrRequest = 1 ,
    Accepted,
    Diagnostics,
    Repairing,
    Ready,
    Ship,
    Closed
}