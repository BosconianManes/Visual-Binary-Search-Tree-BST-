using System;
using BST_Project.Tree;
using BST_Project.Operations;

namespace BST_Project
{
    public class BinarySearchTree
    {
        private Node root = null;
        private readonly InsertOperation insertOp = new InsertOperation();
        private readonly SearchOperation searchOp = new SearchOperation();
        private readonly DeleteOperation deleteOp = new DeleteOperation();
        private readonly DisplayOperation displayOp = new DisplayOperation();

        // ========== MAIN OPERATIONS ==========

        public void Insert(int data)
        {
            root = insertOp.Insert(root, data);
        }

        public void Search(int data)
        {
            bool found = searchOp.Search(root, data);
            Console.ForegroundColor = found ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine(found
                ? $"\n✔ Value {data} found in the tree."
                : $"\n✖ Value {data} not found in the tree.");
            Console.ResetColor();
        }

        public void Delete(int data)
        {
            root = deleteOp.Delete(root, data);
        }

        public void Display()
        {
            Console.Clear();
            Console.WriteLine("=== BINARY SEARCH TREE STRUCTURE ===");
            displayOp.Display(root);
            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ReadKey();
        }

        // ========== VALIDATION & STATS ==========

        public bool IsEmpty() => root == null;

        public bool Contains(int value) => Contains(root, value);

        private bool Contains(Node node, int value)
        {
            if (node == null) return false;
            if (value == node.data) return true;
            return value < node.data
                ? Contains(node.left, value)
                : Contains(node.right, value);
        }

        public int CountNodes() => CountNodes(root);

        private int CountNodes(Node node)
        {
            if (node == null) return 0;
            return 1 + CountNodes(node.left) + CountNodes(node.right);
        }

        public int Height() => Height(root);

        private int Height(Node node)
        {
            if (node == null) return 0;
            return 1 + Math.Max(Height(node.left), Height(node.right));
        }

        public bool IsUnbalanced()
        {
            int nodes = CountNodes();
            int height = Height();
            if (nodes == 0) return false;

            double ideal = Math.Log2(nodes + 1);
            return height > ideal * 2;
        }
    }
}
