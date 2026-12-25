/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */

public class Solution {
    public void ReorderList(ListNode head) {
        if (head == null || head.next == null)
            return;
        ListNode slow = head;
        ListNode fast = head;
        ListNode slowPrev = null;
        while(fast != null && fast.next!= null){
            slowPrev = slow;
            fast = fast.next.next;
            slow = slow.next;
        }
        slowPrev = slow;
        slow = slow.next;
        slowPrev.next = null;
        ListNode prev = null;
        ListNode temp = null;
        while(slow != null){
            temp = slow;
            slow = slow.next;
            temp.next = prev;
            prev = temp;
        }
        ListNode start = head;
        ListNode half = prev;
        while (start != null && half != null) {
            ListNode firstNext = start.next;
            ListNode secondNext = half.next;

            start.next = half;
            half.next = firstNext;

            start = firstNext;
            half = secondNext;
        }
    }
}
