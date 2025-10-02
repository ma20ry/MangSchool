using Application.Helper.LoggingSystem.LoggingData;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Text.Json;
using ServiceStack.Web;
using Application.Helper.savefile;


namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController : ControllerBase
    {
        private readonly ISaveFile saveFile;

        public FileController(ISaveFile saveFile)
        {
            this.saveFile = saveFile;
        }
        // GET: api/File/get-file/{fileName}
        [HttpGet("get-file/")]
        public async Task<ActionResult> GetFile([FromQuery] string filterMessage = null,
                                         [FromQuery] bool? filterSuccess = null,
                                         [FromQuery] DateTime? filterTimestamp = null,
                                         [FromQuery] string filterEndpoint = null,
                                         [FromQuery] string filterData = null)
        {
            // Set log directory path
            // Assuming you're reading from "logfile.txt"

            // Assign current year and month
            int currentYear = DateTime.Now.Year;
            int currentMonth = DateTime.Now.Month;

            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "logs", currentYear.ToString(), currentMonth.ToString(),"Class", "Controller-" + currentYear.ToString()+ currentMonth.ToString()+".txt");
            
            try
            {
                // Check if the log file exists
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("File not found.");
                }
                var lines = await System.IO.File.ReadAllLinesAsync(filePath);
                string data = " ";
                List<LogDataFormat> logEntries = new List<LogDataFormat>();
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    try
                    {
                        // حاول تحليل السطر إلى كائن JSON
                        data = data + line;

                    }
                    catch (JsonException ex)
                    {
                        // تسجيل الخطأ الذي حدث أثناء التحليل
                        Log.Error(ex, "Failed to deserialize line: {Line}", line);
                        continue;
                    }
                }
                data = "[" + data;

                data = data.Remove(data.Count() - 1);
                data = data + "]";

                List<LogDataFormat> result = JsonSerializer.Deserialize<List<LogDataFormat>>(data);

                var filteredEntries = result.AsQueryable();
              

                // Apply filtering based on query parameters
                if (!string.IsNullOrEmpty(filterMessage))
                {
                    filteredEntries = filteredEntries.Where(entry => entry.message.Contains(filterMessage, StringComparison.OrdinalIgnoreCase));
                }
                if (filterSuccess.HasValue)
                {
                    filteredEntries = filteredEntries.Where(entry => entry.success == filterSuccess.Value);
                }

                // Filter by current year and month if no timestamp filter is provided
                if (filterTimestamp.HasValue)
                {
                    filteredEntries = filteredEntries.Where(entry => entry.Timestamp.Date == filterTimestamp.Value.Date);
                }
                else
                {
                    // If filterTimestamp is not provided, filter logs by the current year and month
                    filteredEntries = filteredEntries.Where(entry => entry.Timestamp.Year == currentYear && entry.Timestamp.Month == currentMonth);
                }

                // Filter by Endpoint
                if (!string.IsNullOrEmpty(filterEndpoint))
                {
                    filteredEntries = filteredEntries.Where(entry => entry.Endpoint.Equals(filterEndpoint, StringComparison.OrdinalIgnoreCase));
                }

                if (!filteredEntries.Any())
                {
                    return NotFound("No matching log entries found.");
                }

                // Return filtered entries as JSON
                return Ok(filteredEntries.ToList());
            }
            catch (Exception ex)
            {
                // Handle errors
                return StatusCode(500, $"An error occurred while reading the file: {ex.Message}");
            }
        }

    }
}