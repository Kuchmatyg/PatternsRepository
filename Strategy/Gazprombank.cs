using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{
    internal class Gazprombank : IBankService
    {
        public string Name { get => "Газпромбанк"; }
        public double CommissionPercentage { get; } = 0.015;

        public double CalculateSalary(double baseSalary)
        {
            return baseSalary * (1 - CommissionPercentage);
        }
    }
}
