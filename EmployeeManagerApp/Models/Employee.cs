using System;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagerApp.Models;

public class Employee
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter the employee's full name.")]
    [Display(Name = "Full Name")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a department.")]
    [StringLength(80)]
    public string Department { get; set; } = string.Empty;

    [Range(1, 1000000, ErrorMessage = "Salary must be between 1 and 1,000,000.")]
    [DataType(DataType.Currency)]
    public decimal Salary { get; set; }

    // Activity 7: business logic for unit testing.
    public decimal CalculateAnnualBonus()
    {
        if (Salary < 0)
        {
            throw new ArgumentException("Salary cannot be negative.");
        }

        // Bonus is 10% of the salary.
        return Salary * 0.10m;
    }
}
