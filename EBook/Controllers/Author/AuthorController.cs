using EBook.Models;
using EBook.Reposatory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;

namespace EBook.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AuthorController : Controller
    {
        IAuthorRepo AuthorRepo;
        IWebHostEnvironment webHostEnvironment;
        public AuthorController(IAuthorRepo _authRepo, IWebHostEnvironment _webHostEnvironment)
        {
            AuthorRepo = _authRepo;
            webHostEnvironment = _webHostEnvironment;
        }
        public IActionResult Index()
        {
            List<Author> Author = AuthorRepo.GetAll();
            
            return View("index", Author);
        }
        [HttpGet]
        public IActionResult Add() {
            return View();    
        }

        [HttpPost]
        public async Task<IActionResult> Add(Author _author, IFormFile? imageFile)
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
                        return View("Add", _author);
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

                    _author.ImageURL = uniqueFileName;
                }

                AuthorRepo.Insert(_author);
                AuthorRepo.Save();

                return RedirectToAction("Index");
            }
            else
            {
                return View("Add");
            }
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            AuthorRepo.Delete(id);
            return RedirectToAction("index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Author author = AuthorRepo.GetById(id);
            return View(author);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Author _author,IFormFile? imageFile)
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
                        return View("Add", _author);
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

                    _author.ImageURL = uniqueFileName;
                }
                Author author = AuthorRepo.GetById(_author.Id);
                author.Name = _author.Name;
                author.ImageURL = _author.ImageURL;
                AuthorRepo.Save();

                return RedirectToAction("Index");
            }
            else
            {
                return View("Add");
            }
        }
    }
}
