
using Microsoft.AspNetCore.Mvc;
using Calulator.Services;

namespace Calulator.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalculatorController : ControllerBase
    {
        private readonly ICalculatorService _service;

        public CalculatorController(ICalculatorService service)
        {
            _service = service;
        }

        // ✅ ADD
        [HttpGet("add")]
        public IActionResult Add(double a, double b)
        {
            return Ok(_service.Add(a, b));
        }

        // ✅ SUBTRACT (-)
        [HttpGet("subtract")]
        public IActionResult Subtract(double a, double b)
        {
            return Ok(_service.Subtract(a, b));
        }

        // ✅ MULTIPLY (*)
        [HttpGet("multiply")]
        public IActionResult Multiply(double a, double b)
        {
            return Ok(_service.Multiply(a, b));
        }

        // ✅ DIVIDE (/)
        [HttpGet("divide")]
        public IActionResult Divide(double a, double b)
        {
            return Ok(_service.Divide(a, b));
        }
    }
}
