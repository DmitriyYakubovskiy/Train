namespace DotNetLab.Linq.Day002.OrderStatistics;

record User(int Id, string Name);

record Order(int Id, int UserId, decimal Amount, string Status);

public class OrderStatistics
{
    List<User> users = new List<User>
    {
        new(1, "Ivan"),
        new(2, "Anna"),
        new(3, "Oleg"),
        new(4, "Petr")
    };

    List<Order> orders = new List<Order>
    {
        new(1, 1, 5000, "Completed"),
        new(2, 1, 3000, "Created"),
        new(3, 1, 7000, "Completed"),
        new(4, 2, 4000, "Completed"),
        new(5, 3, 2000, "Cancelled")
    };

    public OrderStatistics()
    {
        //var res = users.Select(x => new
        //{
        //    UserId = x.Id,
        //    Name = x.Name,
        //    CompletedCount = orders.Count(o => o.UserId == x.Id && o.Status == "Completed"),
        //    TotalAmount = orders.Sum(o => o.UserId == x.Id && o.Status == "Completed" ? o.Amount : 0)
        //}).OrderByDescending(x => x.TotalAmount).ThenBy(x => x.UserId);

        var res = orders.GroupBy(o => o.UserId).Select(g => new
        {
            UserId = g.Key,
            Name = users.First(u => u.Id == g.Key).Name,
            CompletedCount = g.Count(o => o.Status == "Completed"),
            TotalAmount = g.Sum(o => o.Status == "Completed" ? o.Amount : 0)
        }).OrderByDescending(x => x.TotalAmount).ThenBy(x => x.UserId);

        var res2 = orders.Where(x => x.Status == "Completed").GroupBy(o => o.UserId).Select(g => new
        {
            UserId = g.Key,
            CompletedCount = g.Count(),
            TotalAmount = g.Sum(o => o.Amount)
        }).ToDictionary(x => x.UserId, x => new { x.CompletedCount, x.TotalAmount });

        var res3 = users.Select(x => new
        {
            UserId = x.Id,
            Name = x.Name,
            CompletedCount = res2.TryGetValue(x.Id, out var userStats) ? userStats.CompletedCount : 0,
            TotalAmount = res2.TryGetValue(x.Id, out userStats) ? userStats.TotalAmount : 0
        }).OrderByDescending(x => x.TotalAmount).ThenBy(x => x.UserId);

        foreach (var user in res3.ToList())
        {
            Console.WriteLine($"Id: {user.UserId}, User: {user.Name}, Completed Orders: {user.CompletedCount}, Total Amount: {user.TotalAmount}");
        }
    }   
}
