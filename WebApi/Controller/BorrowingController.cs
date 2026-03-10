using System;
using Domain.DTO;
using Domain.Entities;
using Infrastructure.Interface;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controller;


[ApiController]
[Route("api/[controller]")]
public class BorrowingController : ControllerBase
{
    private readonly IBorrowingService borrowingService;

    public BorrowingController(IBorrowingService borrowingService)
    {
        this.borrowingService = borrowingService;
    }


    // GET: api/borrowing
    [HttpGet]
    public async Task<IActionResult> GetAllBorrowings()
    {
        var borrowings = await borrowingService.GetAllBorrowingsAsync();
        return Ok(borrowings);
    }

    // GET: api/borrowing/history/5
    [HttpGet("history/{memberId}")]
    public async Task<IActionResult> GetBorrowingHistory(int memberId)
    {
        var history = await borrowingService.GetBorrowingHistoryAsync(memberId);
        return Ok(history);
    }

    // POST: api/borrowing/borrow
    [HttpPost("borrow")]
    public async Task<IActionResult> BorrowBook([FromBody] BorrowRequest request)
    {
        var result = await borrowingService.BorrowBookAsync(
            request.BookId,
            request.MemberId,
            request.BorrowDate,
            request.DueDate
        );

        if (!result)
            return BadRequest("Book not available for borrowing");

        return Ok("Book borrowed successfully");
    }

    // POST: api/borrowing/return
    [HttpPost("return")]
    public async Task<IActionResult> ReturnBook([FromBody] ReturnRequest request)
    {
        var result = await borrowingService.ReturnBookAsync(request.BorrowingId, request.ReturnDate);

        if (!result)
            return BadRequest("Borrowing record not found");

        return Ok("Book returned successfully");
    }
}


