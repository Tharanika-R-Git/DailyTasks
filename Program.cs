using System;

class Node
{
    public string Value;
    public Node? Left, Right;
    public Node(string value) => Value = value;
}

class BinarySearchTree
{
    private Node? root;

    public void Insert(string value) => root = Insert(root, value);

    private Node Insert(Node? node, string value)
    {
        if (node == null) return new Node(value);
        int comparison = string.Compare(value, node.Value, StringComparison.OrdinalIgnoreCase);
        if (comparison < 0) node.Left = Insert(node.Left, value);
        else if (comparison > 0) node.Right = Insert(node.Right, value);
        return node; // Ignore duplicate category names.
    }

    public bool Search(string value)
    {
        Node? current = root;
        while (current != null)
        {
            int comparison = string.Compare(value, current.Value, StringComparison.OrdinalIgnoreCase);
            if (comparison == 0) return true;
            current = comparison < 0 ? current.Left : current.Right;
        }
        return false;
    }

    public void Inorder() { Inorder(root); Console.WriteLine(); }
    private void Inorder(Node? n) { if (n == null) return; Inorder(n.Left); Console.Write(n.Value + " "); Inorder(n.Right); }

    public void Preorder() { Preorder(root); Console.WriteLine(); }
    private void Preorder(Node? n) { if (n == null) return; Console.Write(n.Value + " "); Preorder(n.Left); Preorder(n.Right); }

    public void Postorder() { Postorder(root); Console.WriteLine(); }
    private void Postorder(Node? n) { if (n == null) return; Postorder(n.Left); Postorder(n.Right); Console.Write(n.Value + " "); }
}

class Program
{
    static void Main()
    {
        string[] categories = { "Electronics", "Books", "Clothing", "Home", "Beauty", "Sports",
            "Toys", "Mobiles", "Laptops", "Fiction", "NonFiction", "Men", "Women", "Kitchen", "Furniture" };

        var bst = new BinarySearchTree();
        foreach (string category in categories) bst.Insert(category);

        Console.WriteLine("INORDER (sorted):"); bst.Inorder();
        Console.WriteLine("PREORDER:"); bst.Preorder();
        Console.WriteLine("POSTORDER:"); bst.Postorder();
        Console.WriteLine("Search 'Mobiles': " + (bst.Search("Mobiles") ? "Found" : "Not found"));
        Console.WriteLine("Search 'Grocery': " + (bst.Search("Grocery") ? "Found" : "Not found"));
    }
}
