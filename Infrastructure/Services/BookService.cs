using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interface;

namespace Infrastructure.Services;

public class BookService : IBookService
{
    private readonly DateContext context = new();

    // Add Book
    public async Task<int> AddBookAsync(Book book)
    {
        using var connection = context.GetDbConnection();

        var sql = @"INSERT INTO Books (Title, Genre, PublicationYear, TotalCopies, AvailableCopies)
                    VALUES (@Title, @Genre, @PublicationYear, @TotalCopies, @AvailableCopies)
                    RETURNING BookId;";

        var result = await connection.ExecuteScalarAsync<int>(sql, book);
        return result;
    }

    //Delete Book
    public async Task<bool> DeleteBookAsync(int bookId)
    {
        using var connection = context.GetDbConnection();

        var checkSql = @"SELECT COUNT(*) 
                     FROM Borrowings 
                     WHERE BookId=@BookId AND ReturnDate IS NULL";

        var active = await connection.ExecuteScalarAsync<int>(checkSql, new { BookId = bookId });

        if (active > 0)
            return false;

        var sql = "DELETE FROM Books WHERE BookId=@BookId";

        var result = await connection.ExecuteAsync(sql, new { BookId = bookId });

        return result > 0;
    }

    // Get All Books
    public async Task<List<Book>> GetAllBooksAsync()
    {
        using var connection = context.GetDbConnection();

        var sql = "SELECT * FROM Books ORDER BY BookId";

        var result = await connection.QueryAsync<Book>(sql);
        return result.ToList();
    }

    // Get Book By Id
    public async Task<Book?> GetBookByIdAsync(int bookId)
    {
        using var connection = context.GetDbConnection();

        var sql = "SELECT * FROM Books WHERE BookId = @BookId";

        return await connection.QuerySingleOrDefaultAsync<Book>(sql, new { BookId = bookId });
    }

    public async Task<bool> UpdateBookAsync(Book book)
    {
        using var connection = context.GetDbConnection();

        var sql = @"UPDATE Books
                    SET Title = @Title,
                        Genre = @Genre,
                        PublicationYear = @PublicationYear,
                        TotalCopies = @TotalCopies,
                        AvailableCopies = @AvailableCopies
                    WHERE BookId = @BookId";

        var result = await connection.ExecuteAsync(sql, book);

        return result > 0;
    }
}
