using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetAdoWelcomeProject
{

    static class Examples
    {
        
        public async static Task ConnectionExampleAsync(string connectionString)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                Console.WriteLine("Connection Ok");

                Console.WriteLine($"Server: {connection.DataSource}");
                Console.WriteLine($"Database: {connection.Database}");
                Console.WriteLine($"Server version: {connection.ServerVersion}");
                Console.WriteLine($"State: {connection.State}");

                SqlCommand command = connection.CreateCommand();

                command.CommandText = "CREATE DATABASE [catering_db]";

                await command.ExecuteNonQueryAsync();
                Console.WriteLine("Database created");
            }
        }

        public async static Task NonQeryExecuteExample(string connectionString)
        {
            List<(string, string)> units = new()
            {
                ("литр", "л."),
                ("грамм", "гр.")
            };
            string commandText;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                SqlCommand command = connection.CreateCommand();

                //commandText = "CREATE TABLE [units]" +
                //    "([id] INT IDENTITY PRIMARY KEY," +
                //    "[title] VARCHAR(50) NOT NULL UNIQUE," +
                //    "[short] VARCHAR(10) NULL)";
                //command.CommandText = commandText;
                //await command.ExecuteNonQueryAsync();

                //commandText = "INSERT INTO [units] ([title], [short]) " +
                //    "VALUES ('килограмм', 'кг.')";
                //command.CommandText = commandText;
                //await command.ExecuteNonQueryAsync();

                SqlParameter paramTitle = new("@title", SqlDbType.VarChar);
                SqlParameter paramShort = new("@short", SqlDbType.VarChar);


                command.Parameters.Add(paramTitle);
                command.Parameters.Add(paramShort);

                foreach (var unit in units)
                {
                    commandText = $"INSERT INTO [units] ([title], [short]) VALUES (@title, @short)";
                    command.CommandText = commandText;

                    paramTitle.Value = unit.Item1;
                    paramShort.Value = unit.Item2;

                    int result = await command.ExecuteNonQueryAsync();
                    Console.WriteLine($"{result} rows inserted");
                }
            }
        }
    }
}
