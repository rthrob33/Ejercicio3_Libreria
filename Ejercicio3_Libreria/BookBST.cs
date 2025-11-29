using System;

public class BookBST
{
    public BookNode Root;

    public void Insert(int key, Book value)
    {
        Root = InsertRec(Root, key, value);
    }

    private BookNode InsertRec(BookNode node, int key, Book value)
    {
        if (node == null)
            return new BookNode(key, value);

        if (key < node.Key)
            node.Left = InsertRec(node.Left, key, value);
        else if (key > node.Key)
            node.Right = InsertRec(node.Right, key, value);
        else
            node.Value = value; // actualización

        return node;
    }

    public void InOrder()
    {
        InOrderRec(Root);
        Console.WriteLine();
    }

    private void InOrderRec(BookNode node)
    {
        if (node == null) return;

        InOrderRec(node.Left);
        Console.Write($"[{node.Key}] ");
        InOrderRec(node.Right);
    }

    public void Delete(int key)
    {
        Root = DeleteRec(Root, key);
    }

    private BookNode DeleteRec(BookNode node, int key)
    {
        if (node == null) return null;

        if (key < node.Key)
            node.Left = DeleteRec(node.Left, key);
        else if (key > node.Key)
            node.Right = DeleteRec(node.Right, key);
        else
        {
            if (node.Left == null) return node.Right;
            if (node.Right == null) return node.Left;

            BookNode succ = Min(node.Right);
            node.Key = succ.Key;
            node.Value = succ.Value;

            node.Right = DeleteRec(node.Right, succ.Key);
        }

        return node;
    }

    private BookNode Min(BookNode node)
    {
        while (node.Left != null)
            node = node.Left;

        return node;
    }
}
