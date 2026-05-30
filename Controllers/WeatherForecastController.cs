using Microsoft.AspNetCore.Mvc;

using EmployeeAPI.Data;

using EmployeeAPI.Models;

namespace EmployeeAPI.Controllers
{
    [Route("api/[controller]")]

    [ApiController]

    public class EmployeeController
    : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeeController(
        AppDbContext context)
        {
            _context = context;
        }

        // GET ALL

        [HttpGet]

        public IActionResult GetEmployees()
        {
            var employees =
            _context.Employees.ToList();

            return Ok(employees);
        }

        // GET BY ID

        [HttpGet("{id}")]

        public IActionResult GetEmployeeById(
        int id)
        {
            var employee =
            _context.Employees.Find(id);

            if (employee == null)
            {
                return NotFound();
            }

            return Ok(employee);
        }

        // INSERT

        [HttpPost]

        public IActionResult AddEmployee(
        Employee employee)
        {
            _context.Employees.Add(employee);

            _context.SaveChanges();

            return Ok(employee);
        }

        // UPDATE

        [HttpPut("{id}")]

        public IActionResult UpdateEmployee(
        int id,
        Employee employee)
        {
            var emp =
            _context.Employees.Find(id);

            if (emp == null)
            {
                return NotFound();
            }

            emp.Name = employee.Name;
            emp.Email = employee.Email;
            emp.Mobile = employee.Mobile;
            emp.Department = employee.Department;
            emp.Designation = employee.Designation;
            emp.Address = employee.Address;
            emp.Password = employee.Password;

            _context.SaveChanges();

            return Ok(emp);
        }

        // DELETE

        [HttpDelete("{id}")]

        public IActionResult DeleteEmployee(
        int id)
        {
            var emp =
            _context.Employees.Find(id);

            if (emp == null)
            {
                return NotFound();
            }

            _context.Employees.Remove(emp);

            _context.SaveChanges();

            return Ok();
        }
    }
}