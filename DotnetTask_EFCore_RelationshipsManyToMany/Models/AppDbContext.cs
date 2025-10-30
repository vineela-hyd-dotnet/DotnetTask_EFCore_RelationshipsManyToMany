using ManyToManyAPI_Demo.Models;
using Microsoft.EntityFrameworkCore;

namespace DotnetTask_EFCore_RelationshipsManyToMany.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
                    : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<BookOrder> BookOrders { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BookOrder>()
                .HasKey(bo => new { bo.BookId, bo.OrderId });

            modelBuilder.Entity<BookOrder>()
                .HasOne(bo => bo.Book)
                .WithMany(b => b.Orders)
                .HasForeignKey(bo => bo.BookId);

            modelBuilder.Entity<BookOrder>()
                .HasOne(bo => bo.Order)
                .WithMany(o => o.Books)
                .HasForeignKey(bo => bo.OrderId);

            base.OnModelCreating(modelBuilder);
        }

    }
}