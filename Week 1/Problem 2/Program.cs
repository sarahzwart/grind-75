class Program
{
    public bool IsValid(string s) {
        var stack = new Stack<char>();
        foreach (var c in s){
            if (c == '(' || c == '[' || c == '{'){
                stack.Push(c);
            } else {
                if (stack.Count == 0) return false;
                var lastEl = stack.Pop();
                if ((c == ')' && lastEl == '(')
                    || (c == '}' && lastEl == '{')
                    || (c == ']' && lastEl == '[')) {
                        continue;
                    }
                return false;
            }
        }
        return stack.Count == 0;
    }

}

class Solution
{
    
}