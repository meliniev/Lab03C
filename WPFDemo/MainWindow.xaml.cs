using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace WPFDemo
{
    public partial class MainWindow : Window
    {
        static string connectionString =
            @"Server=LAB411-023\SQLEXPRESS;Database=Tecsup2023DB;Trusted_Connection=True;";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnConectar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    MessageBox.Show("✅ Conexión exitosa con la base de datos.");

                    string query = "SELECT TOP 5 * FROM Estudiantes";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Mostrar datos en consola
                    foreach (DataRow row in dt.Rows)
                    {
                        Console.WriteLine($"{row[0]} - {row[1]}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error: " + ex.Message);
            }
        }
    }
}
