using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace ConsoleApp2
{
    public class CCrud : IcCrud
    {
        public string createCategoria(Categoria c)
        {
            using var conn = ConnessioneSingleton.Instance.CreateConnection();
            try
            {
                using var cmd = new SqlCommand(
                    "INSERT INTO Categorie (CATEGORIA) VALUES (@CATEGORIA)", conn);

                cmd.Parameters.AddWithValue("@CATEGORIA", c.TipoCategoria);

                conn.Open();
                cmd.ExecuteNonQuery();

                return "Categoria inserita correttamente!";
            }
            catch (Exception e)
            {
                return "Errore: " + e.Message;
            }
        }

        public List<Categoria> viewAll()
        {
            List<Categoria> list = new List<Categoria>();

            using var conn = ConnessioneSingleton.Instance.CreateConnection();
            try
            {
                using var cmd = new SqlCommand(
                    "SELECT ID, CATEGORIA FROM Categorie", conn);

                conn.Open();
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Categoria
                    {
                        Id = reader.GetInt32(0),
                        TipoCategoria = reader.GetString(1)
                    });
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Errore: " + e.Message);
            }

            return list;
        }

        public string updateCategoria(Categoria c)
        {
            using var conn = ConnessioneSingleton.Instance.CreateConnection();
            try
            {
                using var cmd = new SqlCommand(
                    "UPDATE Categorie SET CATEGORIA = @CATEGORIA WHERE ID = @ID", conn);

                cmd.Parameters.AddWithValue("@CATEGORIA", c.TipoCategoria);
                cmd.Parameters.AddWithValue("@ID", c.Id);

                conn.Open();
                cmd.ExecuteNonQuery();

                return "Categoria modificata con successo!";
            }
            catch (Exception e)
            {
                return "Errore nella modifica: " + e.Message;
            }
        }

        public string deleteCategoria(Categoria c)
        {
            using var conn = ConnessioneSingleton.Instance.CreateConnection();

            try
            {
                using var cmd = new SqlCommand(
                    "DELETE FROM Categorie WHERE ID = @ID", conn);

                cmd.Parameters.AddWithValue("@ID", c.Id);

                conn.Open();
                cmd.ExecuteNonQuery();

                return "Categoria eliminata!";
            }
            catch (Exception e)
            {
                return "Errore nell'eliminazione: " + e.Message;
            }
        }
    }
}
