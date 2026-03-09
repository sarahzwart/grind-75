class Program
{
    public int MaxProfit(int[] prices) {
        int maxP = 0;
        int l = 0;
        int r = 1;
        while(r < prices.Length){
            if(prices[l] < prices[r]){
                int dif = prices[r] - prices[l];
                maxP = Math.Max(dif, maxP);
            } else {
                l = r;
            }
            r++;
        }
        return maxP;
    }

}

class Solution
{
    
}