
using EBook.Models;

namespace EBook.Reposatory
{
    public class CategoryRepo : ICategoryRepo
    {
        BookContext bookContex;
        public CategoryRepo(BookContext _bookContext)
        {
            bookContex= _bookContext;
        }
        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Category> GetAll()
        {
            return bookContex.Categories.ToList();
        }

        public void Insert(Category item)
        {
            throw new NotImplementedException();
        }

        public void Save()
        {
            throw new NotImplementedException();
        }

        public Category Update(int id)
        {
            throw new NotImplementedException();
        }
        public List<Category> GetTop5()
        {
            return bookContex.Categories.Take(4).OrderBy(e=>e.Id).ToList();
        }

        public Category GetById(int id)
        {
            throw new NotImplementedException();
        }

        public List<Category> Search(string title)
        {
            var query = bookContex.Categories.AsQueryable();
            if (!string.IsNullOrEmpty(title))
            {
                query = query.Where(b => b.Name.Contains(title));
            }
            return query.ToList();
        }
    }
}
