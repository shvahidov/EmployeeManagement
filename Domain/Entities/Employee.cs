using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Employee
    {
        public Guid Id { get; set; }

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string? MiddleName { get; set; }

        public string Email { get; set; } = null!;

        public string? Phone { get; set; }

        public DateOnly BirthDate { get; set; }

        public DateOnly HireDate { get; set; }

        public decimal Salary { get; set; }

        public EmployeeStatus Status { get; set; }

        public Guid DepartmentId { get; set; }

        public Guid PositionId { get; set; }

        public Department? Department { get; set; } = null!;

        public Position? Position { get; set; } = null!;
    }
}
