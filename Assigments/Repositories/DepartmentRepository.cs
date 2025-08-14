using Microsoft.Data.SqlClient;
using Assigments.Models;

namespace Assigments.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly string _connectionString;

        public DepartmentRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string not found.");
        }

        public IEnumerable<Department> GetAllDepartments()
        {
            var departments = new List<Department>();

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Departments";

                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        departments.Add(MapDepartment(reader));
                    }
                }
            }
            return departments;
        }

        public Department? GetDepartmentById(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Departments WHERE DepartmentId = @DepartmentId";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DepartmentId", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapDepartment(reader);
                        }
                    }
                }
            }
            return null;
        }

        public void AddDepartment(Department department)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Departments (DepartmentName, Description) 
                                VALUES (@DepartmentName, @Description)";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DepartmentName", department.DepartmentName ?? string.Empty);
                    cmd.Parameters.AddWithValue("@Description", (object?)department.Description ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateDepartment(Department department)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"UPDATE Departments 
                                SET DepartmentName = @DepartmentName, Description = @Description
                                WHERE DepartmentId = @DepartmentId";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DepartmentName", department.DepartmentName ?? string.Empty);
                    cmd.Parameters.AddWithValue("@Description", (object?)department.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DepartmentId", department.DepartmentId);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteDepartment(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Departments WHERE DepartmentId = @DepartmentId";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DepartmentId", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private Department MapDepartment(SqlDataReader reader)
        {
            return new Department
            {
                DepartmentId = reader["DepartmentId"] is DBNull ? 0 : Convert.ToInt32(reader["DepartmentId"]),
                DepartmentName = reader["DepartmentName"]?.ToString() ?? string.Empty,
                Description = reader["Description"]?.ToString() ?? string.Empty
            };
        }
    }
}
