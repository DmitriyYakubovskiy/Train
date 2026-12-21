namespace DotNetLab.Algorithms.Day012.CountSubarraysWithSum;

public static class CountSubarraysWithSum
{
    public static long Execute(int[] values, long target)
    {
        Dictionary<long, long> prefCounts = new Dictionary<long, long>();
        prefCounts[0] = 1;

        long pref = 0;
        long cnt = 0;

        for (int i = 0; i < values.Length; i++)
        {
            pref += values[i];
            var value = pref - target;

            if (prefCounts.TryGetValue(value, out var val))
            {
                cnt += prefCounts[value];
            }
            
            if (!prefCounts.TryGetValue(pref, out var prefCount))
            {
                prefCounts[pref] = 0;
            }

            prefCounts[pref]+=1;
        }

        return cnt;
    }
}
