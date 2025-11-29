using System;

class Program
{
    static void Main(string[] args)
    {
        BookBST tree = new BookBST();

        // Inserciones
        tree.Insert(50, new Book("Libro A", "Autor A", 200));
        tree.Insert(15, new Book("Libro B", "Autor B", 150));
        tree.Insert(80, new Book("Libro C", "Autor C", 300));
        tree.Insert(15, new Book("Libro B2", "Autor B2", 170)); // Actualiza
        tree.Insert(40, new Book("Libro D", "Autor D", 180));
        tree.Insert(60, new Book("Libro E", "Autor E", 220));
        tree.Insert(90, new Book("Libro F", "Autor F", 250));
        tree.Insert(35, new Book("Libro G", "Autor G", 160));
        tree.Insert(10, new Book("Libro H", "Autor H", 120));

        Console.WriteLine("Recorrido Inorden:");
        tree.InOrder();

        // Actualización del libro clave 40
        tree.Insert(40, new Book("Libro D", "Autor D", 999));

        Console.WriteLine("\nÁrbol después de actualizar el precio del código 40:");
        tree.InOrder();

        // Eliminación del 15
        tree.Delete(15);

        Console.WriteLine("\nÁrbol después de eliminar el código 15:");
        tree.InOrder();
    }
}
