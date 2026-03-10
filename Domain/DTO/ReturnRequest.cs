using System;

namespace Domain.DTO;

public class ReturnRequest
{
    public int BorrowingId { get; set; }
    public DateTime ReturnDate { get; set; }
}
