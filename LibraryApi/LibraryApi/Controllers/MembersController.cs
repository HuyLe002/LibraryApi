using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly AppDbContext _db;

    public MembersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<Member>>> GetAll()
    {
        return await _db.Members.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Member>> GetById(int id)
    {
        var member = await _db.Members.FindAsync(id);
        if (member is null) return NotFound();
        return member;
    }

    [HttpPost]
    public async Task<ActionResult<Member>> Create(MemberRequest request)
    {
        var emailExists = await _db.Members
            .AnyAsync(m => m.Email == request.Email);
        if (emailExists) return Conflict("Email đã tồn tại.");

        var member = new Member
        {
            FullName = request.FullName,
            Email = request.Email
        };
        _db.Members.Add(member);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = member.Id }, member);
    }
}