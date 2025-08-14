using System.Data;
using Microsoft.Data.SqlClient;
using Assigments.Models;

namespace Assigments.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        }

        public IEnumerable<Employee> GetAll()
        {
            var employees = new List<Employee>();

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = "SELECT * FROM Employees";
            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                employees.Add(MapEmployee(reader));
            }

            return employees;
        }

        public Employee? GetById(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = "SELECT * FROM Employees WHERE EmployeeId = @EmployeeId";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@EmployeeId", id);

            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapEmployee(reader) : null;
        }

        public void Add(Employee employee)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = @"
                INSERT INTO Employees 
                (FirstName, LastName, Email, Phone, DepartmentId, Salary, HireDate, IsActive) 
                VALUES (@FirstName, @LastName, @Email, @Phone, @DepartmentId, @Salary, @HireDate, @IsActive)";

            using var cmd = new SqlCommand(query, conn);
            AddParameters(cmd, employee);
            cmd.ExecuteNonQuery();
        }

        public void Update(Employee employee)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = @"
                UPDATE Employees SET 
                FirstName = @FirstName, LastName = @LastName, Email = @Email, Phone = @Phone, 
                DepartmentId = @DepartmentId, Salary = @Salary, HireDate = @HireDate, IsActive = @IsActive
                WHERE EmployeeId = @EmployeeId";

            using var cmd = new SqlCommand(query, conn);
            AddParameters(cmd, employee);
            cmd.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = "DELETE FROM Employees WHERE EmployeeId = @EmployeeId";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@EmployeeId", id);
            cmd.ExecuteNonQuery();
        }

        // Helper method to map Employee object from SqlDataReader
        private Employee MapEmployee(SqlDataReader reader)
        {
            return new Employee
            {
                EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                FirstName = reader["FirstName"].ToString() ?? "",
                LastName = reader["LastName"].ToString() ?? "",
                Email = reader["Email"].ToString() ?? "",
                Phone = reader["Phone"] == DBNull.Value ? null : reader["Phone"].ToString(),
                DepartmentId = Convert.ToInt32(reader["DepartmentId"]),
                Salary = Convert.ToDecimal(reader["Salary"]),
                HireDate = Convert.ToDateTime(reader["HireDate"]),
                IsActive = Convert.ToBoolean(reader["IsActive"])
            };
        }

        // Helper method to add parameters for insert/update
        private void AddParameters(SqlCommand cmd, Employee employee)
        {
            cmd.Parameters.AddWithValue("@FirstName", employee.FirstName);
            cmd.Parameters.AddWithValue("@LastName", employee.LastName);
            cmd.Parameters.AddWithValue("@Email", employee.Email);
            cmd.Parameters.AddWithValue("@Phone", (object?)employee.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DepartmentId", employee.DepartmentId);
            cmd.Parameters.AddWithValue("@Salary", employee.Salary);
            cmd.Parameters.AddWithValue("@HireDate", employee.HireDate);
            cmd.Parameters.AddWithValue("@IsActive", employee.IsActive);
        }
    }
}
