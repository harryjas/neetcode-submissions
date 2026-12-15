public class Solution {
    public int LengthOfLongestSubstring(string s) {
        int[] mp = new int[128];
        Array.Fill(mp,-1);
        int n = s.Length;
        if(n <=1){
            return n;
        }
        int ans = 0;
        int prevIdx = 0;
        for(int i =0;i<n;i++){
            char c = s[i];
            if(mp[c] != -1){
                prevIdx = Math.Max(prevIdx, mp[c] + 1);
            }
            mp[c] = i;
            ans = Math.Max(ans, i - prevIdx + 1);
        }
        return ans;
    }
}
