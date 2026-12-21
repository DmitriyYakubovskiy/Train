using DotNetLab.Algorithms.Day012.CountSubarraysWithSum;

namespace DotNetLab.Tests.Day012;
    
public class CountSubarraysWithSumTests
{
    [Theory]
    [InlineData(new int[] { 1, 1, 1 },2,2)]
    [InlineData(new int[] { 1, -1, 1 }, 1, 3)]
    [InlineData(new int[] { 0, 0, 0 }, 0, 6)]
    [InlineData(new int[] { 2, -1 }, 1, 1 )]
    [InlineData(new int[] {  }, 0, 0)]
    [InlineData(new int[] {5,5,5,5,5,5, 1 }, 31, 1)]
    [InlineData(new int[] { 5, 5, 5, 5, 5, 5, 5 }, 30, 2)]
    [InlineData(new int[] { -5, 1, 1}, 1, 2)]
    [InlineData(new int[] { -2, 1, 2 }, 1, 2)]
    public void TestTask(int[] values, long k, long expected)
    {
        var res = CountSubarraysWithSum.Execute(values, k);

        Assert.Equal(expected, res);
    }
}
