using System.ComponentModel.DataAnnotations;

namespace Ketabe.Data.Entities;

// --------------------------
// 4. التصنيفات (Categories)
// --------------------------
public class Category
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    public ICollection<Book>? Books { get; set; }
}
