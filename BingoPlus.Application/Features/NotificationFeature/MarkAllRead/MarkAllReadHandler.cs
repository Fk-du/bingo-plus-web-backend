using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.NotificationFeature.MarkAllRead;

public sealed class MarkAllReadHandler(
    IRepository<Notification> notificationRepository,
    IUnitOfWork unitOfWork) : IHandler<MarkAllReadRequest, Result>
{
    public async Task<Result> HandleAsync(MarkAllReadRequest request, CancellationToken cancellationToken)
    {
        var notifications = await notificationRepository.GetAllAsync(cancellationToken);
        var unreadNotifications = notifications
            .Where(n => n.UserId == request.UserId && !n.IsRead)
            .ToList();

        foreach (var notification in unreadNotifications)
        {
            notification.IsRead = true;
            notification.UpdatedOn = DateTime.UtcNow;
            await notificationRepository.UpdateAsync(notification, cancellationToken);
        }

        await unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }
}

public sealed record MarkAllReadRequest(Guid UserId);
