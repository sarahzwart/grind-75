class Program
{
     private void Flooding_DFS(int[][] image, int r, int c, int oldColor, int color){
        if(r<0 || r>=image.Length || c<0 || c>=image[0].Length) return;
        if(image[r][c] != oldColor) return;
        image[r][c] = color;
        Flooding_DFS(image,r+1,c,oldColor,color);
        Flooding_DFS(image,r,c+1,oldColor,color);
        Flooding_DFS(image,r-1,c,oldColor,color);
        Flooding_DFS(image,r,c-1,oldColor,color);
    }
    public int[][] FloodFill(int[][] image, int sr, int sc, int color) {
        int oldColor = image[sr][sc];
        if (oldColor == color) return image;
        Flooding_DFS(image,sr, sc, oldColor, color);
        return image;
    }

}

class Solution
{
    
}