using Gorev_Takip_Sistemi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Gorev_Takip_Sistemi.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            //ViewBag.Name = "Hasan";//OLM VİEWBAG ASLINDA VERİ TİPİYMİŞ AMK ViewBag.Osuruk yazsam mesela osuruk adunda bi değişken oluşturuyo sonra o da Viewa paket olarak gidiyo paket açılıyo ve içindeki değer gözüküyo

            List<TodoItem> todoItems = new List<TodoItem>
            {
                new TodoItem
                {
                    Id = 1,
                    Title = "Asp.Net Öğren",
                    IsCompleted = false
                },

                new TodoItem
                {
                    Id = 2,
                    Title = "SQL Çalış",
                    IsCompleted = true
                },

                new TodoItem
                {
                    Id = 3,
                    Title = "Oyun Oyna",
                    IsCompleted = false
                }
            };
            return View(todoItems);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
