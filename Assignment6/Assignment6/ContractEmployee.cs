using System;

namespace Assignment6
{
    public class ContractEmployee : Employee
    {
        public DateTime ContractDate { get; set; }
        public int Duration { get; set; }
        public decimal Charges { get; set; }

        public ContractEmployee()
        {
            EmpType = "Contract";
        }

        public override void CalculateSalary()
        {
            // Not required as per problem statement
        }

        public override void Display()
        {
            Console.WriteLine("\n------ Contract Employee ------");
            Console.WriteLine($"EmpId   : {EmpId}");
            Console.WriteLine($"Name    : {EmpName}");
            Console.WriteLine($"Manager : {ReportingManager}");
            Console.WriteLine($"Type    : {EmpType}");
            Console.WriteLine($"C.Date  : {ContractDate:yyyy-MM-dd}");
            Console.WriteLine($"Duration: {Duration}");
            Console.WriteLine($"Charges : {Charges}");
            Console.WriteLine("------------------------------");
        }
    }
}
