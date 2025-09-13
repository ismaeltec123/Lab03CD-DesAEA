using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Lab03C
{
    internal class Program
    {
        // Ajusta tu instancia/credenciales:
        private static readonly string ConnStr =
            @"Server=.\SQLEXPRESS;Database=Tecsup2023DB;Integrated Security=True;TrustServerCertificate=True;";

        static void Main(string[] args)
        {
            Console.WriteLine("=== ADO.NET - SOLO DATAREADER ===");

            // 1) Listar todos
            Console.WriteLine("\n-- TODOS --");
            foreach (var t in GetStudents())
                Console.WriteLine($"ID: {t.id}, Name: {t.name}, Price: {t.price:C}");

            // 2) Buscar por nombre (LIKE)
            Console.WriteLine("\n-- BUSCAR (\"an\") --");
            foreach (var t in GetStudents("an"))
                Console.WriteLine($"ID: {t.id}, Name: {t.name}, Price: {t.price:C}");

            // 3) Insertar
            int nuevoId = InsertStudent("Alumno Console", 123.45m);
            Console.WriteLine($"\nInsertado Id={nuevoId}");

            // 4) Actualizar
            UpdateStudent(nuevoId, "Alumno Editado", 150.00m);
            Console.WriteLine("Actualizado");

            // 5) Verificar
            var ver = GetStudents(nuevoId);
            Console.WriteLine("\n-- VERIFICAR --");
            foreach (var t in ver)
                Console.WriteLine($"ID: {t.id}, Name: {t.name}, Price: {t.price:C}");

            // 6) Eliminar
            DeleteStudent(nuevoId);
            Console.WriteLine("Eliminado");

            Console.WriteLine("\nFin. Presiona una tecla para salir...");
            Console.ReadKey();
        }

        // Lee estudiantes con DataReader. Soporta:
        // - filtro por nombre (LIKE) si pasas string
        // - filtro por Id si pasas int?
        private static List<(int id, string name, decimal price)> GetStudents(string nameFilter = null)
        {
            var list = new List<(int id, string name, decimal price)>();

            using (var cn = new SqlConnection(ConnStr))
            {
                string sql = "SELECT ProductId, Name, Price FROM dbo.Students "
                           + (string.IsNullOrWhiteSpace(nameFilter) ? "" : "WHERE Name LIKE @f ")
                           + "ORDER BY ProductId";

                using (var cmd = new SqlCommand(sql, cn))
                {
                    if (!string.IsNullOrWhiteSpace(nameFilter))
                        cmd.Parameters.AddWithValue("@f", $"%{nameFilter}%");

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

                            list.Add((id, name, price));
                        }
                    }
                }
            }
            return list;
        }

        // Sobrecarga para traer por Id exacto
        private static List<(int id, string name, decimal price)> GetStudents(int id)
        {
            var list = new List<(int id, string name, decimal price)>();

            using (var cn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "SELECT ProductId, Name, Price FROM dbo.Students WHERE ProductId=@id", cn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    int iId = rd.GetOrdinal("ProductId");
                    int iName = rd.GetOrdinal("Name");
                    int iPrice = rd.GetOrdinal("Price");

                    while (rd.Read())
                    {
                        list.Add((rd.GetInt32(iId),
                                  rd.IsDBNull(iName) ? "" : rd.GetString(iName),
                                  rd.GetDecimal(iPrice)));
                    }
                }
            }
            return list;
        }

        private static int InsertStudent(string name, decimal price)
        {
            using (var cn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "INSERT INTO dbo.Students(Name, Price) VALUES(@n,@p); SELECT CAST(SCOPE_IDENTITY() AS INT);", cn))
            {
                cmd.Parameters.AddWithValue("@n", (object)name ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@p", price);
                cn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        private static int UpdateStudent(int id, string name, decimal price)
        {
            using (var cn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "UPDATE dbo.Students SET Name=@n, Price=@p WHERE ProductId=@id", cn))
            {
                cmd.Parameters.AddWithValue("@n", (object)name ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@p", price);
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        private static int DeleteStudent(int id)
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
