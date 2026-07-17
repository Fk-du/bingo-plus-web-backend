namespace BingoPlus.Application.Features.BookFeature.GetAllBooks;

using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Entities;

public sealed record GetAllBooksRequest;
public sealed record GetAllBooksResponse(IEnumerable<BookDto> Books);
public sealed record BookDto(Guid Id, string Title, string Author, string ISBN, decimal Price, int PublishedYear);

public sealed class GetAllBooksHandler(
    IRepository<Book> _bookRepo) : IHandler<GetAllBooksRequest, Result<GetAllBooksResponse>>
{
    public async Task<Result<GetAllBooksResponse>> HandleAsync(GetAllBooksRequest command, CancellationToken cancellationToken)
    {
        var books = await _bookRepo.GetAllAsync(cancellationToken);
        var bookDtos = books.Select(b => new BookDto(b.Id, b.Title, b.Author, b.ISBN, b.Price, b.PublishedYear)).ToList();

        return Result.Success(new GetAllBooksResponse(bookDtos));
    }
}
