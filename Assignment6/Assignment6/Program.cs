using System;

namespace Assignment6
{
    class Program
    {
        static void Main(string[] args)
        {
            EmployeeRepository repo = new EmployeeRepository();

            string choice = "y"; // Count not known -> while loop

            while (choice.ToLower() == "y")
            {
                Console.WriteLine("\n--- ABC Pvt Ltd Employee System ---");
                Console.WriteLine("1. Add Contract Employee");
                Console.WriteLine("2. Add Payroll Employee");
                Console.WriteLine("3. Total Employees Count");
                Console.WriteLine("4. Display All Employees");
                Console.WriteLine("0. Exit");
                Console.Write("Enter choice: ");
                int ch = Convert.ToInt32(Console.ReadLine());

                if (ch == 1)
                {
                    ContractEmployee c = new ContractEmployee();

                    Console.Write("Enter Name: ");
                    c.EmpName = Console.ReadLine();

                    Console.Write("Enter Reporting Manager: ");
                    c.ReportingManager = Console.ReadLine();

                    Console.Write("Enter Contract Date (yyyy-mm-dd): ");
                    c.ContractDate = DateTime.Parse(Console.ReadLine());

                    Console.Write("Enter Duration: ");
                    c.Duration = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter Charges: ");
                    c.Charges = Convert.ToDecimal(Console.ReadLine());

                    repo.InsertContract(c);

                    Console.WriteLine("\nSaved Successfully!");
                    c.Display();
                }
                else if (ch == 2)
                {
                    PayrollEmployee p = new PayrollEmployee();

                    Console.Write("Enter Name: ");
                    p.EmpName = Console.ReadLine();

                    Console.Write("Enter Reporting Manager: ");
                    p.ReportingManager = Console.ReadLine();

                    Console.Write("Enter Joining Date (yyyy-mm-dd): ");
                    p.JoiningDate = DateTime.Parse(Console.ReadLine());

                    Console.Write("Enter Experience (years): ");
                    p.Experience = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter Basic Salary: ");
                    p.BasicSalary = Convert.ToDecimal(Console.ReadLine());

                    repo.InsertPayroll(p);

                    Console.WriteLine("\nSaved Successfully!");
                    p.Display();
                }
                else if (ch == 3)
                {
                    int total = repo.GetTotalEmployees();
                    Console.WriteLine("Total Employees = " + total);
                }
                else if (ch == 4)
                {
                    Console.WriteLine("\n===== CONTRACT EMPLOYEES =====");
                    var contracts = repo.GetAllContractEmployees();

                    if (contracts.Count == 0)
                        Console.WriteLine("No contract employees found.");
                    else
                        foreach (var c in contracts)
                            c.Display();

                    Console.WriteLine("\n===== PAYROLL EMPLOYEES =====");
                    var payrolls = repo.GetAllPayrollEmployees();

                    if (payrolls.Count == 0)
                        Console.WriteLine("No payroll employees found.");
                    else
                        foreach (var p in payrolls)
                            p.Display();
                }
                else if (ch == 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice!");
                }

                Console.Write("\nDo you want to continue? (y/n): ");
                choice = Console.ReadLine();
            }

            Console.WriteLine("\nProgram End.");
        }
    }
}
