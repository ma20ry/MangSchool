using Application.Helper;
using Application.Helper.LoggingSystem;
using Application.Interface;
using Application.Services;
using Domains.DTO;
using Domains.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using NPOI.Util;
using Serilog;
using System;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly IClassService _ClassService;
        private readonly ILogger<ClassController> _Logger;
        private readonly ILoggingService<ClassController> _loggingService;


        public ClassController(IClassService classService,
            ILoggingService<ClassController> loggingService,

            ILogger<ClassController> logger = null)
        {
            _ClassService = classService;
            //_Logger = logger;
            _Logger = logger;

            _loggingService = new LoggingService<ClassController>(logger);
        }

        [HttpPost]
        public async Task<ActionResult<Class>> Create(ClassCreateDTO classDto)
        {
            try
            {
                // Check if the model state is valid
                if (!ModelState.IsValid)
                {
                    // _loggingService.LogWarning("Invalid model state for ClassCreateDTO: {@ClassDto}", classDto);
                    return BadRequest(ModelState); // Return bad request with model state errors
                }

                // Attempt to create the class
                var data = await _ClassService.Create(classDto);

                // Log successful creation of the class
                string endpointName = HttpContext.Request.Path;
                _loggingService.LogCreationSuccess(classDto, endpointName);

                return Ok(data);
            }
            catch (DbUpdateException dbex)
            {
                string endpointName = HttpContext.Request.Path;
                _loggingService.LogGeneralError(dbex, classDto, endpointName);
                return BadRequest("An error occurred while processing your request.");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while processing the request at {Endpoint}. Error Message: {Message}");
                return StatusCode(500, "An internal error occurred while processing your request.");
            }

        }
        [HttpPut]
        public async Task<ActionResult<bool>> Update(ClassUpdateDTO classes)
        {
            if (classes == null)
            {
                return BadRequest("Invalid class ID.");
            }
            try {
                // Log successful creation of the class
                var existingClass = await _ClassService.GetByIdAsync(classes.Id);
                if (existingClass == null)
                {
                    return NotFound("Class not found.");
                }
                string endpointName = HttpContext.Request.Path;
                _loggingService.LogUpdateSuccess(classes, endpointName, existingClass);
                return await _ClassService.Update(classes);

            }
            catch (DbUpdateException dbex)
            {
                string endpointName = HttpContext.Request.Path;
                _loggingService.LogGeneralError(dbex, classes, endpointName);
                return BadRequest("An error occurred while processing your request.");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while processing the request at {Endpoint}. Error Message: {Message}");
                return StatusCode(500, "An internal error occurred while processing your request.");
            }

        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            // Validate the provided ID
            if (id <= 0)
            {
                return BadRequest("Invalid class ID.");
            }

            try
            {
                var existingClass = await _ClassService.GetByIdAsync(id);
                if (existingClass == null)
                {
                    return NotFound("Class not found.");
                }
                // Log successful deletion
                string endpointName = HttpContext.Request.Path;
                _loggingService.LogDeleteSuccess(endpointName, existingClass);
                return Ok(existingClass);
                // Return the deletion information
            }
            catch (DbUpdateException dbex)
            {
                string endpointName = HttpContext.Request.Path;
                _loggingService.LogGeneralError(dbex, id, endpointName);
                return BadRequest("An error occurred while processing your request.");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while processing the request at {Endpoint}. Error Message: {Message}");
                return StatusCode(500, "An internal error occurred while processing your request.");
            }
        }
        [HttpGet("{id}")]

        public async Task<ActionResult<ClassUpdateDTO>> GetByIdAsync(int id)
        {

            var data = await _ClassService.GetByIdAsync(id);

            if (data == null)
            {
                Log.Warning("not class {@ID} ", id);
                return BadRequest("NotFoun");
                /*throw new CustomNotFound();*/
            }
            try
            {

                var existingClass = await _ClassService.GetByIdAsync(id);
                if (existingClass == null)
                {
                    return NotFound("Class not found.");
                }
                string endpointName = HttpContext.Request.Path;
                _loggingService.LogDeleteSuccess(endpointName, existingClass);
                return Ok(existingClass);  // Return the deletion information
            }
            catch (DbUpdateException dbex)
            {
                string endpointName = HttpContext.Request.Path;
                _loggingService.LogGeneralError(dbex, id, endpointName);
                return BadRequest("An error occurred while processing your request.");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while processing the request at {Endpoint}. Error Message: {Message}");
                return StatusCode(500, "An internal error occurred while processing your request.");
            }



        }
    } }
   

