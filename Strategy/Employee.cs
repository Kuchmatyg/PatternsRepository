using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{
    internal abstract class Employee
    {
        public Employee(string name, IBankService bankService, double baseSalary)
        {
            Name = name;
            BankService = bankService;
            BaseSalary = baseSalary;
        }
        public string Name { get; set; }
        public double BaseSalary { get; set; } 
        public IBankService BankService { get; set; }

        public abstract string GetInfo();

        public abstract double CalculateSalary();
        
        public abstract void SetBankService(IBankService bankService);
        
        
    }
}
