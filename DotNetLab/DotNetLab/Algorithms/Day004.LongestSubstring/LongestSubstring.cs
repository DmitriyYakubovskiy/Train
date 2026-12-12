namespace DotNetLab.Algorithms.Day004.LongestSubstring;

public class LongestSubstring
{
    private Dictionary<string, int> tests = new Dictionary<string, int>
    {
        { "abcabcbb", 3 },
        { "au", 2 },
        { "aab", 2 },
        { "abcdeafgh", 8 },
        { "abcdeafghijka", 11 },
        { "",  0 },
        { "a", 1  } ,
        { "bbbbb", 1 },
        { "pwwkew", 3 },
        { "abba", 2 },
        { "dvdf", 3 },
        { "abcdef", 6 },
        { "a b c", 3 },
        { "tmmzuxt",   5 }
    };

    public LongestSubstring()
    {
        foreach (var test in tests)
        {
            var result = GetLongestSubstring(test.Key);
            Console.WriteLine($"Input: {test.Key}, Expected: {test.Value}, Result: {result}, Passed: {result == test.Value}");
        }
    }

    public LongestSubstring(string input)
    {
        Console.WriteLine(GetLongestSubstring(input));
    }
    //abcdeafghijka
    private int GetLongestSubstring(string input)
    {
        Dictionary<char, int> charIndexMap = new Dictionary<char, int>();
        int currentIndex = 0;
        int maxLength = 0;
        int length = 0;

        for (int i = 0; i < input.Length; i++)
        {
            if (charIndexMap.TryGetValue(input[i], out int index) && charIndexMap[input[i]] >= currentIndex)
            {
                currentIndex = index + 1;
                length = i + 1 - currentIndex;
            }
            else
            {
                length += 1;
            }
            
            maxLength = Math.Max(maxLength, length);
            charIndexMap[input[i]] = i;
        }

        return maxLength;
    }
}
