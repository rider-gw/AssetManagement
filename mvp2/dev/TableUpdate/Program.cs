/* 
This function is a standalone function that can be called by any other program.
function called TableUpdate written in C# that updates a field in a mysql table
by parsing the parameters tablename, field, data,type. The data to be presented
in a json config file. The type field will be Add (we will add to this later
with Update, Delete, etc).  With error handling for this function
NOTE: The function may be re-written as a .dll so that it can be easily imported into
any program that writes to a MySQL database.
*/

using System;
using System.IO;
using Newtonsoft.Json.Linq;
using MySql.Data.MySqlClient;

public class DatabaseUpdater
{
    private static string connectionString = "Server=localhost;Database=your_db;Uid=your_user;Pwd=your_password;";

    public void TableUpdate(string jsonFilePath)
    {
        JObject config;

        // Step 1: Read and parse JSON safely
        try
        {
            if (!File.Exists(jsonFilePath))
                throw new FileNotFoundException("Config file not found.");

            string json = File.ReadAllText(jsonFilePath);
            config = JObject.Parse(json);
        }
        catch (Exception ex) when (ex is FileNotFoundException || ex is IOException || ex is Newtonsoft.Json.JsonException)
        {
            Console.WriteLine($"Error reading/parsing config file: {ex.Message}");
            return;
        }

        // Step 2: Extract and validate parameters
        string tablename = config["tablename"]?.ToString();
        string field = config["field"]?.ToString();
        string data = config["data"]?.ToString();
        string type = config["type"]?.ToString();

        if (string.IsNullOrWhiteSpace(tablename) || string.IsNullOrWhiteSpace(field) || string.IsNullOrWhiteSpace(type))
        {
            Console.WriteLine("Config is missing required fields: 'tablename', 'field', or 'type'.");
            return;
        }

        // Step 3: Execute database operation
        try
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                switch (type)
                {
                    case "Add":
                        string query = $"INSERT INTO `{tablename}` (`{field}`) VALUES (@data)";
                        using (var cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@data", data ?? (object)DBNull.Value);
                            int rowsAffected = cmd.ExecuteNonQuery();
                            Console.WriteLine($"Add operation successful. Rows affected: {rowsAffected}");
                        }
                        break;

                    default:
                        Console.WriteLine($"Unsupported operation type: '{type}'");
                        break;
                }
            }
        }
        catch (MySqlException sqlEx)
        {
            Console.WriteLine($"MySQL error: {sqlEx.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error during database operation: {ex.Message}");
        }
    }

    // 🔰 Static Main method to run the function
    public static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Please provide the path to the JSON config file as a command-line argument.");
            return;
        }

        string jsonFilePath = args[0];
        var updater = new DatabaseUpdater();
        updater.TableUpdate(jsonFilePath);
    }
}

