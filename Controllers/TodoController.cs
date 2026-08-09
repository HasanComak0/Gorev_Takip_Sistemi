using Gorev_Takip_Sistemi.Data;
using Gorev_Takip_Sistemi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Gorev_Takip_Sistemi.Controllers
{
    public class TodoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TodoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(bool? completed, string? search)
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

            #region ListKullanarakYapilmisLINQ

            //List<TodoItem> todoItems;

            //if (completed is true)
            //{
            //    todoItems = _context.TodoItems
            //        .Where(x => x.IsCompleted).ToList();
            //}
            //else if(completed is false)
            //{
            //    todoItems = _context.TodoItems
            //        .Where(x => !x.IsCompleted).ToList();
            //}
            //else
            //{
            //    todoItems = _context.TodoItems.ToList();
            //}
            #endregion


            IQueryable<TodoItem> query = _context.TodoItems;//bu aslında  IQueryable<TodoItem>
            //Bunu kullanmamızın sebebi her seferinde sqle gidip sorgu atıp sqli meşgul etmemek.
            //Burda IQueryable<TodoItem> demek oluyor ki "TodoItem'lar üzerinde henüz çalıştırılmamış bir sorgu." kod bloğunun devamında .Tolist() vb. parametreler kullanarak sorguyu tamamlicam ve çalışacak

            if (completed is true)
            {
                query = query.Where(x => x.IsCompleted);
            }
            else if (completed is false)
            {
                query = query.Where(x => !x.IsCompleted);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x => x.Title.Contains(search));
            }

            var todoItems = query.ToList();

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

            if (todo is null)
                return NotFound();

            _context.TodoItems.Remove(todo);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
