
using Microsoft.AspNetCore.Mvc;

namespace Calculator14.Controllers
{
    public enum Operation
    {
        Add,
        Subtract,
        Multiply,
        Divide
    }

    public class CalculatorController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Calculate(
            double num1,
            double num2,
            Operation operation)
        {
            if (operation == Operation.Divide && num2 == 0)
            {
                ViewBag.Error = "Деление на ноль невозможно!";
                return View("Index");
            }

            double result = operation switch
            {
                Operation.Add => num1 + num2,
                Operation.Subtract => num1 - num2,
                Operation.Multiply => num1 * num2,
                Operation.Divide => num1 / num2,
                _ => 0
            };

            ViewBag.Result = result;
            ViewBag.Num1 = num1;
            ViewBag.Num2 = num2;

            return View("Index");
        }
    }
}
