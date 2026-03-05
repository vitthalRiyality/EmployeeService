using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeService.Application.DTOs;
using EmployeeService.Application.Interfaces;

namespace EmployeeService.Infrastructure.Services
{
    public class EmployeeServiceImpl : IEmployeeService
    {

        private static List<EmployeeDto> employees = new();

        public IEnumerable<EmployeeDto> GetEmployees()
        {
            return employees;
        }

        public EmployeeDto AddEmployee(EmployeeDto employee)
        {
            employees.Add(employee);
            return employee;
        }

    }
}
