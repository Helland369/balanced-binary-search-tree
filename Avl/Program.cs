using Avl;


public static class Program
{
    static void PrintList(List<int> list)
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
        var tree = new AvlTree<int>();

        tree.Add(10);
        tree.Add(20);
        tree.Add(30);
        tree.Add(35);
        tree.Add(40);
        tree.Add(45);
        tree.Add(50);
        tree.Add(55);

        PrintList(tree.ToList());

        _ = tree.Remove(45);
        _ = tree.Remove(20);

        PrintList(tree.ToList());
    }
}
