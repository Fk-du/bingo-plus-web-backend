using BingoPlus.Domain.Entities;
using System.Text.Json;

namespace BingoPlus.Application.Features.GameCardFeature.PurchaseCards;

public sealed record PurchaseCardsRequest(Guid GameId, Guid PlayerId, int Quantity);

public sealed record PurchaseCardsResponse(Guid GameId, List<CardResponse> Cards);

public sealed record CardResponse(
    Guid Id,
    Guid GameId,
    Guid PlayerId,
    int CardNumber,
    JsonDocument? Numbers,
    DateTime PurchasedAt);
