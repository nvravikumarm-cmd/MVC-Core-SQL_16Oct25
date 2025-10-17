using Employee.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace Employee.Service.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly string _connStr;
        private readonly IConfiguration _configuration;

        public EmployeeController(IConfiguration configuration)
        {
            _configuration = configuration;
            _connStr = _configuration.GetConnectionString("EmployeeDb");
        }



        [HttpPost("register")]
        public IActionResult RegisterEmployee([FromBody] EmployeeDto employee)
        {
            try
            {
                using (var conn = new SqlConnection(_connStr))
                using (var cmd = new SqlCommand("usp_InsertEmployee", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Name", employee.Name);
                    cmd.Parameters.AddWithValue("@Email", employee.Email);
                    cmd.Parameters.AddWithValue("@Gender", employee.Gender);
                    cmd.Parameters.AddWithValue("@DOB", employee.DOB);
                    cmd.Parameters.AddWithValue("@Role", employee.Role);
                    cmd.Parameters.AddWithValue("@Status", "Pending");
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                // TODO: Replace with an async workflow engine in .NET Core, e.g., Workflow Core/Elsa
                // Start workflow for approval
                // WorkflowInvoker.Invoke(new ApproveEmployeeActivity(), new Dictionary<string, object> { { "Employee", employee } });
            
            }
            catch (SqlException ex)
            {
                return StatusCode(500, $"Database error: {ex.Message}");
            }
            return Ok(true);
        }

        [HttpPost("login")]
        public ActionResult<EmployeeDto> Login([FromBody] LoginRequest login)
        {
            // TODO: Add actual captcha validation

            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand("LoginEmployee", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Email", login.Email);
                cmd.Parameters.AddWithValue("@Password", login.Password);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new EmployeeDto
                        {
                            Name = reader["Name"].ToString(),
                            Email = reader["Email"].ToString(),
                            Gender = reader["Gender"].ToString(),
                            DOB = Convert.ToDateTime(reader["DOB"]),
                            Role = reader["Role"].ToString(),
                            Status = reader["Status"].ToString()
                        };
                    }
                }
            }
            return NotFound();
        }

        [HttpGet]
        public ActionResult<List<EmployeeDto>> GetAllEmployees()
        {
            var list = new List<EmployeeDto>();
            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand("GetAllEmployees", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new EmployeeDto
                        {
                            Name = reader["Name"].ToString(),
                            Email = reader["Email"].ToString(),
                            Gender = reader["Gender"].ToString(),
                            DOB = Convert.ToDateTime(reader["DOB"]),
                            Role = reader["Role"].ToString(),
                            Status = reader["Status"].ToString()
                        });
                    }
                }
            }
            return list;
        }
    }

    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Captcha { get; set; }
    }
}
