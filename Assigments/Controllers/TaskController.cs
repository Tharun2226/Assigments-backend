using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient; // For SqlConnection, SqlCommand, etc.
using Assigments.Models;       // For TaskModel
using System.Data;

namespace Assigments.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly string _connectionString;

        public TaskController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string not found.");
        }

        // GET: api/task
        [HttpGet]
        public IActionResult GetTasks()
        {
            List<TaskModel> tasks = new List<TaskModel>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM dbo.PersonalTask";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        tasks.Add(new TaskModel
                        {
                            TaskId = Convert.ToInt32(reader["TaskId"]),
                            Title = reader["Title"].ToString(),
                            Description = reader["Description"].ToString(),
                            IsCompleted = Convert.ToBoolean(reader["IsCompleted"]),
                            CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                            DueDate = reader["DueDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["DueDate"])
                        });
                    }
                }
            }
            return Ok(tasks);
        }

        // GET: api/task/{id}
        [HttpGet("{id}")]
        public IActionResult GetTaskById(int id)
        {
            TaskModel? task = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM dbo.PersonalTask WHERE TaskId = @TaskId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TaskId", id);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        task = new TaskModel
                        {
                            TaskId = Convert.ToInt32(reader["TaskId"]),
                            Title = reader["Title"].ToString(),
                            Description = reader["Description"].ToString(),
                            IsCompleted = Convert.ToBoolean(reader["IsCompleted"]),
                            CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                            DueDate = reader["DueDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["DueDate"])
                        };
                    }
                }
            }

            if (task == null)
                return NotFound();

            return Ok(task);
        }

        // POST: api/task
        [HttpPost]
        public IActionResult CreateTask([FromBody] TaskModel task)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "INSERT INTO dbo.PersonalTask (Title, Description, IsCompleted, CreatedDate, DueDate) " +
                               "VALUES (@Title, @Description, @IsCompleted, @CreatedDate, @DueDate)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", task.Title);
                    cmd.Parameters.AddWithValue("@Description", task.Description ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsCompleted", task.IsCompleted);
                    cmd.Parameters.AddWithValue("@CreatedDate", task.CreatedDate);
                    cmd.Parameters.AddWithValue("@DueDate", task.DueDate ?? (object)DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
            return Ok(new { Message = "Task created successfully" });
        }

        // PUT: api/task/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateTask(int id, [FromBody] TaskModel task)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "UPDATE dbo.PersonalTask SET Title=@Title, Description=@Description, " +
                               "IsCompleted=@IsCompleted, DueDate=@DueDate WHERE TaskId=@TaskId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TaskId", id);
                    cmd.Parameters.AddWithValue("@Title", task.Title);
                    cmd.Parameters.AddWithValue("@Description", task.Description ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsCompleted", task.IsCompleted);
                    cmd.Parameters.AddWithValue("@DueDate", task.DueDate ?? (object)DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
            return Ok(new { Message = "Task updated successfully" });
        }

        // DELETE: api/task/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteTask(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "DELETE FROM dbo.PersonalTask WHERE TaskId = @TaskId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TaskId", id);
                    cmd.ExecuteNonQuery();
                }
            }
            return Ok(new { Message = "Task deleted successfully" });
        }
    }
}
