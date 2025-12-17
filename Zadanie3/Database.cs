using Dapper;
using Npgsql;

namespace Zadanie2;

public class Database
{
    const string connectionString =
        "Host=localhost;Port=5432;Database=mydatabase;Username=myuser;Password=mysecretpassword";

    public Database()
    {
        CreateCalculationsTableAsync();
    }

    public async Task TestConnectionAsync()
    {
        using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
    }

    public async Task WriteCalculation(CalculationDb calculation)
    {
        const string sql = @"
            INSERT INTO Calculations (Id, Num1, Num2, Operand, Answer, CreatedAt)
            VALUES (@Id, @Num1, @Num2, @Operand, @Answer, @CreatedAt)";

        using var connection = new NpgsqlConnection(connectionString);
        await connection.ExecuteScalarAsync(sql, calculation);
    }
    
    public async Task<List<CalculationDb>> GetAllCalculations()
    {
        using var connection = new NpgsqlConnection(connectionString);
        
        var sql = @"
        SELECT id, num1, num2, operand, answer, CreatedAt
        FROM Calculations
        ORDER BY CreatedAt DESC"; // DESC - По убыванию, от самого нового, до старого

        var result = await connection.QueryAsync<CalculationDb>(sql);
        
        return result.ToList();
    }
    
    public void CreateCalculationsTableAsync()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var createTableSql = @"
        CREATE TABLE IF NOT EXISTS Calculations (
            Id UUID PRIMARY KEY,
            Num1 NUMERIC NOT NULL,
            Num2 NUMERIC NOT NULL,
            Operand CHAR(1) NOT NULL,
            Answer NUMERIC NOT NULL,
            CreatedAt TIMESTAMP WITH TIME ZONE NOT NULL)";

        using var command = new NpgsqlCommand(createTableSql, connection);
        command.ExecuteNonQuery();
    }
}