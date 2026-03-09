class Program
{
    public int Check(TreeNode root){
        if (root == null) return 0;
        int left = Check(root.left);
        if (left == -1) return -1;   // left subtree unbalanced
        int right = Check(root.right);
        if (right == -1) return -1;  // right subtree unbalanced
        if (Math.Abs(left - right) > 1) return -1; // current node unbalanced
        return 1 + Math.Max(left, right);
    }
    public bool IsBalanced(TreeNode root) {
        return Check(root) != -1;
    }

}

class Solution
{
    
}