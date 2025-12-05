using System.Collections.Generic;

namespace ConsoleApp2
{
    public interface IcCrud
    {
        string createCategoria(Categoria c);
        List<Categoria> viewAll();
        string updateCategoria(Categoria c);
        string deleteCategoria(Categoria c);
    }
}