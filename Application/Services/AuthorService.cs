
using Application.DTOs;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class AuthorService(IAuthorRepository authorRepository): IAuthorService
{
    private readonly IAuthorRepository repository = authorRepository;

    public async Task Add(AddAuthor dto)
    {
        var author = new Author()
        {
            Name = dto.Name,
            Country = dto.Country
        };
        await repository.AddAuthorAsync(author);
    }

    public async Task Delete(int id)
    {
        await repository.Delete(id);
    }

    public async Task<AuthorDto> GetById(int id)
    {
        var author = await repository.GetById(id);
        var authorDto = new AuthorDto()
        {
            Id = author.Id,
            Name = author.Name,
            Country = author.Country
        };
        return authorDto;
    }

    public async Task<List<AuthorDto>> GetAll()
    {
        var authors = await repository.GetAll();
        var result = authors.Select(x=>new AuthorDto()
        {
            Id = x.Id,
            Name = x.Name,
            Country = x.Country
        }).ToList();
        
        return result;
    }

    public Task Update(AuthorDto author)
    {
        var authors = await repository.Update(Author authr);
        var authr = new Book()
        {
            Id = author.Id,
            Name = author.Name,
            Country = author.Country,
        };
        return authr;
    }
}
