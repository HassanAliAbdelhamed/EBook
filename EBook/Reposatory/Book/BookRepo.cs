using EBook.DTO;
using EBook.Models;
using Microsoft.EntityFrameworkCore;

namespace EBook.Reposatory
{
    public class BookRepo :  IBookRepo
    {

        BookContext context;
        public BookRepo(BookContext _bookContext)
        {
            context =  _bookContext;
        }
        public void Insert(Book _book)
        {
            context.Add(_book);
        }

        public void Delete(int id)
        {
            Book removedBook = context.Books.FirstOrDefault(e => e.Id == id);
            if (removedBook != null)
            {
                context.Remove(removedBook);
            }

        }

        public List<Book> GetAll()
        {
            return context.Books.Include(e => e.Author).Include(e => e.Category).ToList();
        }

        public void Save()
        {
            context.SaveChanges();
        }

        public Book Update(int id)
        {
            return context.Books.Include(e => e.Category).Include(e => e.Author).AsSplitQuery().FirstOrDefault(e => e.Id == id);

        }
        public Book GetById(int id)
        {
            return context.Books.FirstOrDefault(e => e.Id == id);
        }
        public List<Book> GetBooksByAuthorId(int authorId)
        {
            return context.Books.Where(b => b.AuthorID == authorId).ToList();
        }
        public List<Book> Search(string title)
        {
            var query = context.Books.AsQueryable();
            if (!string.IsNullOrEmpty(title))
            {
                query = query.Where(b => b.Title.Contains(title)).Include(e=>e.Category).Include(e=>e.Author);
            }
            return query.Include(e => e.Category).Include(e => e.Author).ToList();
        }


        public List<Book> GetTop5()
        {
            return context.Books.Include(e => e.Author).Include(e => e.Category).Take(4).OrderBy(x => x.Id).ToList();
        }

        public List<Book> GetBooksByCategoryID(int categoryID)
        {
            return context.Books.Where(e=>e.CategoryID==categoryID).Include(e => e.Author).Include(e => e.Category).ToList();
        }
    }
}

