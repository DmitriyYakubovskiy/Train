namespace DotNetLab.Algorithms;

public static class LongestSubarrayWithSum
{
    public static long Execute(int[] values, long target)
    {
        Dictionary<long, long> prefIndex = new Dictionary<long, long>();

        long pref = 0;
        long maxLength = 0;

        for (int i = 0; i < values.Length; i++)
        {
            pref += values[i];
            var value = pref - target;

            if (prefIndex.TryGetValue(value, out var index) && i + 1 - index > maxLength) maxLength = i + 1 - index;
            if (values[i] == target && 1 > maxLength) maxLength = 1;

            if (!prefIndex.TryGetValue(pref, out var val))
            {
                prefIndex[pref] = i;
            }
        }

        return maxLength;
    }
}
