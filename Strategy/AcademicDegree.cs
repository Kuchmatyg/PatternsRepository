using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{
    internal class AcademicDegree : EmployeeDecorator
    {
        /// <summary>
        /// Чтобы поменять банк.
        /// </summary>
        /// <param name="employee"></param>
        /// <param name="bankService"></param>
        public AcademicDegree(Employee employee, IBankService bankService)
            : base(employee.Name, bankService, employee)
        { }

        /// <summary>
        /// Чтобы добавить дополнительную информацию о дисертации.
        /// </summary>
        /// <param name="employee"></param>
        /// <param name="dissertationTitle"></param>
        /// <param name="year"></param>
        /// <param name="scienceArea"></param>
        public AcademicDegree(Employee employee, string dissertationTitle, int year, string scienceArea)
            : base(employee.Name, employee.BankService, employee)
        {
            DissertationTitle = dissertationTitle;
            Year = year;
            ScienceArea = scienceArea;
        }
        public string DissertationTitle { get; }
        public int Year { get; }
        public string ScienceArea { get; }
        public override double CalculateSalary()
        {
            return Employee.CalculateSalary();
        }

        public override string GetInfo()
        {
            return Employee.GetInfo() +
                   "\n------------------------" +
                   $"\nТема дисертации: {DissertationTitle}" +
                   $"\nГод защиты: {Year} г." +
                   $"\nОбласть: {ScienceArea}";
        }

        public override void SetBankService(IBankService bankService)
        {
            BankService = bankService;
            Employee.SetBankService(bankService);
        }
    }
}
