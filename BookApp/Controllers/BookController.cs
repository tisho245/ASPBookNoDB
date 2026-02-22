using BookApp.Models;
using BookApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookApp.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        public IActionResult Index()
        {
            var books = _bookService.GetAll();
            return View(books);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View(new Book());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrWhiteSpace(book.Author))
            {
                ModelState.AddModelError("", "Заглавие и автор са задължителни.");
                return View(book);
            }
            _bookService.Add(book);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var book = _bookService.GetById(id);
            if (book == null)
                return NotFound();
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Book book)
        {
            if (id != book.Id)
                return BadRequest();
            var existing = _bookService.GetById(id);
            if (existing == null)
                return NotFound();
            if (string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrWhiteSpace(book.Author))
            {
                ModelState.AddModelError("", "Заглавие и автор са задължителни.");
                return View(book);
            }
            _bookService.Update(book);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Remove(string? name)
        {
            var book = new Book { Title = name ?? "" };
            if (!string.IsNullOrWhiteSpace(name))
                ViewData["NotFound"] = _bookService.GetByTitle(name) == null;
            return View("RemoveByName", book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return RedirectToAction(nameof(Index));
            }
            var removed = _bookService.RemoveByName(name);
            TempData["RemoveMessage"] = removed
                ? $"Книгата {name} е изтрита."
                : $"Книга с заглавие {name} не е намерена.";
            return RedirectToAction(nameof(Index));
        }

      
    }
}
