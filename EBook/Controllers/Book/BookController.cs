using EBook.DTO;
using EBook.Models;
using EBook.Reposatory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace EBook.Controllers
{
    [Authorize(Roles ="Admin")]
    public class BookController : Controller
    {
        private readonly IWebHostEnvironment webHostEnvironment;
        private readonly long _fileSizeLimit = 5 * 1024 * 1024; 


        BookContext context;
        IBookRepo bookRepo;
        IAuthorRepo authorRepo;
        ICategoryRepo categoryRepo;
        public BookController(BookContext _bookContext,IBookRepo  _bookRepo, IAuthorRepo _authorRepo ,ICategoryRepo _categoryRepo , IWebHostEnvironment _webHostEnvironment)
        {
            bookRepo = _bookRepo;
            authorRepo = _authorRepo;
            categoryRepo = _categoryRepo;
            context = _bookContext;
            webHostEnvironment = _webHostEnvironment;
        }

        public IActionResult Index()
        {
            List<Book> Books =bookRepo.GetAll();
            return View("index",Books);
        }

        #region Update Operations 
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Book book = bookRepo.Update(id);
            BookDTO bookDTO = new BookDTO();
            bookDTO.Id = book.Id;
            bookDTO.Title = book.Title;
            bookDTO.ISBN = book.ISBN;
            bookDTO.PublishYear = book.PublishYear;
            bookDTO.CategoryID = book.CategoryID;
            bookDTO.AuthorID = book.AuthorID;
            bookDTO.ImageURL = book.ImageURL;
            bookDTO.Authors = authorRepo.GetAll();
            bookDTO.Categories = categoryRepo.GetAll();
            return View(bookDTO);
        }
        [HttpPost]
        public async Task<IActionResult> SaveEdit(BookDTO _bookDto ,IFormFile? imageFile)
        {
            Book book = bookRepo.GetById(_bookDto.Id);
            book.ISBN = _bookDto.ISBN;
            book.Title = _bookDto.Title;
            book.AuthorID = _bookDto.AuthorID;
            book.CategoryID = _bookDto.CategoryID;
            book.PublishYear = book.PublishYear;
            string? uniqueFileName = null;
            if (imageFile != null && imageFile.Length > 0)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var ext = Path.GetExtension(imageFile.FileName).ToLower();
                    var allowedExt = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    if (!allowedExt.Contains(ext))
                    {
                        ModelState.AddModelError("imageFile", "صيغة الصورة غير مدعومة.");
                        ViewBag.Categories = categoryRepo.GetAll();
                        ViewBag.Authors = authorRepo.GetAll();
                        return View("Edit", _bookDto);
                    }

                    uniqueFileName = Guid.NewGuid().ToString() + ext;

                    var imagesFolder = Path.Combine(webHostEnvironment.WebRootPath, "images");

                    if (!Directory.Exists(imagesFolder))
                        Directory.CreateDirectory(imagesFolder);

                    var filePath = Path.Combine(imagesFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    book.ImageURL = uniqueFileName;
                }
            }

                bookRepo.Save();
            return RedirectToAction("Index");
        }

        #endregion 

        #region Add Operations
        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Categories = categoryRepo.GetAll();
            ViewBag.Authors = authorRepo.GetAll() ;

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SaveAdd(Book _book, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                string? uniqueFileName = null;
                if (imageFile != null && imageFile.Length > 0)
                {
                    var ext = Path.GetExtension(imageFile.FileName).ToLower();
                    var allowedExt = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    if (!allowedExt.Contains(ext))
                    {
                        ModelState.AddModelError("imageFile", "صيغة الصورة غير مدعومة.");
                        ViewBag.Categories = categoryRepo.GetAll();
                        ViewBag.Authors = authorRepo.GetAll();
                        return View("Add", _book);
                    }

                    uniqueFileName = Guid.NewGuid().ToString() + ext;

                    var imagesFolder = Path.Combine(webHostEnvironment.WebRootPath, "images");

                    if (!Directory.Exists(imagesFolder))
                        Directory.CreateDirectory(imagesFolder);

                    var filePath = Path.Combine(imagesFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    _book.ImageURL = uniqueFileName; 
                }

                bookRepo.Insert(_book);
                bookRepo.Save();

                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Categories = categoryRepo.GetAll();
                ViewBag.Authors = authorRepo.GetAll();
                return View("Add", _book);
            }
        }
        #endregion

        #region Delete Operation 
        public IActionResult Delete(int id)
        {
            bookRepo.Delete(id);
            bookRepo.Save();
            return RedirectToAction("Index");
        }
        #endregion

        //Search Operations
        [HttpGet]
        public IActionResult Search(string searchValue)
        {
            List<Book> books = bookRepo.Search(searchValue);
            Console.WriteLine(books);
            return PartialView("tableData",books);
        }
    }
}
