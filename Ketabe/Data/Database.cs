
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;


namespace Ketabe.Data;

public class Database : IdentityDbContext<User, Role, string>
{
    

    public DbSet<Author> Authors { get; set; } 
    public DbSet<Book> Books { get; set; } 
    public DbSet<Category> Categories { get; set; } 
    public DbSet<Review> Reviews { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        var entityFk = builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys());

        foreach (var foreignKeys in entityFk)
        {
            foreignKeys.DeleteBehavior = DeleteBehavior.Restrict;
        }

        builder.Entity<Author>()
        .HasOne(a => a.User)       // الكاتب لديه مستخدم واحد
        .WithOne(u => u.AuthorProfile!) // المستخدم لديه بروفايل كاتب واحد (اختياري)
        .HasForeignKey<Author>(a => a.UserId); // تحديد المفتاح الخارجي/الأساسي المشترك

        builder.Entity<Book>()
            .Property(p => p.IsDeleted).HasDefaultValue(false);

        // يضمن إخفاء المستخدمين المحذوفين
        builder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);

        // يضمن إخفاء الكتب المحذوفة
        builder.Entity<Book>().HasQueryFilter(b => !b.IsDeleted);


        builder.Entity<User>().HasData(new User
        {
            Id = "admin-id-123",
            UserName = "admin",
            NormalizedUserName = "ADMIN",
            Email = "giggo343@gmail.com",
            NormalizedEmail = "giggo343@gmail.com".ToUpper(),
            EmailConfirmed = true,
            FullName = "Admin User",
            IsDeleted = false,
            PasswordHash= new PasswordHasher<User>().HashPassword(null, "Admin@12345")
        });
        builder.Entity<Role>().HasData(new Role
        {
            Id = "role-id-admin-123",
            Name = RoleConstants.Admin,
            NormalizedName = RoleConstants.Admin.ToUpper()
        },
        new Role
        {
           Id = "role-id-author-123",
            Name = RoleConstants.Author,
            NormalizedName = RoleConstants.Author.ToUpper()
        });
        builder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>
        {
            RoleId = "role-id-admin-123",
            UserId = "admin-id-123"
        },
        new IdentityUserRole<string>
        {
            RoleId = "role-id-author-123",
            UserId = "admin-id-123"
        });

    }

    override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

        optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;Initial Catalog=Ketabe;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");

        base.OnConfiguring(optionsBuilder);
    }
}

