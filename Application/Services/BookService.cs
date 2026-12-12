
using Application.DTOs;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class BookService(IBookRepository bookRepository): IBookService
{
    private readonly IBookRepository repository = bookRepository;

    public async Task Add(AddBook dto)
    {
        var book = new Book()
        {
            Title = dto.Title,
            AuthorId = dto.AuthorId,
            Published = dto.Published
        };
        await repository.Add(book);
    }

    public async Task Delete(int id)
    {
        await repository.Delete(id);
    }

    public async Task<BookDto> GetById(int id)
    {
        var book = await repository.GetById(id);
        var bookdto = new BookDto()
        {
            Id = book.Id,
            Title = book.Title,
            AuthorId = book.AuthorId,
            Published = book.Published
        };
        return bookdto;
    }

    public async Task<List<BookDto>> GetAll()
    {
        var books = await repository.GetAll();
        var result = books.Select(x=>new BookDto()
        {
            Id = x.Id,
            Title = x.Title,
            AuthorId = x.AuthorId,
            Published = x.Published
        }).ToList();
        
        return result;
    }
    public async Task Update(BookDto book)
    {
        var books = await repository.Update(Book bok);
        var bok = new Book()
        {
            Id = book.Id,
            Title = book.Title,
            AuthorId = book.AuthorId,
            Published = book.Published
        };
        return bok;
    }

}
