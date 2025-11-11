using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Ketabe.Data.Entities;

public class User : IdentityUser<string>
{
    [Required, StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    // صورة الملف الشخصي
    [StringLength(255)]
    public string? ProfileImageUrl { get; set; } = "/Images/Users/default.png";

    public bool IsDeleted { get; set; } = false; // <--- أضف هذه الخاصية

    // علاقة 1:1 مع Author Profile
    public virtual Author? AuthorProfile { get; set; }


    // المراجعات التي كتبها المستخدم
    public virtual ICollection<Review>? Reviews { get; set; } = new List<Review>();
}
