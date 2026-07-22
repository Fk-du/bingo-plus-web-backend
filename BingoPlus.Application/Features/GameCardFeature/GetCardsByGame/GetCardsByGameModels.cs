using BingoPlus.Application.Features.GameCardFeature.PurchaseCards;
using BingoPlus.Domain.Entities;
using System.Text.Json;

namespace BingoPlus.Application.Features.GameCardFeature.GetCardsByGame;

public sealed record GetCardsByGameRequest(Guid GameId, Guid PlayerId);

public sealed record GetCardsByGameResponse(Guid GameId, List<CardResponse> Cards);
