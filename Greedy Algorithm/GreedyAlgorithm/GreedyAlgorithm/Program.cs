
int[] prices = [40, 10, 25, 15, 50, 20];
int budget = 60;

Console.WriteLine("Prices: ");
Print(prices);

Console.WriteLine($"\nBudget: {budget}");

var selected = GreedyBuy(prices, budget);

Console.WriteLine("\nSelected (cheapest first): ");
Print(selected);

Console.WriteLine($"\nTotal cost: {selected.Sum()}");
Console.WriteLine($"Remaining budget: {budget - selected.Sum()}");

List<int> GreedyBuy(int[] prices, int budget)
{
    prices.Sort();

    List<int> selected = [];
    int remaining = budget;

    foreach (var price in prices)
    {
        if (price <= remaining)
        {
            selected.Add(price);
            remaining -= price;
        }
        else
        {
            break;
        }
    }

    return selected;
}

void Print(IEnumerable<int> arr)
{
    Console.WriteLine(string.Join(", ", arr));
}
