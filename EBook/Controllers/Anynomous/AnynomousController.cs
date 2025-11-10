using EBook.DTO;
using EBook.Models;
using EBook.Reposatory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EBook.Controllers
{
    [Authorize]
    public class AnynomousController : Controller
    {
        IBookRepo bookRepo;
        ICategoryRepo categoryRepo;
        IAuthorRepo authorRepo;
        SignInManager<ApplicationUser> signInManager;
        public AnynomousController(IBookRepo _bookRepo,ICategoryRepo _categoryRepo,IAuthorRepo _authorRepo,SignInManager<ApplicationUser> _signInManager)
        {
            bookRepo = _bookRepo;
            categoryRepo = _categoryRepo;
            authorRepo = _authorRepo;
            signInManager = _signInManager;
        }
        public IActionResult Index()
        {
            List<Category> categories = categoryRepo.GetTop5();
            List<Author> authores = authorRepo.GetTop5();
            List<Book> books = bookRepo.GetTop5();
            ViewBag.Categories= categories;
            ViewBag.Authors = authores;
            return View(books);
        }

        #region All Books
        public IActionResult AllBooks()
        {
            List<Book> books = bookRepo.GetAll();

            return View(books);
        }
        #endregion

        #region AllCategory
        public IActionResult AllCategory()
        {
            List<Category> Categories = categoryRepo.GetAll();

            return View(Categories);
        }
        #endregion

        #region All Authors
        public IActionResult AllAuthors()
        {
            List<Author> authors = authorRepo.GetAll();

            return View(authors);
        }
        #endregion

        #region BookByCategory
        public IActionResult BooksByCategory(int categoryId) {
            List<Book> books= bookRepo.GetBooksByCategoryID(categoryId);
            return View("AllBooksWithOurFilter", books);
        }
        #endregion

        #region Search
        public IActionResult SearchByCategory(string searchValue)
        {
            List<Category> categories = categoryRepo.Search(searchValue);
            return PartialView("CategoryCard", categories);
        }
        public IActionResult SearchByAuthor(string searchValue)
        {
            List<Author> authors = authorRepo.SearchByAuthor(searchValue);
            return PartialView("AuthorCard", authors);
        }
        public IActionResult SearchByName(string searchValue)
        {
            List<Book> books = bookRepo.Search(searchValue);
            Console.WriteLine(books);
            return PartialView("PartailCard", books);
        }
        #endregion
    }
}
