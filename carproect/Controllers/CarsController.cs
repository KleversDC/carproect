using DataAccess;
using DataAccess.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication3.Controllers
{
    public class CarsController : Controller
    {
        private readonly CarShopDb context;

        public CarsController(CarShopDb context)
        {
            this.context = context;
        }

        public IActionResult Index()
        {
            return View(context.Cars.ToList());
        }

        public IActionResult Details(int id)
        {
            if (id < 0) return BadRequest(); // 400

            var car = context.Cars.Find(id);

            if (car == null) return NotFound(); // 404

            return View(car);
        }

        public IActionResult Edit(int id)
        {
            var car = context.Cars.Find(id);

            if (car == null) return NotFound(); // 404

            LoadCategories();
            return View(car);
        }

        [HttpPost]
        public IActionResult Edit(Car car)
        {
            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(car);
            }

            context.Cars.Update(car);
            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var item = context.Cars.Find(id);
            if (item == null) return NotFound();

            context.Cars.Remove(item);
            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Create()
        {
            LoadCategories();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Car car)
        {
            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(car);
            }

            context.Cars.Add(car);
            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        private void LoadCategories()
        {
            ViewBag.CategoryList = new SelectList(
                context.CarCategories.ToList(),
                nameof(CarCategory.Id),
                nameof(CarCategory.Name)
            );
        }
    }
}
