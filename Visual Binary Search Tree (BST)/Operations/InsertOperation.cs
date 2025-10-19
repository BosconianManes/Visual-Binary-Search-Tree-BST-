using BST_Project.Tree;

namespace BST_Project.Operations
{
    public class InsertOperation
    {
        public Node Insert(Node root, int value)
        {
            if (root == null)
                return new Node(value);

            if (value < root.data)
                root.left = Insert(root.left, value);
            else if (value > root.data)
                root.right = Insert(root.right, value);

            return root;
        }
    }
}
