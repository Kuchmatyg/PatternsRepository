using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{
    internal class Engineer : Employee
    {
        public Engineer(string name, IBankService bankService/*, double baseSalary*/) : base(name, bankService, 80000)
        {
            // BaseSalary = baseSalary;
            //BaseSalary = 80000;
        }
        public override string GetInfo()
        {
            return "ФИО: " + Name + 
                   "\nДолжность --- Инженер" +
                   "\nИспользуемый банк - " + BankService.Name +
                   "\nБазовая зарплата - " + BaseSalary +
                   "\nЗарплата после комиссии: " + CalculateSalary();
        }

        public override double CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }

        public override void SetBankService(IBankService bankService)
        {
            BankService = bankService;
        }
    }
}
