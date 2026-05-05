using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class VegetablesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public ActionResult FirstViewMethod()
        {
            List<Vegetable> veggies = new List<Vegetable>
            {
                new Vegetable { Id = 1, Name = "Картофель" },
                new Vegetable { Id = 2, Name = "Морковь" },
                new Vegetable { Id = 3, Name = "Лук" },
                new Vegetable { Id = 4, Name = "Капуста" },
                new Vegetable { Id = 5, Name = "Свекла" }
            };

            return View(veggies);
        }

        public ActionResult SecondViewMethod()
        {
            List<Vegetable> veggies = new List<Vegetable>
            {
                new Vegetable { Id = 1, Name = "Картофель" },
                new Vegetable { Id = 2, Name = "Морковь" },
                new Vegetable { Id = 3, Name = "Лук" },
                new Vegetable { Id = 4, Name = "Капуста" },
                new Vegetable { Id = 5, Name = "Свекла" }
            };

            var sortedVeggies = veggies.OrderBy(v => v.Name).ToList();

            return View(sortedVeggies);
        }

        public ActionResult ThirdViewMethod()
        {
            List<Vegetable> veggies = new List<Vegetable>
            {
                new Vegetable { Id = 1, Name = "Картофель" },
                new Vegetable { Id = 2, Name = "Морковь" },
                new Vegetable { Id = 3, Name = "Лук" },
                new Vegetable { Id = 4, Name = "Капуста" },
                new Vegetable { Id = 5, Name = "Свекла" },
                new Vegetable { Id = 6, Name = "Помидор" },
                new Vegetable { Id = 7, Name = "Огурец" },
                new Vegetable { Id = 8, Name = "Редис" }
            };

            var groupedVeggies = veggies.GroupBy(v => v.Name[0].ToString())
                                        .OrderBy(g => g.Key)
                                        .ToList();

            return View(groupedVeggies);
        }

    }
}
