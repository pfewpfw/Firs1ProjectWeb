using Microsoft.AspNetCore.Mvc;
using TransportRegistrator.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace TransportRegistrator.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationContext _context;

        public HomeController(ApplicationContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var username = HttpContext.Session.GetString("Username");
            var isAdmin = HttpContext.Session.GetString("IsAdmin") == "True";

            ViewBag.Username = username;
            ViewBag.IsAdmin = isAdmin;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            ViewBag.Error = null;
            ViewBag.Success = null;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string username, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    ViewBag.Error = "Имя пользователя и пароль обязательны для заполнения";
                    return View();
                }

                // Нормализуем строки для корректного сравнения
                var normalizedUsername = username.Trim().ToLowerInvariant();

                // Ищем пользователя в базе данных с нормализованным сравнением
                var user = _context.Users
                    .AsEnumerable() // Переключаемся на клиентскую обработку для корректного сравнения
                    .FirstOrDefault(u =>
                        u.Username.Trim().ToLowerInvariant() == normalizedUsername);

                if (user == null)
                {
                    ViewBag.Error = "Пользователь с таким именем не найден";
                    return View();
                }

                // Проверяем пароль
                if (user.Password != password)
                {
                    ViewBag.Error = "Неверный пароль";
                    return View();
                }

                // Устанавливаем сессию
                HttpContext.Session.SetString("Username", user.Username);
                HttpContext.Session.SetString("IsAdmin", user.IsAdmin.ToString());
                HttpContext.Session.SetInt32("UserId", user.Id);

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Произошла ошибка при входе. Попробуйте еще раз.";
                return View();
            }
        }

        [HttpGet]
        public IActionResult Register()
        {
            ViewBag.Error = null;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(string username, string password, string confirmPassword)
        {
            try
            {
                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
                {
                    ViewBag.Error = "Все поля обязательны для заполнения";
                    return View();
                }

                if (password != confirmPassword)
                {
                    ViewBag.Error = "Пароли не совпадают";
                    return View();
                }

                if (username.Length < 3)
                {
                    ViewBag.Error = "Имя пользователя должно содержать минимум 3 символа";
                    return View();
                }

                if (password.Length < 3)
                {
                    ViewBag.Error = "Пароль должен содержать минимум 3 символа";
                    return View();
                }

                // Нормализуем имя пользователя для проверки уникальности
                var normalizedUsername = username.Trim().ToLowerInvariant();

                // Проверяем уникальность имени пользователя с нормализованным сравнением
                var existingUser = _context.Users
                    .AsEnumerable()
                    .FirstOrDefault(u =>
                        u.Username.Trim().ToLowerInvariant() == normalizedUsername);

                if (existingUser != null)
                {
                    ViewBag.Error = "Пользователь с таким именем уже существует";
                    return View();
                }

                // Создаем нового пользователя
                var newUser = new User
                {
                    Username = username.Trim(),
                    Password = password,
                    IsAdmin = false
                };

                _context.Users.Add(newUser);
                _context.SaveChanges();

                TempData["Success"] = "Регистрация успешна. Теперь вы можете войти.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Произошла ошибка при регистрации. Попробуйте еще раз.";
                return View();
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var errorModel = new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier };
            return View(errorModel);
        }

        // Метод для отладки - просмотр всех пользователей
        public IActionResult DebugUsers()
        {
            var users = _context.Users.ToList();
            return Json(users.Select(u => new { u.Id, u.Username, u.Password, u.IsAdmin }));
        }
    }
}