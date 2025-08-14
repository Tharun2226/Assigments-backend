using Assigments.Models;
using Assigments.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Assigments.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiExplorerSettings(GroupName = "v1")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        // GET: api/employee
        [HttpGet]
        public ActionResult<IEnumerable<Employee>> GetEmployees()
        {
            var employees = _employeeRepository.GetAll();
            return Ok(employees);
        }

        // GET: api/employee/{id}
        [HttpGet("{id}")]
        public ActionResult<Employee> GetEmployeeById(int id)
        {
            var employee = _employeeRepository.GetById(id);
            if (employee == null)
                return NotFound();

            return Ok(employee);
        }

        // POST: api/employee
        [HttpPost]
        public ActionResult AddEmployee([FromBody] Employee employee)
        {
            if (employee == null)
                return BadRequest();

            _employeeRepository.Add(employee);
            return Ok(new { message = "Employee added successfully" });
        }

        // PUT: api/employee/{id}
        [HttpPut("{id}")]
        public ActionResult UpdateEmployee(int id, [FromBody] Employee employee)
        {
            if (employee == null || id != employee.EmployeeId)
                return BadRequest();

            var existingEmployee = _employeeRepository.GetById(id);
            if (existingEmployee == null)
                return NotFound();

            _employeeRepository.Update(employee);
            return Ok(new { message = "Employee updated successfully" });
        }

        // DELETE: api/employee/{id}
        [HttpDelete("{id}")]
        public ActionResult DeleteEmployee(int id)
        {
            var existingEmployee = _employeeRepository.GetById(id);
            if (existingEmployee == null)
                return NotFound();

            _employeeRepository.Delete(id);
            return Ok(new { message = "Employee deleted successfully" });
        }
    }
}
