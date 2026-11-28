using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly AppDbContext _db;

    public LoansController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<LoanResponse>>> GetAll(bool? activeOnly)
    {
        var query = _db.Loans
            .Include(l => l.Book)
            .Include(l => l.Member)
            .AsQueryable();

        if (activeOnly == true)
        {
            query = query.Where(l => l.ReturnedAt == null);
        }

        var loans = await query
            .OrderByDescending(l => l.BorrowedAt)
            .ToListAsync();

        return loans.Select(ToResponse).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LoanResponse>> GetById(int id)
    {
        var loan = await _db.Loans
            .Include(l => l.Book)
            .Include(l => l.Member)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (loan is null) return NotFound();
        return ToResponse(loan);
    }

    [HttpPost]
    public async Task<ActionResult<LoanResponse>> Borrow(BorrowRequest request)
    {
        var book = await _db.Books.FindAsync(request.BookId);
        if (book is null) return NotFound("Không tìm thấy sách.");

        var member = await _db.Members.FindAsync(request.MemberId);
        if (member is null) return NotFound("Không tìm thấy thành viên.");

        if (book.Quantity <= 0)
            return Conflict("Sách đã hết, không thể mượn.");

        var loan = new Loan
        {
            Book = book,
            Member = member,
            BorrowedAt = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(request.Days)
        };

        book.Quantity -= 1;
        _db.Loans.Add(loan);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = loan.Id }, ToResponse(loan));
    }

    [HttpPost("{id}/return")]
    public async Task<ActionResult<LoanResponse>> Return(int id)
    {
        var loan = await _db.Loans
            .Include(l => l.Book)
            .Include(l => l.Member)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (loan is null) return NotFound();
        if (loan.ReturnedAt is not null)
            return Conflict("Phiếu mượn này đã được trả rồi.");

        loan.ReturnedAt = DateTime.UtcNow;
        loan.Book.Quantity += 1;
        await _db.SaveChangesAsync();

        return ToResponse(loan);
    }

    private static LoanResponse ToResponse(Loan loan) => new()
    {
        Id = loan.Id,
        BookId = loan.BookId,
        BookTitle = loan.Book.Title,
        MemberId = loan.MemberId,
        MemberName = loan.Member.FullName,
        BorrowedAt = loan.BorrowedAt,
        DueDate = loan.DueDate,
        ReturnedAt = loan.ReturnedAt,
        IsOverdue = loan.ReturnedAt is null && loan.DueDate < DateTime.UtcNow
    };
}