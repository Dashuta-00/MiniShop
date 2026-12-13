namespace MiniShop.DataContext;

public class DataContext : IDataContext
{
    public DataContext()
    {
        Console.WriteLine("DataContext is created.");
    }
    public string GetOrder(int id)
    {
        return $"Order with №{id}";
    }
}