namespace EBook.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? ImageURL { get; set; }
        
        public ICollection<Book>? Books { get; set; }
    }
}
