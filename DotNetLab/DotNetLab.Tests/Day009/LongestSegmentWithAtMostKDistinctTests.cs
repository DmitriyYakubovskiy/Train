using DotNetLab.Algorithms.Day009.LongestSegmentWithAtMostKDistinct;
using DotNetLab.Testing.Day005.Orders;

namespace DotNetLab.Tests.Day009;
    
public class LongestSegmentWithAtMostKDistinctTests
{
    [Theory]
    [InlineData(new int[] {1, 2, 1, 3, 3, 3, 2, 2}, 2, 5)]
    [InlineData(new int[] { 4, 4, 4 }, 1, 3)]
    [InlineData(new int[] { 1, 2, 3 }, 5, 3)]
    [InlineData(new int[] { 1, 2, 3 }, 0, 0 )]
    [InlineData(new int[] {  }, 2, 0)]
    [InlineData(new int[] { 1,1,1,1,1,5}, 1, 5)]
    [InlineData(new int[] { 5,1,1,1,1,1}, 1, 5)]

    public void TestTask(int[] values, int k, int expected)
    {
        var res = LongestSegmentWithAtMostKDistinct.Execute(values, k);

        Assert.Equal(expected, res);
    }
}
