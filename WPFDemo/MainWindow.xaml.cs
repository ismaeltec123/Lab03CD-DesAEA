using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows;

namespace WPFDemo
{
    public partial class MainWindow : Window
    {
        private readonly string _connStr =
            ConfigurationManager.ConnectionStrings["Tecsup2023DB"].ConnectionString;

        public MainWindow()
        {
            InitializeComponent();
            Cargar(null); // carga todo al abrir
            txtSearch.KeyDown += (s, e) =>
            {
                if (e.Key == System.Windows.Input.Key.Enter) Cargar(txtSearch.Text);
            };
        }

        private void Cargar(string filtro)
        {
            try
            {
                // Trae filas como objetos anónimos (sin modelos)
                var data = GetRows(filtro);
                grid.ItemsSource = data; // DataGrid puede bindear a propiedades de anónimos
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar la data:\n" + ex.Message,
                                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // SOLO DataReader. Devuelve List<object> con anónimos: new { id, name, price }
        private List<object> GetRows(string filtro)
        {
            var list = new List<object>();

            using (var cn = new SqlConnection(_connStr))
            {
                string sql = "SELECT ProductId, Name, Price FROM dbo.Students "
                           + (string.IsNullOrWhiteSpace(filtro) ? "" : "WHERE Name LIKE @f ")
                           + "ORDER BY ProductId";

                using (var cmd = new SqlCommand(sql, cn))
                {
                    if (!string.IsNullOrWhiteSpace(filtro))
                        cmd.Parameters.AddWithValue("@f", "%" + filtro + "%");

                    cn.Open();
                    using (var rd = cmd.ExecuteReader())
                    {
                        int iId = rd.GetOrdinal("ProductId");
                        int iName = rd.GetOrdinal("Name");
                        int iPrice = rd.GetOrdinal("Price");

                        while (rd.Read())
                        {
                            int id = rd.GetInt32(iId);
                            string name = rd.IsDBNull(iName) ? "" : rd.GetString(iName);
                            decimal price = rd.GetDecimal(iPrice);

                            // No creamos clases: usamos tipo anónimo y lo guardamos como object
                            list.Add(new { id = id, name = name, price = price });
                        }
                    }
                }
            }
            return list;
        }

        private void Buscar_Click(object sender, RoutedEventArgs e)
            => Cargar(txtSearch.Text);

        private void Refrescar_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            Cargar(null);
        }
    }
}
