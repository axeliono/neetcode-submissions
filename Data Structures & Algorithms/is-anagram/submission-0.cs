public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length){
            return false;
        }
        if(s.Length == 1 && t.Length == 1){
            return s.Equals(t);
        }
        Dictionary<char, int> wordOne = new();
        Dictionary<char, int> wordTwo = new();

        int indexOne = 0;
        int indexTwo = 0;
        while(indexOne < s.Length || indexTwo < t.Length){
            if(indexOne < s.Length){
                ProcessDictionary(wordOne, indexOne, s);
                indexOne++;
            }
            if(indexTwo < t.Length){
                ProcessDictionary(wordTwo, indexTwo, t);
                indexTwo++;
            }
        }

        foreach(char key in wordOne.Keys){
            if(wordTwo.ContainsKey(key) == false){
                return false;
            }
            if(wordOne[key] != wordTwo[key]) {
                return false;
            }
        }
        return true;
    }

    public void ProcessDictionary(Dictionary<char, int> dict, int index, string word){
        char character = word[index];
        if(dict.ContainsKey(character)){
            int currentValue = dict[character];
            dict[character] = currentValue + 1;
        } else {
            dict.Add(character, 1);
        }      
    }
}