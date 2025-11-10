namespace EBook.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public DateTime PublishYear { get; set; }
        public int AuthorID { get; set; }
        public int CategoryID { get; set; }
        public string? ImageURL {  get; set; } 
        public Author? Author { get; set; }
        public Category? Category { get; set; }
        public ICollection<Loan>? loans { get; set; }
    }
}
