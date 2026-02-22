using System.Data.SqlClient;

public class DatabaseHelper
{
    private static string connectionString =
        @"Data Source=(LocalDB)\MSSQLLocalDB;
          AttachDbFilename=|DataDirectory|\InventoryDB.mdf;
          Integrated Security=True";

    public static SqlConnection GetConnection()
    {
        return new SqlConnection(connectionString);
    }
}
