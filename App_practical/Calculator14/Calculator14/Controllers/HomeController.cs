
using Microsoft.AspNetCore.Mvc;

namespace Calculator14.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Calculate(double number1, double number2, string operation)
        {
            double result;

            switch (operation)
            {
                case "Add":
                    result = number1 + number2;
                    break;

                case "Subtract":
                    result = number1 - number2;
                    break;

                case "Multiply":
                    result = number1 * number2;
                    break;

                case "Divide":
                    if (number2 == 0)
                    {
                        ViewBag.Error = "На ноль делить нельзя!";
                        return View("Index");
                    }
                    result = number1 / number2;
                    break;

                default:
                    ViewBag.Error = "Неизвестная операция";
                    return View("Index");
            }

            ViewBag.Result = result;
            return View("Index");
        }
    }
}
