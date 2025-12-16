using Microsoft.AspNetCore.Mvc;
using TransportRegistrator.Models;
using Microsoft.EntityFrameworkCore;

namespace TransportRegistrator.Controllers
{
    public class LaneController : Controller
    {
        private readonly ApplicationContext _context;

        public LaneController(ApplicationContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var lanes = _context.Lanes.ToList();
            var transports = _context.Transports.ToList();
            ViewBag.Transports = transports;
            return View(lanes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("IsAdmin") != "True")
                return RedirectToAction("Login", "Home");

            return View();
        }

        [HttpPost]
        public IActionResult Create(Lane lane)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "True")
                return RedirectToAction("Login", "Home");

            _context.Lanes.Add(lane);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // Добавляем метод удаления полосы
        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "True")
                return RedirectToAction("Login", "Home");

            var lane = _context.Lanes.FirstOrDefault(l => l.Id == id);
            if (lane == null)
            {
                return NotFound();
            }

            _context.Lanes.Remove(lane);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult CheckAccess(int transportId, int laneId)
        {
            var transport = _context.Transports.FirstOrDefault(t => t.Id == transportId);
            var lane = _context.Lanes.FirstOrDefault(l => l.Id == laneId);

            if (transport == null || lane == null)
                return Json(new { success = false, message = "Объект не найден" });

            // Проверка веса
            if (transport.Weight > lane.MaxWeight)
                return Json(new { success = false, message = "Превышен максимальный вес" });

            // Проверка топлива
            var requiredFuel = (lane.Length / 100) * transport.FuelConsumption;
            var availableFuel = transport.FuelTankCapacity;

            if (requiredFuel > availableFuel)
                return Json(new { success = false, message = "Недостаточно топлива" });

            return Json(new { success = true, message = "Доступ разрешен" });
        }
    }
}