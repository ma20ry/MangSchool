using Application.Helper.LoggingSystem;
using Application.Helper.savefile;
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
        private readonly ILogger<ClassController> _Logger;
        private readonly ILoggingService<ClassController> _loggingService;

        public StudentController(IStudentService studentService, ISaveFile saveFile, ILogger<ClassController> logger, ILoggingService<ClassController> loggingService)
        {
            _StudentService = studentService;
            this.saveFile = saveFile;
            _Logger = logger;
            _loggingService = loggingService;
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromForm] StudentCreateDTO std, IFormFile file)
        {
       
            try
            {
                if (!ModelState.IsValid)
                {
                    // _loggingService.LogWarning("Invalid model state for ClassCreateDTO: {@ClassDto}", classDto);
                    return BadRequest(ModelState); // Return bad request with model state errors
                }
                var data = await _StudentService.Create(std);

                // Log successful creation of the class
                string endpointName = HttpContext.Request.Path;
                _loggingService.LogCreationSuccess(std, endpointName);
                return Ok(data);
                }

            catch (DbUpdateException dbex)
            {
                string endpointName = HttpContext.Request.Path;
                _loggingService.LogGeneralError(dbex, std, endpointName);
                return BadRequest("An error occurred while processing your request.");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while processing the request at {Endpoint}. Error Message: {Message}");
                return StatusCode(500, "An internal error occurred while processing your request.");
            }
        }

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
