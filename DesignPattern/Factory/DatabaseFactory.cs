namespace DesignPattern.Factory
{
    public static class DatabaseFactory
    {
        public static IDatabase CreateDatabase(DatabaseType type)
        {
            IDatabase db = null;
            if (type == DatabaseType.SqlServer)
            {
                db = new SqlServerDatabase();
            } else if (type == DatabaseType.Oracle) 
            {
                db= new OracleDatabase();
            }
            return db;
        }

    }
}
