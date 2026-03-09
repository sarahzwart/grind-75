class Program
{
     public int Search(int[] nums, int target) {
        int l = 0;
        int r = nums.Length - 1;
        while (l <= r) {
		// Start at l, move halfway toward r no overflow
            int mid = l + (r - l) / 2;
            if (nums[mid] == target) return mid;
            if (nums[mid] < target) l = mid + 1;
            else r = mid - 1;
        }
        return -1;
    }

}

class Solution
{
    
}