
using Microsoft.AspNetCore.Mvc;
using Calculator14.Data;
using Calculator14.Services;
using Confluent.Kafka;
using System.Text.Json;
using System.Globalization;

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
        private readonly CalculatorContext _context;
        private readonly KafkaProducerService<Null, string> _producer;

        public CalculatorController(
            CalculatorContext context,
            KafkaProducerService<Null, string> producer)
        {
            _context = context;
            _producer = producer;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Calculate(
            double num1,
            double num2,
            Operation operation)
        {
            if (operation == Operation.Divide && num2 == 0)
            {
                ViewBag.Error = "Деление на ноль невозможно!";
                return View("Index");
            }

            var dataInputVariant = new DataInputVariant
            {
                Operand_1 = num1.ToString(CultureInfo.InvariantCulture),
                Operand_2 = num2.ToString(CultureInfo.InvariantCulture),
                Type_operation = operation.ToString()
            };

            var json = JsonSerializer.Serialize(dataInputVariant);

            await _producer.ProduceAsync(
                "papulov",
                new Message<Null, string>
                {
                    Value = json
                });

            ViewBag.Message = "Данные отправлены на обработку!";
            return View("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Callback(
            [FromBody] DataInputVariant inputData)
        {
            if (inputData == null)
                return BadRequest();

            _context.DataInputVariants.Add(inputData);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
