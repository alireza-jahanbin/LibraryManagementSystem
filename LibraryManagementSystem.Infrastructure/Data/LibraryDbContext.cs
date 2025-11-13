using LibraryManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Infrastructure.Data
{
    public class LibraryDbContext : IdentityDbContext<ApplicationUser,
                                                        Microsoft.AspNetCore.Identity.IdentityRole<Guid>,
                                                        Guid>
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
        {
        }


        public DbSet<Category> Categories { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Category>(entity =>
            {

                entity.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(100);


                entity.HasMany(c => c.Books)
                    .WithOne(b => b.Category)
                    .HasForeignKey(b => b.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);


                entity.HasQueryFilter(c => !c.IsDeleted);
            });


            modelBuilder.Entity<Book>(entity =>
            {

                entity.Property(b => b.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(b => b.ISBN)
                    .IsRequired()
                    .HasMaxLength(20);


                entity.HasQueryFilter(b => !b.IsDeleted);
            });


            modelBuilder.Entity<Order>(entity =>
            {

                entity.HasOne(o => o.ApplicationUser)
                    .WithMany(u => u.Orders)
                    .HasForeignKey(o => o.ApplicationUserId)
                    .OnDelete(DeleteBehavior.Restrict);


                entity.HasMany(o => o.Items)
                    .WithOne(oi => oi.Order)
                    .HasForeignKey(oi => oi.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);


                entity.HasQueryFilter(o => !o.IsDeleted);
            });


            modelBuilder.Entity<OrderItem>(entity =>
            {

                entity.HasOne(oi => oi.Book)
                    .WithMany()
                    .HasForeignKey(oi => oi.BookId)
                    .OnDelete(DeleteBehavior.Restrict);


                entity.HasQueryFilter(i => !i.IsDeleted);
            });


        }


    }
}
