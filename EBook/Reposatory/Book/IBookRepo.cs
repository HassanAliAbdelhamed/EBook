using EBook.Models;
namespace EBook.Reposatory
{
    public interface IBookRepo :ICRUD<Book>
    {
        public Book GetById(int id);
        public List<Book> Search(string title);
        public List<Book> GetTop5();
        public List<Book> GetBooksByCategoryID(int categoryID);
    }
}
