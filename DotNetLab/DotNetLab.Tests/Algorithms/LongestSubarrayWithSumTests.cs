using DotNetLab.Algorithms;

namespace DotNetLab.Tests.Algorithms;

public class LongestSubarrayWithSumTests
{
    [Theory]
    [InlineData(new int[] { 1, -1, 1, 1, -1 }, 1, 5)]
    [InlineData(new int[] { 3, -1, 2, 1 }, 3, 2)]
    [InlineData(new int[] { 0, 0, 0 }, 0, 3)]
    [InlineData(new int[] { 2, 2 }, 3, 0)]
    [InlineData(new int[] { }, 2, 0)]
    [InlineData(new int[] { 1, 1, 1, 1, 1, 5 }, 1, 1)]
    [InlineData(new int[] { 5, 1, 1, 1, 1, 1 }, 1, 1)]
    [InlineData(new int[] { 5, 1, 1, 1, 1, 1 }, 5, 5)]
    [InlineData(new int[] { 5, 1, 1, 1, 1, 1 }, 6, 2)]
    [InlineData(new int[] { 1 }, 1, 1)]
    [InlineData(new int[] { 1, 1 }, 2, 2)]

    public void TestTask(int[] values, int k, int expected)
    {
        var res = LongestSubarrayWithSum.Execute(values, k);

        Assert.Equal(expected, res);
    }
}
