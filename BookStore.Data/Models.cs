namespace BookStore.Models
{
    public class Role
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; }
    }

    public class User
    {
        public int UserID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string PasswordHash { get; set; }
        public int RoleID { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string AccountStatus { get; set; }
    }

    public class Publisher
    {
        public int PublisherID { get; set; }
        public string PublisherName { get; set; }
    }

    public class Author
    {
        public int AuthorID { get; set; }
        public string AuthorName { get; set; }
    }

    public class Genre
    {
        public int GenreID { get; set; }
        public string GenreName { get; set; }
    }

    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public int PublisherID { get; set; }
        public int PublicationYear { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public DateTime DateAdded { get; set; }
    }

    public class BookAuthor
    {
        public int BookID { get; set; }
        public int AuthorID { get; set; }
    }

    public class BookGenre
    {
        public int BookID { get; set; }
        public int GenreID { get; set; }
    }

    public class Order
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public int UserID { get; set; }
        public decimal TotalAmount { get; set; }
        public string OrderStatus { get; set; }
    }

    public class OrderItem
    {
        public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        public int BookID { get; set; }
        public decimal PriceAtPurchase { get; set; }
    }

    public class Payment
    {
        public int PaymentID { get; set; }
        public int OrderID { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime? PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentStatus { get; set; }
    }

    public class Review
    {
        public int ReviewID { get; set; }
        public int UserID { get; set; }
        public int BookID { get; set; }
        public int Rating { get; set; }
        public string ReviewText { get; set; }
    }

    public class ReadingAccess
    {
        public int AccessID { get; set; }
        public int UserID { get; set; }
        public int BookID { get; set; }
        public string AccessStatus { get; set; }
    }
}
