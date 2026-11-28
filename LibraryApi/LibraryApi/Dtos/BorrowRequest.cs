using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Dtos;

public class BorrowRequest
{
    [Range(1, int.MaxValue)]
    public int BookId { get; set; }

    [Range(1, int.MaxValue)]
    public int MemberId { get; set; }

    [Range(1, 30)]
    public int Days { get; set; } = 14;
}