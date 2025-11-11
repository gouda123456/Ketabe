using System.ComponentModel.DataAnnotations;

namespace Ketabe.Models;

public static class BookDTOs
{
    // 1. BookCreationDto.cs - لإنشاء كتاب جديد
    public class BookCreationDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        public DateTime PublishedDate { get; set; }

        [Required]
        public int CategoryId { get; set; }

        // الصورة سيتم استقبالها كـ IFormFile في الـ Controller
    }

    // 2. BookUpdateDto.cs - لتعديل كتاب موجود
    public class BookUpdateDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        public int CategoryId { get; set; }
    }
}
