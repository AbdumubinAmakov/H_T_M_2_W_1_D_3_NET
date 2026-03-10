using System;
using Domain.Entities;
using Infrastructure.Interface;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controller;

    
[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{
    private readonly IBookService bookService=new BookService();

   

    // GET: api/book
    [HttpGet]
    public async Task<IActionResult> GetAllBooks()
    {
        var books = await bookService.GetAllBooksAsync();
        return Ok(books);
    }

    // GET: api/book/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBookById(int id)
    {
        var book = await bookService.GetBookByIdAsync(id);

        if (book == null)
            return NotFound("Book not found");

        return Ok(book);
    }

    // POST: api/book
    [HttpPost]
    public async Task<IActionResult> AddBook([FromBody] Book book)
    {
        var id = await bookService.AddBookAsync(book);

        return Ok(new { BookId = id });
    }

    // PUT: api/book
    [HttpPut]
    public async Task<IActionResult> UpdateBook([FromBody] Book book)
    {
        var result = await bookService.UpdateBookAsync(book);

        if (!result)
            return NotFound("Book not found");

        return Ok("Book updated successfully");
    }

    // DELETE: api/book/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var result = await bookService.DeleteBookAsync(id);

        if (!result)
            return BadRequest("Book cannot be deleted (maybe active borrowing)");

        return Ok("Book deleted successfully");
    }
}
