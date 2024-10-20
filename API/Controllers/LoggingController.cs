using Application.Helper;
using Application.Helper.LoggingSystem.LoggingData;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Text.Json;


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
            [HttpGet("get-file/{fileName}")]
            public async Task<ActionResult> GetFile(string fileName, [FromQuery] string filterMessage = null,
                                        [FromQuery] bool? filterSuccess = null,
                                        [FromQuery] DateTime? filterTimestamp = null,
                                        [FromQuery] string filterEndpoint = null,
                                        [FromQuery] string filterData = null)
            {
                // تحديد مسار الملف
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "logs", fileName);

                try
                {
                    // تحقق مما إذا كان الملف موجودًا
                    if (!System.IO.File.Exists(filePath))
                    {
                        return NotFound($"File '{fileName}' not found.");
                    }

                    // جلب محتوى الملف كسلسلة من السطور
                    var lines = await System.IO.File.ReadAllLinesAsync(filePath);

                    // قائمة للاحتفاظ بالسجلات المحللة
                    List<LogDataFormat> logEntries = new List<LogDataFormat>();

                    // محاولة تحليل كل سطر كـ JSON
                    foreach (var line in lines)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        try
                        {
                            // حاول تحليل السطر إلى كائن JSON
                            var logEntry = JsonSerializer.Deserialize<LogDataFormat>(line);
                            if (logEntry != null)
                            {
                                logEntries.Add(logEntry);
                            }
                        }
                        catch (JsonException ex)
                        {
                            // تسجيل الخطأ الذي حدث أثناء التحليل
                            Log.Error(ex, "Failed to deserialize line: {Line}", line);
                            continue;
                        }
                    }

                    // تنفيذ الفلترة بناءً على المدخلات
                    var filteredLogs = logEntries.Where(log =>
                    {
                        bool matches = true;

                        // فلترة بناءً على الرسالة
                        if (!string.IsNullOrWhiteSpace(filterMessage))
                        {
                            matches &= log.message.Contains(filterMessage, StringComparison.OrdinalIgnoreCase);
                        }

                        // فلترة بناءً على حالة النجاح
                        if (filterSuccess.HasValue)
                        {
                            matches &= log.success == filterSuccess.Value;
                        }

                        // فلترة بناءً على التاريخ والوقت
                        if (filterTimestamp.HasValue)
                        {
                            matches &= log.Timestamp.Date == filterTimestamp.Value.Date;
                        }

                        // فلترة بناءً على الـ Endpoint
                        if (!string.IsNullOrWhiteSpace(filterEndpoint))
                        {
                            matches &= log.Endpoint.Contains(filterEndpoint, StringComparison.OrdinalIgnoreCase);
                        }

                        // فلترة بناءً على البيانات (Data)
                        if (!string.IsNullOrWhiteSpace(filterData))
                        {
                            // التأكد من أن filterData يتم التعامل معها كـ JSON قبل المقارنة
                            matches &= JsonSerializer.Serialize(log.Data).Contains(filterData, StringComparison.OrdinalIgnoreCase);
                        }

                        return matches;
                    }).ToList();

                    // إذا كانت الفلترة أعادت نتائج فارغة
                    if (!filteredLogs.Any())
                    {
                        return NotFound("No matching log entries found.");
                    }

                    // إرجاع البيانات المفلترة كاستجابة JSON
                    return Ok(filteredLogs);
                }
                catch (Exception ex)
                {
                    // في حالة حدوث خطأ
                    return StatusCode(500, $"An error occurred while reading the file: {ex.Message}");
                }
            }


        }
    }