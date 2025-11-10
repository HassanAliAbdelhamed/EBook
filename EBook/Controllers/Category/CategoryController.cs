using EBook.Models;
using Microsoft.AspNetCore.Mvc;

namespace EBook.Controllers
{
    public class CategoryController : Controller
    {
        BookContext context ;
        public CategoryController(BookContext _bookContext) {
            context = _bookContext;
        }
        public IActionResult Index()
        {
            List<Category> Categories = context.Categories.ToList();
            return View("index", Categories);
        }
    }
}
