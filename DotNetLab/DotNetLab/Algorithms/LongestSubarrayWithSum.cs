namespace DotNetLab.Algorithms;

public static class LongestSubarrayWithSum
{
    public static long Execute(int[] values, long target)
    {
        Dictionary<long, int> prefIndex = new Dictionary<long, int>();
        prefIndex[0] = -1;

        long pref = 0;
        long maxLength = 0;

        for (int i = 0; i < values.Length; i++)
        {
            pref += values[i];
            var value = pref - target;

            if (prefIndex.TryGetValue(value, out var index) && i - index > maxLength) maxLength = i - index;

            if (!prefIndex.TryGetValue(pref, out var val))
            {
                prefIndex[pref] = i;
            }
        }

        return maxLength;
    }
}
