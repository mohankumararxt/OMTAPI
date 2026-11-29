using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

string connectionString =
    configuration.GetConnectionString("DefaultConnection")!;

using var conn = new SqlConnection(connectionString);
await conn.OpenAsync();

try
{
    using var cmd1 = new SqlCommand("dbo.CalculateHardStateCount", conn);
    cmd1.CommandType = CommandType.StoredProcedure;

    await cmd1.ExecuteNonQueryAsync();

    Console.WriteLine("CalculateHardStateCount completed.");
}
catch (Exception ex)
{
    Console.WriteLine($"CalculateHardStateCount Error: {ex.Message}");
    // Ignore and continue
}

try
{
    using var cmd2 = new SqlCommand("dbo.CalculatePriorityOrderCount", conn);
    cmd2.CommandType = CommandType.StoredProcedure;

    await cmd2.ExecuteNonQueryAsync();

    Console.WriteLine("CalculatePriorityOrderCount completed.");
}
catch (Exception ex)
{
    Console.WriteLine($"CalculatePriorityOrderCount Error: {ex.Message}");
    // Ignore and continue
}

Console.WriteLine("Process completed.");

Console.WriteLine("Done");