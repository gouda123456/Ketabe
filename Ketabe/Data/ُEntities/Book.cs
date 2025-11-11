using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Ketabe.Data.Entities;

// --------------------------
// 5. الكتب (Books)
// --------------------------
public class Book
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    public DateTime PublishedDate { get; set; }

    [StringLength(200)]
    public string? CoverImageUrl { get; set; } = "wwwroot/Images/Books/default.png";

    

    // علاقة بالتصنيف
    [ForeignKey(nameof(Category))]
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public bool IsDeleted { get; set; } = false; // <--- أضف هذه الخاصية

    [Required] // يجب أن يكون لكل كتاب كاتب مسجل
    [ForeignKey(nameof(Author))]
    public string AuthorId { get; set; } = string.Empty; // سمِّها AuthorId لتوضيح الدور
    public Author Author { get; set; } = null!; // خاصية الملاحة تشير إلى كيان Author

    public double AverageRating  =>
        Reviews != null && Reviews.Count > 0
            ? Reviews.Average(r => r.Rating)
            : 0.0;

    // المراجعات
    public ICollection<Review>? Reviews { get; set; }
}
