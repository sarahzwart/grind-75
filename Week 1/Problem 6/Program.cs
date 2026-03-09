class Program
{
    public TreeNode InvertTree(TreeNode root) {
        if(root == null) return null;
        (root.left, root.right) = (InvertTree(root.right), InvertTree(root.left));
        return root;
    }

}

class Solution
{
    
}