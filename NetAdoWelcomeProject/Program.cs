using Microsoft.Data.SqlClient;
using NetAdoWelcomeProject;
using System.Data;




string connectionString = "Data Source=WS-TC-1-3-00;Initial Catalog=catering_db;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

string commandText;

//await Examples.ConnectionExampleAsync(connectionString);

using (SqlConnection connection = new SqlConnection(connectionString))
{
    await connection.OpenAsync();

    SqlCommand command = connection.CreateCommand();

    commandText = "SELECT * FROM [units]";
    command.CommandText = commandText;

    SqlDataReader reader = command.ExecuteReader();
    if(reader.HasRows)
    {
        int columns = reader.FieldCount;
        string header = "";
        for (int i = 0; i < columns; i++)
            header += $"{reader.GetName(i)}\t|";
        Console.WriteLine(header);

        Console.WriteLine(new string('-', 8 * columns));

        string row;
        while(await reader.ReadAsync())
        {
            row = "";
            //for (int i = 0; i < columns; i++)
            //    row += $"{reader.GetValue(i)}\t|";


            Console.WriteLine(row);
        }
    }
    reader.Close();
}