using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GroceryStore
{
    public class EmployeeRepository
    {
        private readonly string _connectionstring = @"Server=DRAGONSLAYER\SQLEXPRESS;Database=GroceryStoreDB;Integrated Security=True;TrustServerCertificate=True;";

        public void SaveEmployee(Employee worker)
        {
            using (SqlConnection conn = new SqlConnection(_connectionstring))
            {
                string query = "INSERT INTO Employees (Name, Salary, Designation) VALUES (@Name, @Salary, @Designation)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", worker.getename());
                cmd.Parameters.AddWithValue("@Salary", worker.getesalary());
                cmd.Parameters.AddWithValue("@Designation", worker.getdesignation());

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Employee> GetAllEmployees()
        {
            List<Employee> employees = new List<Employee>();
            using (SqlConnection conn = new SqlConnection(_connectionstring))
            {
                string query = "SELECT Name, Salary, Designation FROM Employees";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Employee worker = new Employee();
                    worker.setename(reader["Name"].ToString());
                    worker.setesalary(Convert.ToInt32(reader["Salary"]));
                    worker.setdesignation(reader["Designation"].ToString());
                    employees.Add(worker);
                }
            }
            return employees;
        }

        public void RewriteAllEmployees(List<Employee> workers)
        {
            using (SqlConnection conn = new SqlConnection(_connectionstring))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("DELETE FROM Employees", conn);
                cmd.ExecuteNonQuery();

                for (int i = 0; i < workers.Count; i++)
                {
                    string query = "INSERT INTO Employees (Name, Salary, Designation) VALUES (@Name, @Salary, @Designation)";
                    cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Name", workers[i].getename());
                    cmd.Parameters.AddWithValue("@Salary", workers[i].getesalary());
                    cmd.Parameters.AddWithValue("@Designation", workers[i].getdesignation());
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}