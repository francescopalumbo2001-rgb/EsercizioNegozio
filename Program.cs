using System;
using System.Collections.Generic;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MainView mw = new MainView();
            Pcrud pcrud = new Pcrud();
            CCrud cCrud = new CCrud();

            while (true)
            {
                mw.visualizzaMenù();
                int scelta = mw.LeggiIntero("Scegli un'opzione: ");

                try
                {
                    switch (scelta)
                    {
                        case 1:
                            var newp = mw.CreateProdotto(new Prodotto());
                            mw.LeggiStringa(pcrud.createProdotto(newp));
                            break;

                        case 2:
                            mw.ViewAll(pcrud.viewAll());
                            break;

                        case 3:
                            mw.ViewAll(pcrud.viewAll());
                            mw.selezionaId(pcrud);
                            break;

                        case 4:
                            var pr = mw.selezionaId(pcrud);
                            var prm = mw.modificaProdotto(pr);
                            mw.LeggiStringa(pcrud.updateProdotto(prm));
                            break;

                        case 5:
                            var p = mw.selezionaId(pcrud);
                            mw.LeggiStringa(pcrud.deleteProdotto(p));
                            break;

                        case 6:
                            var categoria = mw.CreateCategoria(new Categoria());
                            mw.LeggiStringa(cCrud.createCategoria(categoria));
                            break;

                        case 7:
                            mw.ViewAllCategorie(cCrud.viewAll());
                            break;

                        case 8:
                            var cat = mw.selezionaCategoriaId(cCrud);
                            Console.WriteLine(cat.ToString());
                            break;

                        case 9:
                            var cm = mw.selezionaCategoriaId(cCrud);
                            cm = mw.ModificaCategoria(cm);
                            mw.LeggiStringa(cCrud.updateCategoria(cm));
                            break;

                        case 10:
                            var cd = mw.selezionaCategoriaId(cCrud);
                            mw.LeggiStringa(cCrud.deleteCategoria(cd));
                            break;

                        case 11:
                            mw.ScritturaFile(pcrud.viewAll());
                            mw.LeggiStringa("File esportato correttamente.");
                            break;

                        default:
                            Console.WriteLine("Scelta non valida.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Errore: " + ex.Message);
                }
            }
        }
    }
}
