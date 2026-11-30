using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private static readonly List<Employee> employees=new ()
        {
            new Employee
            {
                Id=1,
                Name="Krish",
                Department="IT",
                Designation="Student",
                Salary=10000000
            },
             new Employee
            {
                Id=2,
                Name="Aman",
                Department="IT",
                Designation="Student",
                Salary=1000000
            },
             new Employee
            {
                Id=3,
                Name="Akriti",
                Department="IT",
                Designation="Student",
                Salary=10000005
            }

        };
        [HttpGet]
        public ActionResult<List<Employee>> GetEmployee()
        {
            return Ok(employees);
        }

         [HttpGet("id")]
        public ActionResult<List<Employee>> GetEmployeeById(int id)
        {
            var employee=employees.FirstOrDefault(t=>t.Id==id);
            if (employee == null)
            {
                return NotFound("EmployeeNotFound");
            }
            return Ok(employees);

        }
    }
}