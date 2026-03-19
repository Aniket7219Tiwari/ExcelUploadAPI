using ExcelUploadAPI.Data;
using ExcelUploadAPI.Models;
using ExcelUploadAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ExcelUploadAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UploadController : ControllerBase
    {
        private readonly FileService _fileService;
        private readonly ILogger<UploadController> _logger;
        private readonly AppDbContext _context;

        public UploadController(FileService fileService, ILogger<UploadController> logger, AppDbContext context)
        {
            _fileService = fileService;
            _logger = logger;
            _context = context;
        }

        [HttpPost("excel")]
        public async Task<IActionResult> UploadExcel(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { error = "File is required" });

                if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                    return BadRequest(new { error = "File must be in .xlsx format" });

                await _fileService.ProcessExcel(file);
                return Ok(new { message = "Excel file processed successfully", fileName = file.FileName });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }

        [HttpPost("csv")]
        public async Task<IActionResult> UploadCsv(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { error = "File is required" });

                if (!file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                    return BadRequest(new { error = "File must be in .csv format" });

                await _fileService.ProcessCsv(file);
                return Ok(new { message = "CSV file processed successfully", fileName = file.FileName });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }

        [HttpGet("employees")]
        public async Task<IActionResult> GetEmployees()
        {
            try
            {
                var employees = await _context.Employees.ToListAsync();
                return Ok(new { count = employees.Count, data = employees });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }

        //[HttpPost("test-data")]
        //public async Task<IActionResult> InsertTestData()
        //{
        //    try
        //   {
        //       // Clear existing data
        //       _context.Employees.RemoveRange(_context.Employees);
        //       await _context.SaveChangesAsync();

        //       // Insert test data
        //       var testEmployees = new List<Employee>
        //       {
        //           new Employee { Name = "John Doe", Email = "john@example.com", Salary = 50000 },
        //           new Employee { Name = "Jane Smith", Email = "jane@example.com", Salary = 60000 },
        //           new Employee { Name = "Bob Johnson", Email = "bob@example.com", Salary = 55000 }
        //       };

        //        _context.Employees.AddRange(testEmployees);
        //        await _context.SaveChangesAsync();

        //        return Ok(new { message = "Test data inserted successfully", count = testEmployees.Count });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error inserting test data");
        //        return StatusCode(500, new { error = ex.Message });
        //   }
        // }
    }
}