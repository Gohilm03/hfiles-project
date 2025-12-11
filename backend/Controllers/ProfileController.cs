using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using HFilesApi.Models;

namespace HFilesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfileController : ControllerBase
    {
        private readonly IConfiguration _cfg;
        public ProfileController(IConfiguration cfg) => _cfg = cfg;
        private MySqlConnection GetConn() => new MySqlConnection(_cfg.GetConnectionString("Default"));

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            using var con = GetConn(); con.Open();
            var cmd = new MySqlCommand("SELECT Id,FullName,Email,Gender,Phone,ProfileImage FROM Users WHERE Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            var rdr = cmd.ExecuteReader();
            if (!rdr.Read()) return NotFound();
            var user = new {
                id = (int)rdr["Id"],
                fullName = rdr["FullName"].ToString(),
                email = rdr["Email"].ToString(),
                gender = rdr["Gender"].ToString(),
                phone = rdr["Phone"].ToString(),
                profileImage = rdr["ProfileImage"].ToString()
            };
            return Ok(user);
        }

        [HttpPost("update")]
        public async Task<IActionResult> Update([FromForm] int userId, [FromForm] string email, [FromForm] string gender, [FromForm] string phone, IFormFile? profileImage)
        {
            string? savedPublicPath = null;
            if (profileImage != null)
            {
                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
                var fname = $"{Guid.NewGuid()}_{Path.GetFileName(profileImage.FileName)}";
                var fpath = Path.Combine(uploads, fname);
                using var fs = new FileStream(fpath, FileMode.Create);
                await profileImage.CopyToAsync(fs);
                savedPublicPath = $"/uploads/{fname}";
            }

            using var con = GetConn(); con.Open();
            var sql = "UPDATE Users SET Email=@e, Gender=@g, Phone=@p" + (savedPublicPath != null ? ", ProfileImage=@img" : "") + " WHERE Id=@id";
            var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@e", email);
            cmd.Parameters.AddWithValue("@g", gender);
            cmd.Parameters.AddWithValue("@p", phone);
            cmd.Parameters.AddWithValue("@id", userId);
            if (savedPublicPath != null) cmd.Parameters.AddWithValue("@img", savedPublicPath);
            cmd.ExecuteNonQuery();

            return Ok(new { message = "Profile updated", profileImage = savedPublicPath });
        }
    }
}
