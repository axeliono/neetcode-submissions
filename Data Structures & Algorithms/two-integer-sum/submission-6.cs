public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        if(nums.Length == 2){
            return [0,1];
        }
        int[] answer = new int[2];
        Dictionary<int, int> numbers = new();
        Dictionary<int, int> duplicates = new();
        for(int i = 0; i < nums.Length; i++){
            if(numbers.ContainsKey(nums[i])){
                Console.WriteLine($"Adding duplicate nums[i]: {nums[i]}, i: {i}");
                duplicates.Add(nums[i], i);
                continue;
            }
            Console.WriteLine($"Adding nums[i]: {nums[i]}, i: {i}");
            numbers.Add(nums[i], i);
        }

        foreach(int key in numbers.Keys){
            int remainder = target - key;
            Console.WriteLine($"{remainder} = {target} - {key}");
            if(remainder == key && duplicates.ContainsKey(key)){
                answer = [numbers[key], duplicates[key]];
                break;
            }
            if(numbers.ContainsKey(remainder) && remainder != key){
                int first = numbers[remainder] >= numbers[key] ? numbers[key] : numbers[remainder];
                int second = numbers[remainder] >= numbers[key] ? numbers[remainder] : numbers[key];
                answer = [first, second];
                break;
            }
        }
        return answer;
    }
}
