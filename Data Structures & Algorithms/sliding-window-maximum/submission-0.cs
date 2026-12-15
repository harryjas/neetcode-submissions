public class Solution {
    public int[] MaxSlidingWindow(int[] nums, int k) {
        LinkedList<int> deque = new(); // Stores INDICES, not values
        List<int> ans = new();

        for (int i = 0; i < nums.Length; i++) {
            // 1. Remove index from front if it's out of the current window
            if (deque.Count > 0 && deque.First.Value <= i - k) {
                deque.RemoveFirst();
            }

            // 2. Pop all smaller elements from the back (use WHILE, not IF)
            while (deque.Count > 0 && nums[deque.Last.Value] < nums[i]) {
                deque.RemoveLast();
            }

            // 3. Add current index to the back
            deque.AddLast(i);

            // 4. Start recording answers once the first window of size k is full
            if (i >= k - 1) {
                ans.Add(nums[deque.First.Value]);
            }
        }

        return ans.ToArray();
    }
}
