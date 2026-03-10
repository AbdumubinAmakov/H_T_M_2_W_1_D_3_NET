using System;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface IBookService
{
    
    // Илова кардани китоб
    Task<int> AddBookAsync(Book book);

    // Намоиши ҳамаи китобҳо
    Task<List<Book>> GetAllBooksAsync();

    // Дидани маълумоти пурра аз рӯи BookId
    Task<Book?> GetBookByIdAsync(int bookId);

    // Таҳрир кардани маълумоти китоб
    Task<bool> UpdateBookAsync(Book book);

    // Ҳазфи китоб
    Task<bool> DeleteBookAsync(int bookId);
}
