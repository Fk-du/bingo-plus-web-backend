using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.NotificationFeature.MarkAsRead;

public sealed class MarkAsReadHandler(
    IRepository<Notification> notificationRepository,
    IUnitOfWork unitOfWork) : IHandler<MarkAsReadRequest, Result>
{
    public async Task<Result> HandleAsync(MarkAsReadRequest request, CancellationToken cancellationToken)
    {
        var notification = await notificationRepository.GetByIdAsync(request.Id, cancellationToken);

        if (notification is null)
            return NotificationErrors.NotificationNotFound;

        notification.IsRead = true;
        notification.UpdatedOn = DateTime.UtcNow;

        await notificationRepository.UpdateAsync(notification, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }
}

public sealed record MarkAsReadRequest(Guid Id);
