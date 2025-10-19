using System;
using System.Collections.Generic;
using BST_Project.Tree;

namespace BST_Project.Operations
{
    public class DisplayOperation
    {
        public void Display(Node root)
        {
            if (root == null)
            {
                Console.WriteLine("[Tree is empty]");
                return;
            }

            int height = GetHeight(root);
            int cellWidth = 3;
            Queue<Node> queue = new Queue<Node>();
            queue.Enqueue(root);

            int level = 0;
            int itemsInLevel = 1;

            while (queue.Count > 0)
            {
                int nextLevelCount = 0;
                int spaces = (int)Math.Pow(2, (height - level - 1)) * cellWidth / 2;
                PrintSpaces(spaces);

                List<Node> next = new List<Node>();
                for (int i = 0; i < itemsInLevel; i++)
                {
                    if (queue.Count == 0) break;
                    Node n = queue.Dequeue();

                    if (n != null)
                    {
                        Console.Write(n.data.ToString().PadLeft(2, ' '));
                        next.Add(n.left);
                        next.Add(n.right);
                        nextLevelCount += 2;
                    }
                    else
                    {
                        Console.Write("  ");
                        next.Add(null);
                        next.Add(null);
                        nextLevelCount += 2;
                    }

                    int between = (int)Math.Pow(2, (height - level)) * cellWidth - 2;
                    PrintSpaces(between);
                }
                Console.WriteLine();

                if (level < height - 1)
                {
                    for (int line = 1; line <= 2; line++)
                    {
                        int leftPad = spaces - line;
                        PrintSpaces(leftPad);

                        for (int i = 0; i < itemsInLevel; i++)
                        {
                            Node left = next[i * 2];
                            Node right = next[i * 2 + 1];

                            Console.Write(left != null ? "/" : " ");
                            PrintSpaces(line * 2 - 1);
                            Console.Write(right != null ? "\\" : " ");

                            int gap = (int)Math.Pow(2, (height - level)) * cellWidth - (line * 2);
                            PrintSpaces(gap);
                        }
                        Console.WriteLine();
                    }
                }

                foreach (var node in next) queue.Enqueue(node);
                itemsInLevel = nextLevelCount;
                level++;
                if (level >= height) break;
            }
        }

        private int GetHeight(Node n)
        {
            if (n == null) return 0;
            return 1 + Math.Max(GetHeight(n.left), GetHeight(n.right));
        }

        private void PrintSpaces(int count)
        {
            for (int i = 0; i < count; i++)
                Console.Write(" ");
        }
    }
}
