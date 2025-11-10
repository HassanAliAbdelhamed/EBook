using EBook.Models;
using EBook.Reposatory;
using Microsoft.EntityFrameworkCore;

namespace EBook.Reposatory
{
    public class AuthorRepo : IAuthorRepo
    {
        BookContext _bookContext;
        public AuthorRepo(BookContext _context) {
            _bookContext = _context;
        }

        public void Insert(Author author)
        {
            _bookContext.Authors.Add(author);

        }

        public void Delete(int id)
        {
            Author author = _bookContext.Authors.SingleOrDefault(x => x.Id == id);
            if (author != null) {
                _bookContext.Remove(author);
                _bookContext.SaveChanges();
            }
        }

        public Author GetById(int id) {
            return _bookContext.Authors.SingleOrDefault(e => e.Id==id);
        }
        public List<Author> GetAll()
        {
            return _bookContext.Authors.ToList();
        }
        public List<Author> GetTop5()
        {
            return _bookContext.Authors.Take(5).OrderBy(e=>e.Id).ToList();
        }

        public void Save()
        {
            _bookContext.SaveChanges();
        }

        public Author Update(int id)
        {
            throw new NotImplementedException();
        }

        public List<Author> SearchByAuthor(string title)
        {
            var query = _bookContext.Authors.AsQueryable();
            if (!string.IsNullOrEmpty(title))
            {
                query = query.Where(b => b.Name.Contains(title));
            }
            return query.ToList();
        }
        
    }
}
