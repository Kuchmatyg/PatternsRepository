using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{
    internal class Sberbank : IBankService
    {
        public string Name { get; } = "Сбербанк";
        public double CommissionPercentage { get; } = 0.01;

        public double CalculateSalary(double baseSalary)
        {
            return baseSalary * (1 - CommissionPercentage);
        }
    }
}
