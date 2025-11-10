using EBook.Models;
namespace EBook.Reposatory
{
    public interface ICategoryRepo :ICRUD<Category>
    {
        public List<Category> GetTop5();
        public List<Category> Search(string Name);
    }
}
