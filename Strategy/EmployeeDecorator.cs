using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{
    internal abstract class EmployeeDecorator : Employee
    {
        public Employee Employee;
        public EmployeeDecorator(string name, IBankService bankService, Employee employee) : base(name, bankService, employee.BaseSalary)
        {
            Employee = employee;
        }
    }
}
