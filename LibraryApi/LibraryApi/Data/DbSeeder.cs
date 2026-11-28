using LibraryApi.Models;

namespace LibraryApi.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Books.Any()) return;

        db.Books.AddRange(
            new Book { Title = "Clean Code", Author = "Robert C. Martin", Year = 2008, Quantity = 5 },
            new Book { Title = "The Pragmatic Programmer", Author = "Andrew Hunt, David Thomas", Year = 1999, Quantity = 3 },
            new Book { Title = "Design Patterns", Author = "Erich Gamma et al.", Year = 1994, Quantity = 2 },
            new Book { Title = "Refactoring", Author = "Martin Fowler", Year = 1999, Quantity = 4 },
            new Book { Title = "Dế Mèn phiêu lưu ký", Author = "Tô Hoài", Year = 1941, Quantity = 6 },
            new Book { Title = "Số đỏ", Author = "Vũ Trọng Phụng", Year = 1936, Quantity = 3 }
        );

        db.Members.AddRange(
            new Member { FullName = "Nguyễn Văn A", Email = "a@example.com" },
            new Member { FullName = "Trần Thị B", Email = "b@example.com" }
        );

        db.SaveChanges();
    }
}