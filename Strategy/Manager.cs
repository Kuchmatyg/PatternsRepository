using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{
    internal class Manager : Employee
    {
        public Manager(string name, IBankService bankService /*, double baseSalary*/) : base(name, bankService, 70000) 
        {
            // BaseSalary = baseSalary;
            //BaseSalary = 70000;
        }
        public override string GetInfo()
        {
            return "ФИО: " + Name +
                  "\nДолжность --- Менеджер" +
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
