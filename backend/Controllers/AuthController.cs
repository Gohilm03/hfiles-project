using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using HFilesApi.Models;

namespace HFilesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _cfg;
        public AuthController(IConfiguration cfg) => _cfg = cfg;

        private MySqlConnection GetConn() => new MySqlConnection(_cfg.GetConnectionString("Default"));

        [HttpPost("signup")]
        public IActionResult Signup([FromBody] UserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Email and password are required.");

            using var con = GetConn();
            con.Open();

            // check existing email
            var check = new MySqlCommand("SELECT COUNT(*) FROM Users WHERE Email=@e", con);
            check.Parameters.AddWithValue("@e", dto.Email);
            long c = (long)check.ExecuteScalar();
            if (c > 0) return BadRequest("Email already registered.");

            var hash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var cmd = new MySqlCommand("INSERT INTO Users (FullName,Email,Gender,Phone,PasswordHash) VALUES (@n,@e,@g,@p,@pwd)", con);
            cmd.Parameters.AddWithValue("@n", dto.FullName ?? "");
            cmd.Parameters.AddWithValue("@e", dto.Email);
            cmd.Parameters.AddWithValue("@g", dto.Gender ?? "");
            cmd.Parameters.AddWithValue("@p", dto.Phone ?? "");
            cmd.Parameters.AddWithValue("@pwd", hash);
            cmd.ExecuteNonQuery();

            return Ok(new { message = "Registered" });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] dynamic body)
        {
            string email = (string)body.email;
            string password = (string)body.password;

            using var con = GetConn();
            con.Open();

            var cmd = new MySqlCommand("SELECT Id,FullName,Email,PasswordHash FROM Users WHERE Email=@e", con);
            cmd.Parameters.AddWithValue("@e", email);
            var rdr = cmd.ExecuteReader();
            if (!rdr.Read()) return Unauthorized("Invalid credentials");
            var id = Convert.ToInt32(rdr["Id"]);
            var fullName = rdr["FullName"].ToString();
            var hash = rdr["PasswordHash"].ToString();
            rdr.Close();

            if (!BCrypt.Net.BCrypt.Verify(password, hash)) return Unauthorized("Invalid credentials");

            var token = Guid.NewGuid().ToString();
            return Ok(new { token, user = new { id, fullName, email } });
        }
    }
}
