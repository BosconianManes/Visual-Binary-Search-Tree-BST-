using BST_Project.Tree;

namespace BST_Project.Operations
{
    public class DeleteOperation
    {
        public Node Delete(Node root, int key)
        {
            if (root == null) return null;

            if (key < root.data)
                root.left = Delete(root.left, key);
            else if (key > root.data)
                root.right = Delete(root.right, key);
            else
            {
                // Node with one or no child
                if (root.left == null) return root.right;
                if (root.right == null) return root.left;

                // Two children: get inorder successor
                Node successor = GetMinValueNode(root.right);
                root.data = successor.data;
                root.right = Delete(root.right, successor.data);
            }
            return root;
        }

        private Node GetMinValueNode(Node node)
        {
            Node current = node;
            while (current.left != null)
                current = current.left;
            return current;
        }
    }
}
