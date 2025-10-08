public class Node
{
    public int Key;
    public Node Left, Right;

    public Node(int item)
    {
        Key = item;
        Left = Right = null;
    }
}

public class GfG
{
    public static void Main()
    {
        Node root = new Node(50);
        root.Left = new Node(30);
        root.Right = new Node(70);
        root.Left.Left = new Node(20);
        root.Left.Right = new Node(40);
        root.Right.Left = new Node(60);
        root.Right.Right = new Node(80);

        Node result = SearchTree(80, root);

        if (result != null)
        {
            Console.WriteLine(
        }

    }

    static Node SearchTree(int val, Node root)
    {
        if (root == null || root.Key == val)
            return root;

        if (val > root.Key)
            return SearchTree(val, root.Right);
        else
            return SearchTree(val, root.Left);
        
            
    }
}
