using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interface;

namespace Infrastructure.Services;

public class BorrowingService:IBorrowingService
{
    private readonly DateContext context = new();

    // Borrow Book
    public async Task<bool> BorrowBookAsync(int bookId, int memberId, DateTime borrowDate, DateTime dueDate)
    {
        using var connection = context.GetDbConnection();

        // check available copies
        var checkSql = "SELECT AvailableCopies FROM Books WHERE BookId=@BookId";

        var availableCopies =
            await connection.ExecuteScalarAsync<int>(checkSql, new { BookId = bookId });

        if (availableCopies <= 0)
            return false;

        // create borrowing record
        var insertSql = @"INSERT INTO Borrowings
                          (BookId, MemberId, BorrowDate, DueDate, Fine)
                          VALUES (@BookId,@MemberId,@BorrowDate,@DueDate,0)";

        await connection.ExecuteAsync(insertSql, new
        {
            BookId = bookId,
            MemberId = memberId,
            BorrowDate = borrowDate,
            DueDate = dueDate
        });

        // decrease available copies
        var updateSql = @"UPDATE Books
                          SET AvailableCopies = AvailableCopies - 1
                          WHERE BookId=@BookId";

        await connection.ExecuteAsync(updateSql, new { BookId = bookId });

        return true;
    }

    // Get All Borrowings
    public async Task<IEnumerable<Borrowing>> GetAllBorrowingsAsync()
    {
        using var connection = context.GetDbConnection();

        var sql = "SELECT * FROM Borrowings ORDER BY BorrowingId";

        var borrowings = await connection.QueryAsync<Borrowing>(sql);

        return borrowings;
    }

    // Get Borrowing History by Member
    public async Task<IEnumerable<Borrowing>> GetBorrowingHistoryAsync(int memberId)
    {
        using var connection = context.GetDbConnection();

        var sql = @"SELECT * FROM Borrowings
                    WHERE MemberId=@MemberId
                    ORDER BY BorrowDate";

        var history = await connection.QueryAsync<Borrowing>(sql, new { MemberId = memberId });

        return history;
    }

    // Return Book
    public async Task<bool> ReturnBookAsync(int borrowingId, DateTime returnDate)
    {
        using var connection = context.GetDbConnection();

        // get borrowing info
        var getSql = @"SELECT BookId, DueDate
                       FROM Borrowings
                       WHERE BorrowingId=@BorrowingId";

        var borrowing = await connection.QuerySingleOrDefaultAsync(getSql,
            new { BorrowingId = borrowingId });

        if (borrowing == null)
            return false;

        int bookId = borrowing.bookid;
        DateTime dueDate = borrowing.duedate;

        decimal fine = 0;

        if (returnDate > dueDate)
        {
            int lateDays = (returnDate - dueDate).Days;
            fine = lateDays * 1; // 1 unit fine per day
        }

        // update borrowing
        var updateBorrowing = @"UPDATE Borrowings
                                SET ReturnDate=@ReturnDate,
                                    Fine=@Fine
                                WHERE BorrowingId=@BorrowingId";

        await connection.ExecuteAsync(updateBorrowing, new
        {
            ReturnDate = returnDate,
            Fine = fine,
            BorrowingId = borrowingId
        });

        // increase available copies
        var updateBook = @"UPDATE Books
                           SET AvailableCopies = AvailableCopies + 1
                           WHERE BookId=@BookId";

        await connection.ExecuteAsync(updateBook, new { BookId = bookId });

        return true;
    }
}
