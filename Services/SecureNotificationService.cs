using System.Security.Principal;

namespace MiniShop.Services;

public class SecureNotificationService : INotificationService
{
    private readonly INotificationService _notificationService;
    private readonly IIdentity _identity;

    public SecureNotificationService(
        INotificationService notificationService,
        IIdentity identity)
    {
        ArgumentNullException.ThrowIfNull(notificationService);
        ArgumentNullException.ThrowIfNull(identity);

        _notificationService = notificationService;
        _identity = identity;
    }
    public void Send(string message)
    {
        if (_identity.IsAuthenticated)
        {
            _notificationService.Send(message);
        }
    }
}