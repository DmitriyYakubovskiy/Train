var numbers = new List<int> { 1, 2, 3 }; //1 2 3

var query = numbers 
    .Where(n => n % 2 == 0) // тут только запрос
    .Select(n =>
    {
        Console.WriteLine($"Select {n}");
        return n * 10;
    });

numbers.Add(4); 
Console.WriteLine(query.First());// 2 20

var snapshot = query.ToList();// 20 40
numbers.Add(6);

Console.WriteLine(string.Join(", ", snapshot)); // 20 40
Console.WriteLine(string.Join(", ", query));// а ну тут если автоматом выполнится query то 20 40 60