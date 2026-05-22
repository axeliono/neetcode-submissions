public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> numberOfCharacters = new();
        foreach(string str in strs){
            int[] characters = new int[26];
            foreach(char x in str){
                int charIndex = x - 'a';
                characters[charIndex] = characters[charIndex] + 1;
            }
            string key = string.Join(",", characters);
            if(numberOfCharacters.ContainsKey(key)){
                numberOfCharacters[key].Add(str);
                continue;
            }
            numberOfCharacters.Add(key, new List<string>(){str});
        }
        return numberOfCharacters.Values.ToList();
    }
}
