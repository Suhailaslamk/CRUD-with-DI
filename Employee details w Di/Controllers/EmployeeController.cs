using Employee_details_w_Di.Models;
using Employee_details_w_Di.Service;
using Microsoft.AspNetCore.Mvc;

namespace Employee_details_w_Di.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeService _service;

        public EmployeesController(EmployeeService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpPost]
        public IActionResult Add(Employee emp)
        {
            _service.Add(emp);
            return Ok("Added");
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Employee emp)
        {
            var result = _service.Update(id, emp);
            if (!result) return NotFound("Employee not found");
            return Ok("Updated");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _service.Delete(id);
            if (!result) return NotFound("Employee not found");
            return Ok("Deleted");
        }
    }


}



