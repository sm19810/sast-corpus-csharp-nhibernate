using System.Formats.Tar;
using System.IO.Compression;
using Microsoft.AspNetCore.Mvc;

namespace OrdersApi.Controllers;

[ApiController]
[Route("api/backup")]
public class BackupController : ControllerBase
{
    [HttpPost("archive")]
    public IActionResult Archive([FromQuery] string folder)
    {
        if (folder != "orders")
        {
            return BadRequest("Invalid folder.");
        }

        const string sourcePath = "/data/orders";
        const string backupPath = "/backups/orders.tgz";

        if (!Directory.Exists(sourcePath))
        {
            return NotFound("Source folder not found.");
        }

        try
        {
            Directory.CreateDirectory("/backups");

            using var fileStream = System.IO.File.Create(backupPath);
            using var gzipStream = new GZipStream(
                fileStream, CompressionLevel.Optimal);

            TarFile.CreateFromDirectory(
                sourcePath, gzipStream, true);

            return Ok(new { exit = 0 });
        }
        catch (IOException)
        {
            return StatusCode(500, "Backup failed.");
        }
        catch (UnauthorizedAccessException)
        {
            return StatusCode(500, "Backup access denied.");
        }
    }
}
