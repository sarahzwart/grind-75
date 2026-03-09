class Program
{
    public ListNode MergeTwoLists(ListNode list1, ListNode list2) {
        if (list2 == null) return list1;
        if (list1 == null) return list2;
        ListNode node = new ListNode();
        ListNode tail = node;
        while((list1 != null) && (list2 != null)) {
            if(list1.val > list2.val){
                tail.next = list2;
                list2 = list2.next;
            }
            else {
                tail.next = list1;
                list1 = list1.next;
            }
            tail = tail.next;
        }
        tail.next = list1 == null ? list2 : list1;
        return node.next;
    }

}

class Solution
{
    
}