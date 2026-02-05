using BinarySearchTree;


public static class Program
{

    static void Print(List<int> list)
    {
        foreach (var value in list)
        {
            Console.Write(value);
            Console.Write(" ");
        }
        Console.WriteLine();
    }

    static void Main(string[] args)
    {
        var tree = new BinarySearchTree<int>();

        tree.Add(10);
        tree.Add(20);
        tree.Add(30);
        tree.Add(40);
        tree.Add(50);
        tree.Add(60);
        tree.Add(70);
        tree.Add(80);
        tree.Add(90);
        tree.Add(100);
        tree.Add(110);
        Print(tree.ToList());
        _ = tree.Remove(40);
        _ = tree.Remove(80);
        Print(tree.ToList());
    }
}
