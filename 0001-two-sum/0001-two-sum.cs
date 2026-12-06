public class Solution {
    public int[] TwoSum(int[] nums, int target) { 
        var map = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++) {
            int complement = target - nums[i];

            if (map.TryGetValue(complement, out int Index)) {
                return new int[] { Index, i };
            }

            if (!map.ContainsKey(nums[i]));
                map[nums[i]] = i;
            
        }
        
        return Array.Empty<int>();
    }
}