using System;
using ConsoleApp2;
using Microsoft.Data.SqlClient;

namespace MyApp
{
    internal class Program
    {

        static void Main(string[] args)
        {
            
            bool running = true;
            MainView mw = new MainView();
            Pcrud pcrud = new Pcrud();
            CCrud cCrud = new CCrud();
            while (running)
            {
                mw.visualizzaMenù();
                int scelta = mw.LeggiIntero("inserisci la scelta:");
                string msg;

                switch (scelta)
                {
                    case 1:
                        
                        Prodotto newp = new Prodotto(); 
                        newp = mw.CreateProdotto(newp); 
                         msg = pcrud.createProdotto(newp); 
                        mw.LeggiStringa(msg);
                        break;
                    case 2:
                        
                        List<Prodotto> list = pcrud.viewAll();
                        mw.ViewAll(list);
                        break;
                    case 3:
                        
                        List<Prodotto> list1 = pcrud.viewAll();
                        mw.ViewAll(list1);
                        mw.selezionaId(pcrud);
                        break;
                    case 4:
                        
                        List<Prodotto> list2 = pcrud.viewAll();
                        mw.ViewAll(list2);
                        Prodotto pr = mw.selezionaId(pcrud);
                        Prodotto prm = mw.modificaProdotto(pr);
                        msg = pcrud.updateProdotto(prm);
                        mw.LeggiStringa(msg);
                        break;
                    case 5:
                        
                        List<Prodotto> list3 = pcrud.viewAll();
                        mw.ViewAll(list3);
                        Prodotto p = mw.selezionaId(pcrud);
                        msg = pcrud.deleteProdotto(p);
                        mw.LeggiStringa(msg);
                        break;
                    case 6:
                        
                        Categoria categoria = new Categoria();
                        categoria = mw.CreateCategoria(categoria);
                        msg = cCrud.createCategoria(categoria);
                        mw.LeggiStringa(msg);
                        break;
                    case 7:
                        //mostra tutte le categorie

                        break;
                    case 8:
                        //ricerca una categoria per Id
                        break;
                    case 9:
                        //modifica una categoria
                        break;
                    case 10:
                        //elimina una categoria
                        break;


                    default:
                        mw.LeggiStringa("Scelta non valida..");
                        break;
                }
            }
        }
    }
}