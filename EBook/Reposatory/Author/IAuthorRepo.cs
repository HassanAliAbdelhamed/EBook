using EBook.Models;
namespace EBook.Reposatory
{
    public interface IAuthorRepo :ICRUD<Author>
    {
        //public List<Author> GetAll();
        public List<Author> GetTop5();
        public List<Author> SearchByAuthor(string Name);
    }
}
