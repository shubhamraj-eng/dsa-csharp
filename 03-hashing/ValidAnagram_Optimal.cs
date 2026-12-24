// LeetCode 242 - Valid Anagram
// Approach: Single Dictionary + Early Return
// Average Time Complexity: O(n)
// Auxiliary Space Complexity: O(k)
// k = number of distinct characters (maximum 26 for lowercase English)

using System.Collections.Generic;

public class Solution
{
    public bool IsAnagram(string s, string t)
    {
        if (s.Length != t.Length)
            return false;

        Dictionary<char, int> freq = new Dictionary<char, int>();

        for (int i = 0; i < s.Length; i++)
        {
            if (freq.ContainsKey(s[i]))
                freq[s[i]]++;
            else
                freq[s[i]] = 1;
        }

        for (int i = 0; i < t.Length; i++)
        {
            if (freq.ContainsKey(t[i]))
            {
                freq[t[i]]--;

                if (freq[t[i]] < 0)
                    return false;
            }
            else
            {
                return false;
            }
        }

        return true;
    }
}
