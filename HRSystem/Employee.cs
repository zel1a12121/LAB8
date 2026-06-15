using System;

namespace HRSystem
{
    public class Employee
    {
        public int Id { get; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public decimal HourlyRate { get; set; }

        public Employee(int id, string fullName, string position, decimal hourlyRate)
        {
            if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
            if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("Full name is required", nameof(fullName));
            if (hourlyRate < 0) throw new ArgumentOutOfRangeException(nameof(hourlyRate));

            Id = id;
            FullName = fullName;
            Position = position;
            HourlyRate = hourlyRate;
        }
    }
}
