using System.Collections.Generic;

namespace ConsoleApp2
{
    public interface iCrud
    {
        string createProdotto(Prodotto p);
        List<Prodotto> viewAll();
        string updateProdotto(Prodotto p);
        string deleteProdotto(Prodotto p);
    }
}