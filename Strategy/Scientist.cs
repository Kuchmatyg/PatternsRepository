using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{
    internal class Scientist : Employee
    {
        public Scientist(string name, IBankService bankService) : base(name, bankService, 65000)
        {
            //BaseSalary = 65000;
        }

        public override string GetInfo()
        {
            return "ФИО: " + Name +
                    "\nДолжность --- Научный сотрудник" +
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
