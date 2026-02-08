using System;

namespace Assignment6
{
    public class PayrollEmployee : Employee
    {
        public DateTime JoiningDate { get; set; }
        public int Experience { get; set; }
        public decimal BasicSalary { get; set; }

        public decimal DA { get; set; }
        public decimal HRA { get; set; }
        public decimal PF { get; set; }
        public decimal NetSalary { get; set; }

        public PayrollEmployee()
        {
            EmpType = "Payroll";
        }

        public override void CalculateSalary()
        {
            if (Experience > 10)
            {
                DA = BasicSalary * 0.10m;
                HRA = BasicSalary * 0.085m;
                PF = 6200;
            }
            else if (Experience > 7 && Experience < 10)
            {
                DA = BasicSalary * 0.07m;
                HRA = BasicSalary * 0.065m;
                PF = 4100;
            }
            else if (Experience > 5 && Experience < 7)
            {
                DA = BasicSalary * 0.041m;
                HRA = BasicSalary * 0.038m;
                PF = 1800;
            }
            else
            {
                DA = BasicSalary * 0.019m;
                HRA = BasicSalary * 0.020m;
                PF = 1200;
            }

            NetSalary = BasicSalary + DA + HRA - PF;
        }

        public override void Display()
        {
            Console.WriteLine("\n------ Payroll Employee ------");
            Console.WriteLine($"EmpId   : {EmpId}");
            Console.WriteLine($"Name    : {EmpName}");
            Console.WriteLine($"Manager : {ReportingManager}");
            Console.WriteLine($"Type    : {EmpType}");
            Console.WriteLine($"J.Date  : {JoiningDate:yyyy-MM-dd}");
            Console.WriteLine($"Exp     : {Experience} years");
            Console.WriteLine($"Basic   : {BasicSalary}");
            Console.WriteLine($"DA      : {DA}");
            Console.WriteLine($"HRA     : {HRA}");
            Console.WriteLine($"PF      : {PF}");
            Console.WriteLine($"NetPay  : {NetSalary}");
            Console.WriteLine("----------------------------");
        }
    }
}
