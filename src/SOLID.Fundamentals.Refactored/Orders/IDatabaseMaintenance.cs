namespace SOLID.Fundamentals.Refactored.Orders;

public interface IDatabaseMaintenance
{
    void BackupDatabase();
    void RestoreDatabase();
}
