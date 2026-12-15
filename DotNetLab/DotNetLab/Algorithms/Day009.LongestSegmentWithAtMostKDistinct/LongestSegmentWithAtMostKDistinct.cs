namespace DotNetLab.Algorithms.Day009.LongestSegmentWithAtMostKDistinct;

public static class LongestSegmentWithAtMostKDistinct
{
    public static int Execute(int[] values, int k)
    {
        if (k == 0) return 0;
        if (values.Length == 0) return 0;

        var dict = new Dictionary<int, int>();
        var start = 0;
        var maxCnt = -1;

        for(int i = 0; i < values.Length; i++)
        {
            if(dict.Keys.Count >= k && !dict.TryGetValue(values[i], out var val))
            {
                var key = dict.Keys.Where(x => dict[x] == dict.Values.Min()).FirstOrDefault();
                start = dict[key] + 1;
                dict.Remove(key);
            }

            dict[values[i]] = i;
            maxCnt = Math.Max(maxCnt, i + 1 - start);
        }

        return maxCnt;
    }
}
