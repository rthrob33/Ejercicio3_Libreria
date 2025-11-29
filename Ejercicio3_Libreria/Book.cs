public class Book
{
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public double Precio { get; set; }

    public Book(string titulo, string autor, double precio)
    {
        Titulo = titulo;
        Autor = autor;
        Precio = precio;
    }

    public override string ToString()
    {
        return $"{Titulo} - {Autor} - ${Precio}";
    }
}
