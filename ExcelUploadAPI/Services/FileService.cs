using CsvHelper;
using CsvHelper.Configuration;
using ExcelUploadAPI.Data;
using ExcelUploadAPI.Models;
using OfficeOpenXml;
using System.Globalization;

namespace ExcelUploadAPI.Services
{
    public class FileService
    {
        private readonly AppDbContext _context;

        public FileService(AppDbContext context)
        {
            _context = context;
        }

        public async Task ProcessExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty");

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            stream.Position = 0;

            using var package = new ExcelPackage(stream);
            var worksheet = package.Workbook.Worksheets[0];

            var rowCount = worksheet.Dimension?.Rows ?? 0;
            var colCount = worksheet.Dimension?.Columns ?? 0;

            if (rowCount < 2)
                throw new InvalidOperationException("Excel must contain header + data");

            // ✅ STEP 1: READ HEADERS
            var columnNames = new List<string>();
            for (int col = 1; col <= colCount; col++)
            {
                columnNames.Add(worksheet.Cells[1, col].Text.Trim().ToLower());
            }

            var employees = new List<Employee>();

            // ✅ STEP 2: LOOP ROWS
            for (int row = 2; row <= rowCount; row++)
            {
                try
                {
                    var rowData = new Dictionary<string, string>();

                    for (int col = 1; col <= colCount; col++)
                    {
                        var columnName = columnNames[col - 1];
                        var value = worksheet.Cells[row, col].Text;

                        rowData[columnName] = value;
                    }

                    // ✅ STEP 3: EXTRACT VALUES (DYNAMIC)
                    var name = rowData.ContainsKey("name") ? rowData["name"] : "";
                    var email = rowData.ContainsKey("email") ? rowData["email"] : "";
                    var salary = rowData.ContainsKey("salary") ? ParseDecimal(rowData["salary"]) : 0;

                    // ✅ AGE HANDLE HERE 🔥
                    var age = rowData.ContainsKey("age") && int.TryParse(rowData["age"], out var a) ? a : 0;

                    if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(email))
                    {
                        var employee = new Employee
                        {
                            Name = name,
                            Email = email,
                            Salary = salary,
                            Age = age   // ✅ IMPORTANT
                        };

                        employees.Add(employee);
                    }
                }
                catch
                {
                    continue;
                }
            }

            if (employees.Count == 0)
                throw new InvalidOperationException("No valid records found");

            _context.Employees.AddRange(employees);
            await _context.SaveChangesAsync();
        }
        public async Task ProcessCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty");

            using var stream = new StreamReader(file.OpenReadStream());
            using var csv = new CsvReader(stream, CultureInfo.InvariantCulture);

            csv.Context.RegisterClassMap<EmployeeMap>();
            var records = csv.GetRecords<Employee>().ToList();

            if (records.Count == 0)
                throw new InvalidOperationException("CSV file contains no data rows");

            var validEmployees = records
                .Where(e => !string.IsNullOrEmpty(e.Name) &&
                           !string.IsNullOrEmpty(e.Email))
                .ToList();

            if (validEmployees.Count == 0)
                throw new InvalidOperationException("No valid employee records found in the CSV file");

            _context.Employees.AddRange(validEmployees);
            await _context.SaveChangesAsync();
        }

        private decimal ParseDecimal(object? value)
        {
            if (value == null)
                return 0;

            var str = value.ToString()?.Trim();

            if (string.IsNullOrEmpty(str))
                return 0;

            // ✅ Clean unwanted characters
            str = str.Replace(",", "")
                     .Replace("₹", "")
                     .Replace("$", "");

            if (decimal.TryParse(str, out var result))
                return result;

            return 0;
        }
    }

    public sealed class EmployeeMap : ClassMap<Employee>
    {
        public EmployeeMap()
        {
            Map(m => m.Name).Index(0);
            Map(m => m.Email).Index(1);
            Map(m => m.Salary).Index(2);
        }
    }
}
