public class BookNode
{
    public int Key;
    public Book Value;
    public BookNode Left;
    public BookNode Right;

    public BookNode(int key, Book value)
    {
        Key = key;
        Value = value;
    }
}
