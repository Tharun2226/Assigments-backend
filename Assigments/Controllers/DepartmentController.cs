using Assigments.Models;
using Assigments.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Assigments.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiExplorerSettings(GroupName = "v1")] // ✅ Added for Swagger grouping
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentController(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        // GET: api/department
        [HttpGet]
        public ActionResult<IEnumerable<Department>> GetDepartments()
        {
            var departments = _departmentRepository.GetAllDepartments();
            return Ok(departments);
        }

        // GET: api/department/{id}
        [HttpGet("{id}")]
        public ActionResult<Department> GetDepartmentById(int id)
        {
            var department = _departmentRepository.GetDepartmentById(id);
            if (department == null)
                return NotFound();
            return Ok(department);
        }

        // POST: api/department
        [HttpPost]
        public ActionResult AddDepartment([FromBody] Department department)
        {
            if (department == null)
                return BadRequest();

            _departmentRepository.AddDepartment(department);
            return Ok(new { message = "Department added successfully" });
        }

        // PUT: api/department/{id}
        [HttpPut("{id}")]
        public ActionResult UpdateDepartment(int id, [FromBody] Department department)
        {
            if (department == null || id != department.DepartmentId)
                return BadRequest();

            var existingDepartment = _departmentRepository.GetDepartmentById(id);
            if (existingDepartment == null)
                return NotFound();

            _departmentRepository.UpdateDepartment(department);
            return Ok(new { message = "Department updated successfully" });
        }

        // DELETE: api/department/{id}
        [HttpDelete("{id}")]
        public ActionResult DeleteDepartment(int id)
        {
            var existingDepartment = _departmentRepository.GetDepartmentById(id);
            if (existingDepartment == null)
                return NotFound();

            _departmentRepository.DeleteDepartment(id);
            return Ok(new { message = "Department deleted successfully" });
        }
    }
}
