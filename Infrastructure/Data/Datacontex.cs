using Npgsql;

namespace Infrastructure.Data;

public class Datacontex
{
    private string connectionString = "Server=localhost;Database=RentCatr_DB;Username=postgres;Password=12345";
    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(connectionString);
    }   
}