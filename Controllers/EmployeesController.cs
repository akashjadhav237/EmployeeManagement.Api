using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private static readonly List<Employee> Employees = new();
    private static int _nextId = 1;
    private static readonly List<Employee> _employees = new()
    {
        new Employee
        {
            Id = 1,
            Name = "Rahul Sharma",
            Email = "rahul@gmail.com",
            Age = 25
        },
        new Employee
        {
            Id = 2,
            Name = "Priya Patil",
            Email = "priya@gmail.com",
            Age = 28
        },
        new Employee
        {
            Id = 3,
            Name = "Amit Kulkarni",
            Email = "amit@gmail.com",
            Age = 30
        },
        new Employee
        {
            Id = 4,
            Name = "Sneha Joshi",
            Email = "sneha@gmail.com",
            Age = 26
        },
        new Employee
        {
            Id = 5,
            Name = "Vikram Deshmukh",
            Email = "vikram@gmail.com",
            Age = 32
        }
    };

    [HttpPost]
    public IActionResult CreateEmployee(Employee employee)
    {
        throw  new NotImplementedException();
    }

    [HttpGet("{id}")]
    public IActionResult GetEmployeeById(int id)
    {
        var employee = _employees.FirstOrDefault(x => x.Id == id);

        if (employee == null)
            return NotFound();

        return Ok(employee);
    }
    
    [HttpGet]
    public IActionResult GetEmployees()
    {
        return Ok(_employees);
    }
    
    [HttpPost("add")]
    public IActionResult AddEmployee(Employee employee)
    {
        if (employee == null)
        {
            return BadRequest("Invalid employee data");
        }
        
        employee.Id = _employees.Any()
            ? _employees.Max(e => e.Id) + 1
            : 1;

        _employees.Add(employee);

        return CreatedAtAction(
            nameof(GetEmployeeById),
            new { id = employee.Id },
            employee
        );
    }
    
    [HttpPut("update/{id}")]
    public IActionResult UpdateEmployee(int id, Employee employee)
    {
        var existingEmployee = _employees
            .FirstOrDefault(e => e.Id == id);

        if (existingEmployee == null)
            return NotFound("Employee not found");

        existingEmployee.Name = employee.Name;
        existingEmployee.Email = employee.Email;
        existingEmployee.Age = employee.Age;

        return Ok(existingEmployee);
    }
    
    [HttpDelete("delete/{id:int}")]
    public IActionResult DeleteEmployee(int id)
    {
        var employee = _employees.FirstOrDefault(e => e.Id == id);

        if (employee == null)
            return NotFound("Employee not found");

        _employees.Remove(employee);

        return Ok("Employee deleted successfully");
    }
}