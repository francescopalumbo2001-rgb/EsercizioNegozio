using System;
using System.Collections.Generic;
using System.IO;

namespace ConsoleApp2
{
    public class MainView
    {
        public void visualizzaMenù()
        {
            Console.WriteLine("===== MENU PRINCIPALE =====");
            Console.WriteLine("1) Inserisci Prodotto");
            Console.WriteLine("2) Visualizza tutti i prodotti");
            Console.WriteLine("3) Seleziona prodotto");
            Console.WriteLine("4) Modifica prodotto");
            Console.WriteLine("5) Elimina prodotto");
            Console.WriteLine("6) Inserisci categoria");
            Console.WriteLine("7) Visualizza categorie");
            Console.WriteLine("8) Seleziona categoria");
            Console.WriteLine("9) Modifica categoria");
            Console.WriteLine("10) Elimina categoria");
            Console.WriteLine("11) Esporta prodotti su file");
        }

        // ----------- LETTURA VALORI BASE -----------

        public int LeggiIntero(string messaggio)
        {
            Console.WriteLine(messaggio);

            int numero;
            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.WriteLine("Errore: inserisci un numero valido.");
            }
            return numero;
        }

        public string LeggiStringa(string messaggio)
        {
            Console.WriteLine(messaggio);
            return Console.ReadLine() ?? "";
        }

        public double LeggiDouble(string messaggio)
        {
            Console.Write(messaggio);

            double val;
            while (!double.TryParse(Console.ReadLine(), out val))
            {
                Console.WriteLine("Errore: inserisci un numero valido:");
            }
            return val;
        }

        // ---------------- PRODOTTI ----------------

        public Prodotto CreateProdotto(Prodotto p)
        {
            Console.Write("Nome prodotto: ");
            p.nome = Console.ReadLine() ?? "";

            p.prezzo = LeggiDouble("Prezzo: ");
            p.giacenza = LeggiDouble("Giacenza: ");

            return p;
        }

        public void ViewAll(List<Prodotto> prodotti)
        {
            Console.WriteLine("\n---- LISTA PRODOTTI ----");
            foreach (var p in prodotti)
                Console.WriteLine(p.ToString());
        }

        public Prodotto selezionaId(Pcrud crud)
        {
            int id = LeggiIntero("Inserisci ID prodotto:");
            List<Prodotto> tutti = crud.viewAll();
            return tutti.Find(p => p.id == id) ?? new Prodotto();
        }

        public Prodotto modificaProdotto(Prodotto p)
        {
            Console.Write("Nuovo nome: ");
            p.nome = Console.ReadLine() ?? "";

            p.prezzo = LeggiDouble("Nuovo prezzo: ");
            p.giacenza = LeggiDouble("Nuova giacenza: ");

            return p;
        }

        // ---------------- CATEGORIE ----------------

        public Categoria CreateCategoria(Categoria c)
        {
            Console.Write("Nome categoria: ");
            c.TipoCategoria = Console.ReadLine() ?? "";
            return c;
        }

        public void ViewAllCategorie(List<Categoria> categorie)
        {
            Console.WriteLine("----- CATEGORIE -----");
            foreach (var c in categorie)
                Console.WriteLine(c.ToString());
        }

        public Categoria selezionaCategoriaId(CCrud crud)
        {
            int id = LeggiIntero("Inserisci ID categoria:");
            List<Categoria> tutte = crud.viewAll();
            return tutte.Find(c => c.Id == id) ?? new Categoria();
        }

        public Categoria ModificaCategoria(Categoria c)
        {
            Console.Write("Nuovo nome categoria: ");
            c.TipoCategoria = Console.ReadLine() ?? "";
            return c;
        }

        // ---------------- FILE ----------------

        public void ScritturaFile(List<Prodotto> prodotti)
        {
            using StreamWriter sw = new StreamWriter("prodotti.txt");
            foreach (var p in prodotti)
                sw.WriteLine(p.ToString());
        }
    }
}
