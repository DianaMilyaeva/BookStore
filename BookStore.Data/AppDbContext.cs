
using Microsoft.EntityFrameworkCore;
using BookStore.Models;

namespace BookStore
{
    public class AppDbContext : DbContext
    {
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookAuthor> BookAuthors { get; set; }
        public DbSet<BookGenre> BookGenres { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<ReadingAccess> ReadingAccesses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=Bookstore;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BookAuthor>().HasKey(x => new { x.BookID, x.AuthorID });

            modelBuilder.Entity<BookGenre>().HasKey(x => new { x.BookID, x.GenreID });

            modelBuilder.Entity<ReadingAccess>().HasKey(x => x.AccessID);

            modelBuilder.Entity<User>()
                .HasOne<Role>()
                .WithMany()
                .HasForeignKey(x => x.RoleID);

            // Книги и издательства
            modelBuilder.Entity<Book>()
                .HasOne<Publisher>()
                .WithMany()
                .HasForeignKey(x => x.PublisherID);

            // Книги и авторы
            modelBuilder.Entity<BookAuthor>()
                .HasOne<Book>()
                .WithMany()
                .HasForeignKey(x => x.BookID);

            modelBuilder.Entity<BookAuthor>()
                .HasOne<Author>()
                .WithMany()
                .HasForeignKey(x => x.AuthorID);

            // Книги и жанры
            modelBuilder.Entity<BookGenre>()
                .HasOne<Book>()
                .WithMany()
                .HasForeignKey(x => x.BookID);

            modelBuilder.Entity<BookGenre>()
                .HasOne<Genre>()
                .WithMany()
                .HasForeignKey(x => x.GenreID);

            // Заказы и пользователи
            modelBuilder.Entity<Order>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserID);

            // Состав заказа
            modelBuilder.Entity<OrderItem>()
                .HasOne<Order>()
                .WithMany()
                .HasForeignKey(x => x.OrderID);

            modelBuilder.Entity<OrderItem>()
                .HasOne<Book>()
                .WithMany()
                .HasForeignKey(x => x.BookID);

            // Оплаты и заказы
            modelBuilder.Entity<Payment>()
                .HasOne<Order>()
                .WithMany()
                .HasForeignKey(x => x.OrderID);

            // Отзывы
            modelBuilder.Entity<Review>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserID);

            modelBuilder.Entity<Review>()
                .HasOne<Book>()
                .WithMany()
                .HasForeignKey(x => x.BookID);

            // Доступ к чтению
            modelBuilder.Entity<ReadingAccess>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserID);

            modelBuilder.Entity<ReadingAccess>()
                .HasOne<Book>()
                .WithMany()
                .HasForeignKey(x => x.BookID);
        }
    }
}
