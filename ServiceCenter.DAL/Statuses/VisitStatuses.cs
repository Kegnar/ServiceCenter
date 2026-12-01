namespace ServiceCenter.DAL.Statuses;

public enum VisitStatuses : short
{
    Scheduled = 1,
    InTransit,
    OnSite,
    Completed,
    Canceled,
    Failed
}