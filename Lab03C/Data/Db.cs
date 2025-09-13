using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;     // Usa solo UNO de los proveedores
using Lab03C.Models;

namespace Lab03C.Data
{
    public static class Db
    {
        private static string ConnStr =>
            ConfigurationManager.ConnectionStrings["Tecsup2023DB"].ConnectionString;

        // Listado (con filtro opcional por nombre) usando SqlDataReader
        public static List<Student> GetStudents(string nameFilter = null)
        {
            var list = new List<Student>();

            using (var cn = new SqlConnection(ConnStr))
            {
                var sql = "SELECT ProductId, Name, Price FROM dbo.Students " +
                          (string.IsNullOrWhiteSpace(nameFilter) ? "" : "WHERE Name LIKE @f ") +
                          "ORDER BY ProductId";

                using (var cmd = new SqlCommand(sql, cn))
                {
                    if (!string.IsNullOrWhiteSpace(nameFilter))
                        cmd.Parameters.AddWithValue("@f", $"%{nameFilter}%");

                    cn.Open();
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            list.Add(new Student
                            {
                                ProductId = rd.GetInt32(0),
                                Name = rd.GetString(1),
                                Price = rd.GetDecimal(2)
                            });
                        }
                    }
                }
            }
            return list;
        }

        // Insertar (ExecuteScalar para obtener el ID)
        public static int InsertStudent(Student s)
        {
            using (var cn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "INSERT INTO dbo.Students(Name, Price) VALUES(@n,@p); SELECT CAST(SCOPE_IDENTITY() AS INT);", cn))
            {
                cmd.Parameters.AddWithValue("@n", s.Name);
                cmd.Parameters.AddWithValue("@p", s.Price);
                cn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        // (Opcional) Actualizar y eliminar, también con DataReader/ExecuteNonQuery
        public static int UpdateStudent(Student s)
        {
            using (var cn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "UPDATE dbo.Students SET Name=@n, Price=@p WHERE ProductId=@id", cn))
            {
                cmd.Parameters.AddWithValue("@n", s.Name);
                cmd.Parameters.AddWithValue("@p", s.Price);
                cmd.Parameters.AddWithValue("@id", s.ProductId);
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int DeleteStudent(int id)
        {
            using (var cn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand("DELETE FROM dbo.Students WHERE ProductId=@id", cn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
