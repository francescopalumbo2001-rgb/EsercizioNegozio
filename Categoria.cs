namespace ConsoleApp2
{
    public class Categoria
    {
        public int Id { get; set; }
        public string TipoCategoria { get; set; }

        public Categoria() { }

        public override string ToString()
        {
            return $"Categoria → ID: {Id}, Nome: {TipoCategoria}";
        }
    }
}