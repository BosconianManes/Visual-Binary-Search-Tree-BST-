using BST_Project.Tree;

namespace BST_Project.Operations
{
    public class SearchOperation
    {
        public bool Search(Node root, int value)
        {
            if (root == null) return false;
            if (root.data == value) return true;
            return value < root.data
                ? Search(root.left, value)
                : Search(root.right, value);
        }
    }
}
