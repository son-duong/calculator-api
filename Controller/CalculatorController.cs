
using Microsoft.AspNetCore.Mvc;
using Calulator.Services;
using System;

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

        private IActionResult Execute(double a, double b, Func<double, double, double> op)
        {
            try
            {
                return Ok(_service.ProcessCalculator(a, b, op));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ✅ ADD
        [HttpGet("add")]
        public IActionResult Add(double a, double b)
        {
            return Execute(a, b, _service.Add);
        }

        // ✅ SUBTRACT (-)
        [HttpGet("subtract")]
        public IActionResult Subtract(double a, double b)
        {
            return Execute(a, b, _service.Subtract);
        }

        // ✅ MULTIPLY (*)
        [HttpGet("multiply")]
        public IActionResult Multiply(double a, double b)
        {
            return Execute(a, b, _service.Multiply);
        }

        // ✅ DIVIDE (/)
        [HttpGet("divide")]
        public IActionResult Divide(double a, double b)
        {
            return Execute(a, b, _service.Divide);
        }
    }
}
