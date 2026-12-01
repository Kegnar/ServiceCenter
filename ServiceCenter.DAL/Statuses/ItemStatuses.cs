namespace ServiceCenter.DAL.Statuses;

public enum ItemStatuses : short
{
    InStock = 1,
    Reserved,
    SoldOrInstalled,
    SupplierRepair,
    LostOrWrittenOf
}