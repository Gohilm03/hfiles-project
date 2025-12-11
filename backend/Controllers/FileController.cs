using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using HFilesApi.Models;

namespace HFilesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController : ControllerBase
    {
        private readonly IConfiguration _cfg;
        public FileController(IConfiguration cfg) => _cfg = cfg;
        private MySqlConnection GetConn() => new MySqlConnection(_cfg.GetConnectionString("Default"));

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] int userId, [FromForm] string fileType, [FromForm] string fileName, IFormFile file)
        {
            if (file == null) return BadRequest("File required");
            var allowed = new[] { ".pdf", ".png", ".jpg", ".jpeg" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowed.Contains(ext)) return BadRequest("Invalid file type");

            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

            var fname = $"{Guid.NewGuid()}{ext}";
            var path = Path.Combine(uploads, fname);
            using (var fs = new FileStream(path, FileMode.Create)) await file.CopyToAsync(fs);

            var publicPath = $"/uploads/{fname}";

            using var con = GetConn(); con.Open();
            var cmd = new MySqlCommand("INSERT INTO Files (UserId,FileName,FileType,FilePath,UploadedAt) VALUES (@u,@n,@t,@p,@dt)", con);
            cmd.Parameters.AddWithValue("@u", userId);
            cmd.Parameters.AddWithValue("@n", fileName);
            cmd.Parameters.AddWithValue("@t", fileType);
            cmd.Parameters.AddWithValue("@p", publicPath);
            cmd.Parameters.AddWithValue("@dt", DateTime.UtcNow);
            cmd.ExecuteNonQuery();

            return Ok(new { message = "Uploaded", filePath = publicPath });
        }

        [HttpGet("list/{userId}")]
        public IActionResult List(int userId)
        {
            using var con = GetConn(); con.Open();
            var cmd = new MySqlCommand("SELECT Id,FileName,FileType,FilePath,UploadedAt FROM Files WHERE UserId=@u ORDER BY UploadedAt DESC", con);
            cmd.Parameters.AddWithValue("@u", userId);
            var rdr = cmd.ExecuteReader();
            var list = new List<MedicalFile>();
            while (rdr.Read())
            {
                list.Add(new MedicalFile {
                    Id = Convert.ToInt32(rdr["Id"]),
                    UserId = userId,
                    FileName = rdr["FileName"].ToString(),
                    FileType = rdr["FileType"].ToString(),
                    FilePath = rdr["FilePath"].ToString(),
                    UploadedAt = Convert.ToDateTime(rdr["UploadedAt"])
                });
            }
            return Ok(list);
        }

        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            using var con = GetConn(); con.Open();
            var sel = new MySqlCommand("SELECT FilePath FROM Files WHERE Id=@i", con);
            sel.Parameters.AddWithValue("@i", id);
            var fp = sel.ExecuteScalar()?.ToString();
            if (!string.IsNullOrEmpty(fp))
            {
                var fileOnDisk = Path.Combine(Directory.GetCurrentDirectory(), fp.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));
                if (System.IO.File.Exists(fileOnDisk)) System.IO.File.Delete(fileOnDisk);
            }
            var cmd = new MySqlCommand("DELETE FROM Files WHERE Id=@i", con);
            cmd.Parameters.AddWithValue("@i", id);
            cmd.ExecuteNonQuery();
            return Ok(new { message = "Deleted" });
        }
    }
}
