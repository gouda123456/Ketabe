using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Ketabe.Data.Entities;

// --------------------------
// 2. الأدوار (Roles)
// --------------------------
public class Role : IdentityRole<string>
{
    [StringLength(250)]
    public string? Description { get; set; }
}
