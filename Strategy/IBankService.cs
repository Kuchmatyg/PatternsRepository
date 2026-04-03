namespace Strategy
{
    public interface IBankService
    {
        string Name { get; }
        double CommissionPercentage { get; }
        double CalculateSalary(double baseSalary);
    }
}