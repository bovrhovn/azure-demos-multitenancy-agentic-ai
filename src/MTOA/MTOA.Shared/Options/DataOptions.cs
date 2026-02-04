using System.ComponentModel.DataAnnotations;

namespace MTOA.Shared.Options;

public class DataOptions
{
    public const string SectionName = "Data";

    [Required(ErrorMessage = "Connection string is required.")]
    public required string ConnectionString { get; set; }
    public string DataSource { get; set; } = DataSourceService.Default.Name;
}

public record DataSourceService(string Name)
{
    public static DataSourceService Default => LocalSqlDeployment;

    public static DataSourceService From(string name) =>
        name switch
        {
            "sql-local" => LocalSqlDeployment,
            "sql-azure" => AzureSqlDeployment,
            "cosmosdb" => CosmosDbDeployment,
            _ => Default
        };

    public static DataSourceService LocalSqlDeployment { get; } = new("sql-local");
    public static DataSourceService AzureSqlDeployment { get; } = new("sql-azure");
    public static DataSourceService CosmosDbDeployment { get; } = new("cosmosdb");
}