class Program
{
    public class MyQueue {
    private Stack<int> stack1; // input stack
    private Stack<int> stack2; // output stack

    public MyQueue() {
        stack1 = new Stack<int>();
        stack2 = new Stack<int>();
    }
   
    public void Push(int x) {
        // pushes element x to the back of the queue
        stack1.Push(x);
    }
   
    public int Pop() {
        if(stack2.Count == 0){
            while(stack1.Count != 0){
                stack2.Push(stack1.Pop());
            }
        }
        return stack2.Pop();
    }
   
    public int Peek() {
        if(stack2.Count == 0){
            while(stack1.Count != 0){
                stack2.Push(stack1.Pop());
            }
        }
        return stack2.Peek();
    }
   
    public bool Empty() {
        // returns true if the queue is empty, false otherwise
        return (stack2.Count == 0) && (stack1.Count == 0);
    }
}

}

class Solution
{
    
}