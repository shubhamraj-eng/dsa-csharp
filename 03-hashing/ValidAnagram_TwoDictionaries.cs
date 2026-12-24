// LeetCode 242 - Valid Anagram
// Approach: Two Dictionaries + Frequency Comparison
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

        Dictionary<char, int> freq2 = new Dictionary<char, int>();

        for (int i = 0; i < t.Length; i++)
        {
            if (freq2.ContainsKey(t[i]))
                freq2[t[i]]++;
            else
                freq2[t[i]] = 1;
        }

        foreach (var item in freq)
        {
            if (!freq2.ContainsKey(item.Key))
                return false;

            if (item.Value != freq2[item.Key])
                return false;
        }

        return true;
    }
}
