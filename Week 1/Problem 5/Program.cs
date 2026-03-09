class Program
{
    public bool isAlphaNum(char c){
        return (c >= 'a' && c <= 'z') || 
               (c >= 'A' && c <= 'Z') || 
               (c >= '0' && c <= '9');
    }   
    public bool IsPalindrome(string s) {
        // Base Case
        int l = 0;
        int r = s.Length - 1;
        while(l < r){
            while(l < r && !isAlphaNum(s[l])){
                l++;
            }
            while(r > l && !isAlphaNum(s[r])){
                r--;
            }
            if (Char.ToLower(s[l]) != Char.ToLower(s[r])) {
                return false;
            }
            l++; r--;
        }
        return true;
    }

}

class Solution
{
    
}