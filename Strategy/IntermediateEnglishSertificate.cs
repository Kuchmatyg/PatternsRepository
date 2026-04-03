using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{
    internal class IntermediateEnglishSertificate : EmployeeDecorator
    {
        public IntermediateEnglishSertificate(Employee employee, int year) : base(employee.Name, employee.BankService, employee) 
        { 
            YearOfSertificate = year;
        }
        public string ExaminationTitle { get; set; } = "Экзамен по английскому";
        public int YearOfSertificate { get; set; }

        public override double CalculateSalary()
        {
            return Employee.CalculateSalary();
        }
        public override string GetInfo()
        {
            return Employee.GetInfo() +
                   "\n------------------------" +
                   $"\nЭкзамен: {ExaminationTitle}" +
                   $"\nГод получения сертификата: {YearOfSertificate} г.";
        }
        

        public override void SetBankService(IBankService bankService)
        {
            BankService = bankService;
            Employee.SetBankService(bankService);
        }
    }
}
