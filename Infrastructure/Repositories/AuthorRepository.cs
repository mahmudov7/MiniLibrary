using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class AuthorRepository(ApplicationDbContext applicationDbContext) : IAuthorRepository
{
    private readonly ApplicationDbContext _context = applicationDbContext;
    public async Task Add(Author author)
    {
        using var con = _context.Connection();
        con.Open();
        var s = "insert into authors (Name,Country) values (@Name,@Country)";
        await con.ExecuteAsync(s,author);
    }

    public async Task Delete(int id)
    {
        using var con = _context.Connection();
        con.Open();
        var s = "Delete from Authors where Id=@id";
        await con.ExecuteAsync(s,new {id});
    }

    public async Task<List<Author>> GetAll()
    {
        using var conn = _context.Connection();
        conn.Open();
        var s="select * from Authors";
        var b = await conn.QueryAsync<Author>(s);
        return b.ToList();
    }

    public async Task<Author?> GetById(int id)
    {
        using var conn = _context.Connection();
        conn.Open();
        var s = "select * from authors where Id=@id";
        var b = await conn.QueryFirstOrDefaultAsync<Author>(s, new{id});
        return b;
    }

    public async Task Update(Author author)
    {
        using var con = _context.Connection();
        con.Open();
        var s= "UPDATE Authors SET name = @Name, country = @Country WHERE Id = @id";
        await con.ExecuteAsync(s,author);
    }

}
