using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ketabe.Data.Entities;

// --------------------------
// 3. المؤلفين (Authors)
// --------------------------
public class Author
{
    


    [StringLength(500)]
    public string? Bio { get; set; }


    // ربط مع المستخدم
    [Key]
    public string UserId { get; set; } = string.Empty;
    public User User { get; set; } = null!;

        

    // الكتب اللي كتبها
    public ICollection<Book>? Books { get; set; }
}
