using DataAccessLayer;

namespace BusinessLayer
{
    public static class BankDatabaseManager
    {
        public static void InitializeDatabase()
        {
            DatabaseInitializer.InitializeDatabase();

        }
    }
}