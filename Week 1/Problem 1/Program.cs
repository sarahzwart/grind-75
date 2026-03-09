class Program
{
   public int[] TwoSum(int[] nums, int target) {
        if(nums.Length < 2){
            return [];
        }
        Dictionary<int,int> map = new Dictionary<int,int>();
        for(int i = 0; i <nums.Length; i++){
            int dif = target - nums[i];
            if(map.ContainsKey(dif)){
                return [i, map[dif]];
            }
            map[nums[i]] = i;
        }
        return [];
    }
 
}

class Solution
{
    
}