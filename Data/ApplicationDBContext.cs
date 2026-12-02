using BookDatabaseAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace BookDatabaseAPI.Data
{
    public class ApplicationDBContext : IdentityDbContext<AppUser>
    {
        //constructor
        public ApplicationDBContext(DbContextOptions dbContextOptions)
        : base(dbContextOptions) 
        { 
        
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<UserBooks> UserBooks { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            List<IdentityRole> roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                },
                new IdentityRole
                {
                    Name = "User",
                    NormalizedName = "USER"
                }
            };
            builder.Entity<IdentityRole>().HasData(roles);

            builder.Entity<UserBooks>()
            .HasOne(ub => ub.AppUser)
            .WithMany(u => u.UserBooks)
            .HasForeignKey(ub => ub.AppUserId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<UserBooks>()
                .HasOne(ub => ub.Book)
                .WithMany(b => b.UserBooks)
                .HasForeignKey(ub => ub.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            // Enforce valid status values
            builder.Entity<UserBooks>()
                .Property(ub => ub.Status)
                .HasDefaultValue("Unread");
        } // end on model creating method
    }
}
