using System;
using System.Data.SqlClient;

namespace Lab03C
{
    class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Server=LAB411-023\\SQLEXPRESS;Database=Tecsup2023DB;Trusted_Connection=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    Console.WriteLine("✅ Conexión exitosa a Tecsup2023DB.");

                    string sql = "SELECT ProductId, Name, Price FROM Students";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Console.WriteLine(
                            $"ID: {reader["ProductId"]} | Nombre: {reader["Name"]} | Precio: {reader["Price"]}"
                        );
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Error: " + ex.Message);
                }
            }

            Console.WriteLine("Presiona una tecla para salir...");
            Console.ReadLine();
        }
    }
}
