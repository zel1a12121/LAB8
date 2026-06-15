using System;

namespace HRSystem
{
    public class PayrollCalculator
    {
        public decimal CalculateSalary(decimal hourlyRate, int workedHours)
        {
            if (hourlyRate < 0) throw new ArgumentOutOfRangeException(nameof(hourlyRate));
            if (workedHours < 0) throw new ArgumentOutOfRangeException(nameof(workedHours));

            return hourlyRate * workedHours;
        }

        public decimal CalculateSalaryWithBonus(decimal salary, decimal bonus)
        {
            if (salary < 0) throw new ArgumentOutOfRangeException(nameof(salary));
            if (bonus < 0) throw new ArgumentOutOfRangeException(nameof(bonus));

            return salary + bonus;
        }
    }
}
