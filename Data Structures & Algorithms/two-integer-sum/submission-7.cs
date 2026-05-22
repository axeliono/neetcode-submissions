public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        if(nums.Length == 2){
            return [0,1];
        }
        int[] answer = new int[2];
        Dictionary<int, int> numbers = new();
        for(int i = 0; i < nums.Length; i++){
            if(numbers.ContainsKey(target - nums[i])){
                answer = [numbers[target-nums[i]], i];
                break;
            }
            numbers.Add(nums[i], i);
        }
        return answer;
    }
}
