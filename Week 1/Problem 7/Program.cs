class Program
{
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length){
            return false;
        }
        char[] alphanum = new char[26];
        for(int i = 0; i< s.Length; i++){
            alphanum[s[i] - 'a']++;
            alphanum[t[i] - 'a']--;
        }
        foreach(int n in alphanum){
            if(n != 0){
                return false;
            }
        }
        return true;
    }

}

class Solution
{
    
}