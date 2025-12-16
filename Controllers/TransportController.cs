using Microsoft.AspNetCore.Mvc;
using TransportRegistrator.Models;
using Microsoft.EntityFrameworkCore;

namespace TransportRegistrator.Controllers
{
    public class TransportController : Controller
    {
        private readonly ApplicationContext _context;

        public TransportController(ApplicationContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Home");

            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            if (user == null)
                return RedirectToAction("Login", "Home");

            List<Transport> transports;
            bool isAdmin = HttpContext.Session.GetString("IsAdmin") == "True";

            if (isAdmin)
            {
                // Админ видит весь транспорт с именами пользователей
                transports = _context.Transports.Include(t => t.User).ToList();
            }
            else
            {
                // Обычный пользователь видит только свой транспорт
                transports = _context.Transports
                    .Where(t => t.UserId == user.Id)
                    .ToList();
            }

            ViewBag.IsAdmin = isAdmin;
            ViewBag.CurrentUserId = user.Id;
            return View(transports);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Transport transport)
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Home");

            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            if (user == null)
                return RedirectToAction("Login", "Home");

            transport.UserId = user.Id;

            _context.Transports.Add(transport);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Home");

            var transport = _context.Transports.FirstOrDefault(t => t.Id == id);
            if (transport == null)
            {
                return NotFound();
            }

            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            var isAdmin = HttpContext.Session.GetString("IsAdmin") == "True";

            // Проверяем, что пользователь удаляет свой транспорт или является администратором
            if (transport.UserId == user.Id || isAdmin)
            {
                _context.Transports.Remove(transport);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["Error"] = "Вы можете удалять только свой транспорт";
                return RedirectToAction("Index");
            }
        }
    }
}