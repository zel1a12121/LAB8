using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using HRSystem;

namespace HRSystem.Tests
{
    [TestClass]
    public class PersonnelTests
    {
        [TestMethod]
        public void AddEmployee_WithValidData_AddsEmployeeToList()
        {
            var manager = new PersonnelManager();
            var employee = new Employee(1, "Іван Петренко", "Manager", 150m);

            manager.AddEmployee(employee);

            Assert.AreEqual(1, manager.Employees.Count);
            Assert.AreEqual("Іван Петренко", manager.Employees[0].FullName);
        }

        [TestMethod]
        public void AddEmployee_WithDuplicateId_ThrowsInvalidOperationException()
        {
            var manager = new PersonnelManager();
            manager.AddEmployee(new Employee(1, "Іван Петренко", "Manager", 150m));
            var duplicate = new Employee(1, "Олег Сидоренко", "Developer", 200m);

            Assert.ThrowsException<InvalidOperationException>(() => manager.AddEmployee(duplicate));
        }

        [TestMethod]
        public void RemoveEmployee_WithExistingId_RemovesEmployee()
        {
            var manager = new PersonnelManager();
            manager.AddEmployee(new Employee(1, "Іван Петренко", "Manager", 150m));

            bool result = manager.RemoveEmployee(1);

            Assert.IsTrue(result);
            Assert.AreEqual(0, manager.Employees.Count);
        }

        [TestMethod]
        public void CalculateSalary_WithValidData_ReturnsCorrectSalary()
        {
            var calculator = new PayrollCalculator();

            decimal result = calculator.CalculateSalary(150m, 160);

            Assert.AreEqual(24000m, result);
        }

        [TestMethod]
        public void CalculateSalary_WithNegativeHours_ThrowsArgumentOutOfRangeException()
        {
            var calculator = new PayrollCalculator();

            Assert.ThrowsException<ArgumentOutOfRangeException>(() => calculator.CalculateSalary(150m, -5));
        }
    }
}
