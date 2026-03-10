using System;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface IBorrowingService
{
    Task<bool> BorrowBookAsync(int bookId, int memberId, DateTime borrowDate, DateTime dueDate);

    Task<bool> ReturnBookAsync(int borrowingId, DateTime returnDate);

    Task<IEnumerable<Borrowing>> GetAllBorrowingsAsync();

    Task<IEnumerable<Borrowing>> GetBorrowingHistoryAsync(int memberId);
}
