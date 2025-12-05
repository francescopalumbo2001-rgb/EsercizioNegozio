using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace ConsoleApp2
{
    public class Pcrud : iCrud
    {
        public string createProdotto(Prodotto p)
        {
            using var conn = ConnessioneSingleton.Instance.CreateConnection();
            try
            {
                using var cmd = new SqlCommand(
                "INSERT INTO Prodotti (NOME_PRODOTTO, PREZZO, GIACENZA) VALUES (@NOME, @PREZZO, @GIACENZA)", conn);

                cmd.Parameters.AddWithValue("@NOME", p.nome);
                cmd.Parameters.AddWithValue("@PREZZO", p.prezzo);
                cmd.Parameters.AddWithValue("@GIACENZA", p.giacenza);

                conn.Open();
                cmd.ExecuteNonQuery();
                return "Prodotto inserito con successo!";
            }
            catch (Exception e)
            {
                return "Errore nell'inserimento del prodotto: " + e.Message;
            }
        }

        public List<Prodotto> viewAll()
        {
            List<Prodotto> list = new List<Prodotto>();
            using var conn = ConnessioneSingleton.Instance.CreateConnection();

            try
            {
                using var cmd = new SqlCommand(
                    "SELECT ID, NOME_PRODOTTO, PREZZO, GIACENZA FROM Prodotti", conn);

                conn.Open();
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Prodotto
                    {
                        id = reader.GetInt32(0),
                        nome = reader.GetString(1),
                        prezzo = Convert.ToDouble(reader.GetDecimal(2)),
                        giacenza = reader.GetInt32(3)
                    });
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Errore: " + e.Message);
            }

            return list;
        }

        public string updateProdotto(Prodotto p)
        {
            using var conn = ConnessioneSingleton.Instance.CreateConnection();

            try
            {
                using var cmd = new SqlCommand(
                    "UPDATE Prodotti SET NOME_PRODOTTO = @NOME, PREZZO = @PREZZO, GIACENZA = @GIACENZA WHERE ID = @ID",
                    conn);

                cmd.Parameters.AddWithValue("@ID", p.id);
                cmd.Parameters.AddWithValue("@NOME", p.nome);
                cmd.Parameters.AddWithValue("@PREZZO", p.prezzo);
                cmd.Parameters.AddWithValue("@GIACENZA", p.giacenza);

                conn.Open();
                cmd.ExecuteNonQuery();
                return "Prodotto modificato correttamente!";
            }
            catch (Exception e)
            {
                return "Errore nella modifica: " + e.Message;
            }
        }

        public string deleteProdotto(Prodotto p)
        {
            using var conn = ConnessioneSingleton.Instance.CreateConnection();

            try
            {
                using var cmd = new SqlCommand(
                    "DELETE FROM Prodotti WHERE ID = @ID", conn);

                cmd.Parameters.AddWithValue("@ID", p.id);

                conn.Open();
                cmd.ExecuteNonQuery();
                return "Prodotto eliminato!";
            }
            catch (Exception e)
            {
                return "Errore durante l'eliminazione: " + e.Message;
            }
        }
    }
}
