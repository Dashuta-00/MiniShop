using MiniShop.DataContext;

namespace MiniShop.Services;

public class OrderService(
    IDataContext dataContext,
    INotificationService notificationService)
{
    public void PrintOrder(int orderId)
    {
        var order = dataContext.GetOrder(orderId);
        Console.WriteLine(order);
        notificationService.Send(order);
    }
}