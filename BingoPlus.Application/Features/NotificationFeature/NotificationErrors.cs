using BingoPlus.Domain.Abstractions.Errors;

namespace BingoPlus.Application.Features.NotificationFeature;

public static class NotificationErrors
{
    public static Error NotificationNotFound =>
        Error.NotFound("Notification.NotFound", "Notification not found");
}
