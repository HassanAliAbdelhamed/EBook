using EBook.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EBook.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LoanController : Controller
    {
        BookContext context ;
        public LoanController(BookContext _bookContext) {
            context = _bookContext;
        }
        public IActionResult Index()
        {
            List<Loan> Loans = context.Loans.Include(e=>e.Book).ToList();
            return View("index", Loans);
        }
    }
}
