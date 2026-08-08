using Gorev_Takip_Sistemi.Data;
using Gorev_Takip_Sistemi.Models;
using Microsoft.AspNetCore.Mvc;

namespace Gorev_Takip_Sistemi.Controllers
{
    public class TodoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TodoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            #region RamdeYazanKayıtlar
            //List<TodoItem> todoItem = new List<TodoItem>
            //{
            //    new TodoItem
            //    {
            //        Id = 1,
            //        Title = "Asp.Net Öğren",
            //        IsCompleted = false
            //    },

            //    new TodoItem
            //    {
            //        Id = 2,
            //        Title = "SQL Çalış",
            //        IsCompleted = true
            //    },

            //    new TodoItem
            //    {
            //        Id = 3,
            //        Title = "Oyun Oyna",
            //        IsCompleted = false
            //    }
            //};
            #endregion  
            var todoItems = _context.TodoItems.ToList();
            return View(todoItems);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(TodoItem todo)
        {
            ////return Content(todo.Title);//bu dalga tarayıcıya sadece düz metin gönderiyomuş
            //return RedirectToAction(nameof(Index));//"Tarayıcıya git ve Index Action'ına yeniden istek at." Yani burda Index sayfasına dönüyo sadece


            //Eğer Formda hata varsa Veritabanına kaydetme Tekrar Create sayfasını aç kullanıcının yazdığı bilgiler silinmesin tekrar gelsin aynı sayfa
            if (!ModelState.IsValid)//"Eğer model geçerli değilse, bu sayfayı tekrar aç ve kullanıcının yazdığı verileri geri gönder."
            {
                return View(todo);
            }

            _context.TodoItems.Add(todo);

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var todo = _context.TodoItems.Find(id);

            if (todo is null)
            {
                return NotFound();//404
            }
            return View(todo);
        }

        [HttpPost]
        public IActionResult Edit(TodoItem todo)
        {
            if (!ModelState.IsValid)
            {
                return View(todo);
            }

            _context.TodoItems.Update(todo);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var todo = _context.TodoItems.Find(id);

            if (todo is null)
            {
                return NotFound(); 
            }
            return View(todo);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var todo = _context.TodoItems.Find(id);

            if(todo is null)
                return NotFound();

            _context.TodoItems.Remove(todo);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
