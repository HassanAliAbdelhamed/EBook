using EBook.Models;
namespace EBook.DTO
{
    public class BookDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public DateTime PublishYear { get; set; }
        public int AuthorID { get; set; }
        public int CategoryID { get; set; }
        public string ImageURL { get; set; }
        public List<Author> Authors { get; set; }
        public List<Category> Categories { get; set; }

    }
}
