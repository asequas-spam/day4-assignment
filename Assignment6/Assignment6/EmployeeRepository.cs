using MySql.Data.MySqlClient;

namespace Assignment6
{
    public class EmployeeRepository
    {
        public int InsertEmployeeBase(Employee emp)
        {
            using var con = new MySqlConnection(DbConfig.ConnStr);
            con.Open();

            string sql =
                "INSERT INTO Employee (EmpName, ReportingManager, EmpType) " +
                "VALUES (@name, @mgr, @type); SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@name", emp.EmpName);
            cmd.Parameters.AddWithValue("@mgr", emp.ReportingManager);
            cmd.Parameters.AddWithValue("@type", emp.EmpType);

            int newId = System.Convert.ToInt32(cmd.ExecuteScalar());
            return newId;
        }

        public void InsertContract(ContractEmployee c)
        {
            c.EmpId = InsertEmployeeBase(c);

            using var con = new MySqlConnection(DbConfig.ConnStr);
            con.Open();

            string sql =
                "INSERT INTO ContractEmployee (EmpId, ContractDate, Duration, Charges) " +
                "VALUES (@id, @dt, @dur, @chg);";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", c.EmpId);
            cmd.Parameters.AddWithValue("@dt", c.ContractDate);
            cmd.Parameters.AddWithValue("@dur", c.Duration);
            cmd.Parameters.AddWithValue("@chg", c.Charges);

            cmd.ExecuteNonQuery();
        }

        public void InsertPayroll(PayrollEmployee p)
        {
            p.CalculateSalary();
            p.EmpId = InsertEmployeeBase(p);

            using var con = new MySqlConnection(DbConfig.ConnStr);
            con.Open();

            string sql =
                "INSERT INTO PayrollEmployee (EmpId, JoiningDate, Experience, BasicSalary, DA, HRA, PF, NetSalary) " +
                "VALUES (@id, @jd, @exp, @basic, @da, @hra, @pf, @net);";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", p.EmpId);
            cmd.Parameters.AddWithValue("@jd", p.JoiningDate);
            cmd.Parameters.AddWithValue("@exp", p.Experience);
            cmd.Parameters.AddWithValue("@basic", p.BasicSalary);
            cmd.Parameters.AddWithValue("@da", p.DA);
            cmd.Parameters.AddWithValue("@hra", p.HRA);
            cmd.Parameters.AddWithValue("@pf", p.PF);
            cmd.Parameters.AddWithValue("@net", p.NetSalary);

            cmd.ExecuteNonQuery();
        }
        public List<ContractEmployee> GetAllContractEmployees()
        {
            List<ContractEmployee> list = new List<ContractEmployee>();

            using var con = new MySqlConnection(DbConfig.ConnStr);
            con.Open();

            string sql = @"
                SELECT e.EmpId, e.EmpName, e.ReportingManager,
                       c.ContractDate, c.Duration, c.Charges
                FROM Employee e
                JOIN ContractEmployee c ON e.EmpId = c.EmpId";

            using var cmd = new MySqlCommand(sql, con);
            using var dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                ContractEmployee c = new ContractEmployee
                {
                    EmpId = dr.GetInt32("EmpId"),
                    EmpName = dr.GetString("EmpName"),
                    ReportingManager = dr.GetString("ReportingManager"),
                    ContractDate = dr.GetDateTime("ContractDate"),
                    Duration = dr.GetInt32("Duration"),
                    Charges = dr.GetDecimal("Charges")
                };

                list.Add(c);
            }

            return list;
        }

        public List<PayrollEmployee> GetAllPayrollEmployees()
        {
            List<PayrollEmployee> list = new List<PayrollEmployee>();

            using var con = new MySqlConnection(DbConfig.ConnStr);
            con.Open();

            string sql = @"
                SELECT e.EmpId, e.EmpName, e.ReportingManager,
                       p.JoiningDate, p.Experience, p.BasicSalary,
                       p.DA, p.HRA, p.PF, p.NetSalary
                FROM Employee e
                JOIN PayrollEmployee p ON e.EmpId = p.EmpId";

            using var cmd = new MySqlCommand(sql, con);
            using var dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                PayrollEmployee p = new PayrollEmployee
                {
                    EmpId = dr.GetInt32("EmpId"),
                    EmpName = dr.GetString("EmpName"),
                    ReportingManager = dr.GetString("ReportingManager"),
                    JoiningDate = dr.GetDateTime("JoiningDate"),
                    Experience = dr.GetInt32("Experience"),
                    BasicSalary = dr.GetDecimal("BasicSalary"),
                    DA = dr.GetDecimal("DA"),
                    HRA = dr.GetDecimal("HRA"),
                    PF = dr.GetDecimal("PF"),
                    NetSalary = dr.GetDecimal("NetSalary")
                };

                list.Add(p);
            }

            return list;
        }
        
        public int GetTotalEmployees()
        {
            using var con = new MySqlConnection(DbConfig.ConnStr);
            con.Open();

            using var cmd = new MySqlCommand("SELECT COUNT(*) FROM Employee;", con);
            return System.Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}




 
