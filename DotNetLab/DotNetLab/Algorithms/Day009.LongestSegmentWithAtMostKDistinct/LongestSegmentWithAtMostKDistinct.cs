namespace DotNetLab.Algorithms.Day009.LongestSegmentWithAtMostKDistinct;

public static class LongestSegmentWithAtMostKDistinct
{
    public static int Execute(int[] values, int k)
    {
        if (k == 0) return 0;
        if (values.Length == 0) return 0;

        var dict = new Dictionary<int, int>();
        var left = 0;
        var maxCnt = -1;

        for(int i = 0; i < values.Length; i++)
        {
            while (dict.Keys.Count >= k && !dict.TryGetValue(values[i], out var val1))
            {
                dict[values[left]] -= 1;
                if (dict[values[left]] <= 0)
                {
                    dict.Remove(values[left]);
                }
                left += 1;
            }

            if (!dict.TryGetValue(values[i], out var val2))
            {
                dict[values[i]] = 0;
            }

            dict[values[i]] += 1;
            maxCnt = Math.Max(maxCnt, i + 1 - left);
        }

        return maxCnt;
    }
}
