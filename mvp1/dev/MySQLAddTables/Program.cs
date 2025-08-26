using System;
using System.Collections.Generic;
using System.IO;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;

class Program
{
    static void Main(string[] args)
    {
        string configPath = @"C:\Installers\tables.json";

        if (!File.Exists(configPath))
        {
            Console.WriteLine("❌ Config file not found.");
            return;
        }

        string json = File.ReadAllText(configPath);
        var dbConfig = JsonConvert.DeserializeObject<DatabaseConfig>(json);

        if (dbConfig == null || string.IsNullOrWhiteSpace(dbConfig.ConnectionString))
        {
            Console.WriteLine("❌ Invalid config format.");
            return;
        }

        using var connection = new MySqlConnection(dbConfig.ConnectionString);
        try
        {
            connection.Open();
            Console.WriteLine("✅ Connected to MySQL.");

            foreach (var table in dbConfig.Tables)
            {
                string createSql = BuildCreateTableSql(table);
                using var cmd = new MySqlCommand(createSql, connection);
                cmd.ExecuteNonQuery();
                Console.WriteLine($"🛠️ Table '{table.Name}' created.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("⚠️ Error: " + ex.Message);
        }
    }

    static string BuildCreateTableSql(TableDefinition table)
    {
        var fieldDefs = new List<string>();
        foreach (var field in table.Fields)
        {
            fieldDefs.Add($"{field.Name} {field.Type}");
        }

        return $"CREATE TABLE IF NOT EXISTS {table.Name} ({string.Join(", ", fieldDefs)});";
    }
}

public class DatabaseConfig
{
    public string ConnectionString { get; set; }
    public List<TableDefinition> Tables { get; set; }
}

public class TableDefinition
{
    public string Name { get; set; }
    public List<FieldDefinition> Fields { get; set; }
}

public class FieldDefinition
{
    public string Name { get; set; }
    public string Type { get; set; }
}

