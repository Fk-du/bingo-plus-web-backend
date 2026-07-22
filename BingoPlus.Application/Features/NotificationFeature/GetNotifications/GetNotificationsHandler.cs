using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.NotificationFeature.GetNotifications;

public sealed class GetNotificationsHandler(
    IRepository<Notification> notificationRepository) : IHandler<GetNotificationsRequest, Result<IEnumerable<NotificationResponse>>>
{
    public async Task<Result<IEnumerable<NotificationResponse>>> HandleAsync(GetNotificationsRequest request, CancellationToken cancellationToken)
    {
        var notifications = await notificationRepository.GetAllAsync(cancellationToken);
        var userNotifications = notifications
            .Where(n => n.UserId == request.UserId)
            .OrderByDescending(n => n.CreatedOn)
            .Select(n => new NotificationResponse(
                n.Id,
                n.UserId,
                n.Title,
                n.Message,
                n.Type,
                n.IsRead,
                n.CreatedOn));

        return Result.Success(userNotifications);
    }
}

public sealed record GetNotificationsRequest(Guid UserId);

public sealed record NotificationResponse(
    Guid Id,
    Guid UserId,
    string Title,
    string Message,
    string Type,
    bool IsRead,
    DateTime CreatedOn);
