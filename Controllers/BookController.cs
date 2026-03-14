using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibraryManagement.Controllers
{
    public class BookController : Controller
    {
        private static List<Book> _books = new List<Book>
        {
            new Book { Id = 1, Title = "Clean Code", Author = "Ahmed", ISBN = "978-0132350884", Category = "Programming", Year = 2008, DateAdded = new DateTime(2025, 1, 10) },
            new Book { Id = 2, Title = "Design Patterns", Author = "Galal", ISBN = "978-0201633610", Category = "Programming", Year = 1994, DateAdded = new DateTime(2025, 2, 14) },
            new Book { Id = 3, Title = "Meditations", Author = "Mohamed", ISBN = "978-0140449334", Category = "Philosophy", Year = 180, DateAdded = new DateTime(2025, 3, 1) },
            new Book { Id = 4, Title = "The Pragmatic Programmer", Author = "Ali", ISBN = "978-0135957059", Category = "Programming", Year = 2019, DateAdded = new DateTime(2025, 3, 10) },
            new Book { Id = 5, Title = "The Republic", Author = "Kareem", ISBN = "978-0140449143", Category = "Philosophy", Year = 380, DateAdded = new DateTime(2025, 3, 15) },
            new Book { Id = 6, Title = "Code Complete", Author = "Emad", ISBN = "978-0735619678", Category = "Programming", Year = 2004, DateAdded = new DateTime(2025, 3, 20) }
        };

        private static readonly List<string> _categories = new List<string> { "Programming", "Philosophy", "Science", "History", "Biography" };

        public IActionResult Index(string searchString, string category)
        {
            TempData["SelectedDate"] = "Saturday, March 14, 2026";

            ViewBag.Categories = _categories;

            var books = _books.AsEnumerable();

            if (!string.IsNullOrEmpty(searchString))
            {
                books = books.Where(s => s.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase) 
                                     || s.Author.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(category))
            {
                books = books.Where(x => x.Category == category);
            }
            
            return View(books.ToList());
        }

        public IActionResult Details(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();

            ViewBag.Date = TempData.Peek("SelectedDate") ?? DateTime.Now.ToString("D");
            return View(book);
        }

       
      
    
       
    }
}
