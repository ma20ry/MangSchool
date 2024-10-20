using Application.Helper;
using Application.Interface;
using Application.Services;
using Domains.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Text.Json;

namespace API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _StudentService;
        private readonly ISaveFile saveFile;

        public StudentController(IStudentService studentService, ISaveFile saveFile)
        {
            _StudentService = studentService;
            this.saveFile = saveFile;
        }

       /* [HttpPost]
        public async Task<ActionResult> Create([FromForm] StudentCreateDTO std, IFormFile file)
        {
           
           // var data = await _StudentService.Create(std);
            try
            {
                if (file != null)
                {
                    std.img = $"https://{HttpContext.Request.Host.Value}" + await saveFile.SaveFileAsync("Img", file);

                }
                // Check if the model state is valid
                if (!ModelState.IsValid)
                {
                    // Log.Warning("Invalid model state for ClassCreateDTO: {@ClassDto}", classDto);
                    throw new dbexception();
                    //return BadRequest(ModelState); // Return bad request with model state errors
                }

                // Attempt to create the class
                var data = await _StudentService.Create(std);

                // Log successful creation of the class
                Log.Information("Created Student: {@StudentCreateDTO} at {Created}", std, DateTime.Now);
                Log.Information("Created Student Data: {@Student} at {Created}", data, DateTime.Now);

                return Ok(data);
            }
            catch (dbexception dbex)
            {
                Log.Error(dbex, "Database exception of type {ExceptionType} occurred while creating Student:" +
                    " {@StudentCreateDTO}. Error: {Message}", dbex.GetType().Name, std, dbex.Message);
                return StatusCode(500, "Internal server error occurred while processing your request.");
            }
            catch (Exception ex)
            {
                string endpointName = HttpContext.Request.Path;


                var errorDetails = new ErrorDetails
                {
                    ErrorType = ex.GetType().Name,
                    Message = ex.Message,
                    Data = std,
                    Endpoint = endpointName,
                    Timestamp = DateTime.Now,
                    userId = 1
                };

                Log.Error(System.Text.Json.JsonSerializer.Serialize(errorDetails, new JsonSerializerOptions
                {
                    WriteIndented = true // Proper syntax for indented JSON

                }));*/
                // Define the path where you want to save the JSON file
                /*   string filePath = "path/to/your/json/file.json";*/

                // Save the JSON data to the file

              /*  string errorJson =
             "{\n" +
             "\"Error\": {\n" +
             $"\"ErrorType\": \"{ex.GetType().Name}\",\n" +
             $"\"Message\": \"{ex.Message}\",\n" +
             "\"Data\": " + System.Text.Json.JsonSerializer.Serialize(std) + ",\n" +
             $"\"Endpoint\": \"{endpointName}\" ,\n" +
             $"\"Timestamp\" \"{DateTime.Now}\" ,\n" + // Use "O" for ISO 8601 format
             $"\"userId\": \"{1}\" \n" + // No comma needed after the last entry
             "}" +
             "}\n";
                return BadRequest("An error occurred while processing your request.");
            }*/
        //}
    
        [HttpPut]
        public async Task<ActionResult<bool>> Update(StudentUpdateDTO Studen)
        {
            if (Studen == null)
            {
                return BadRequest("Invalid Studen ID.");
            }
            return await _StudentService.Update(Studen);


        }
        [HttpDelete]
        public async Task<ActionResult> Delete(int id)
        {
            var std = await _StudentService.Delete(id);

            if (id == null)
            {
                return BadRequest("Invalid Studen ID.");
            }

            if (std == null)
            {
                return NotFound("Studen not found.");
            }
            return Ok(std);

        }
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDTO>> GetByIdAsync(int id)
        {
            var data = await _StudentService.GetByIdAsync(id);

            if (data == null )
            {
              
                return NotFound("No Studen found.");
            }
           
            return Ok(data);
        }

    }
}
