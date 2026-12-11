using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class BookRepository(ApplicationDbContext applicationDbContext) : IBookRepository
{
    private readonly ApplicationDbContext _context = applicationDbContext;
    public async Task Add(Book book)
    {
        using var conn = _context.Connection();
        conn.Open();
        var s = "insert into Books (title,authorId,published) values (@title,@authorid,@published)";
        await conn.ExecuteAsync(s,book);
    }

    public async Task Delete(int id)
    {
        using var conn=_context.Connection();
        conn.Open();
        var s="delete from books where Id=@id";
        await conn.ExecuteAsync(s,new {id});
    }

    public async Task<List<Book>> GetAll()
    {
        using var conn = _context.Connection();
        conn.Open();
        var s = "select * from books";
        var books = await conn.QueryAsync<Book>(s);
        return books.ToList();
    }

    public async Task<Book?> GetById(int id)
    {
        using var cn = _context.Connection();
        cn.Open();
        var s="select * from books where Id=@id";
        var book=await cn.QueryFirstOrDefaultAsync<Book>(s,new {id});
        return book;
    }

    public async Task Update(Book book)
    {
        using var con = _context.Connection();
        con.Open();
        var s= "update Books SET title = @Title,authorId = @AuthorId, published = @Published where id = @Id";
        await con.ExecuteAsync(s,book);
    }

}
