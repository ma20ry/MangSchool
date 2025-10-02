using Application.Helper.LoggingSystem.LoggingData;
using Domains.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NPOI.SS.Formula.Functions;
using Serilog;
using System.ComponentModel;
using System.Text.Json;

namespace Application.Helper.LoggingSystem
{
    public class LoggingService<T> : ILoggingService<T>
    {

        private readonly ILogger<T> _logger;

        public LoggingService(ILogger<T> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }



        public async Task<LogDataFormat> LogCreationSuccess<T>(T data, string endpointName)
        {

            var createInformation = new LogDataFormat
            {
                success = true,
                message = "Class successfully created!",
                Endpoint = endpointName,
                Data = data,
                Timestamp = DateTime.Now
            };

            Serilog.Log.Information(JsonSerializer.Serialize(createInformation, new JsonSerializerOptions
            {
                WriteIndented = true
            }).ToString() + ",");
            return createInformation;

        }
        public async Task<UpdateInformation> LogUpdateSuccess<T>(T data, string endpointName, T olddata)
        {

            var updateInformation = new UpdateInformation
            {
                success = true,
                message = "Class successfully Update!",
                Endpoint = endpointName,
                Data = data,
                olddata = olddata,
                Timestamp = DateTime.Now
            };


            Serilog.Log.Information(JsonSerializer.Serialize(updateInformation, new JsonSerializerOptions
            {
                WriteIndented = true // Proper syntax for indented JSON

            }).ToString() + ",");

            return updateInformation;
        }
        public async Task<LogDataFormat> LogDeleteSuccess<T>(string endpointName, T olddata)
        {

            var deleteInformation = new LogDataFormat
            {
                success = true,
                message = "Class successfully deleted!",
                Endpoint = endpointName,
                Data = olddata,
                Timestamp = DateTime.Now
            };


            Serilog.Log.Information(JsonSerializer.Serialize(deleteInformation, new JsonSerializerOptions
            {
                WriteIndented = true // Proper syntax for indented JSON

            }).ToString() + ",");

            return deleteInformation;
        }
        public async Task<LogDataFormat> LogGetSuccess<T>(T data, string endpointName)
        {

            var createInformation = new LogDataFormat
            {
                success = true,
                message = "Class successfully Get",
                Endpoint = endpointName,
                Data = data,
                Timestamp = DateTime.Now
            };

            Serilog.Log.Information(JsonSerializer.Serialize(createInformation, new JsonSerializerOptions
            {
                WriteIndented = true
            }).ToString() + ",");
            return createInformation;

        }

        public async Task<bool> LogGeneralError<T>(Exception ex, T data, string endpointName)
        {
            var errorDetails = new ErrorDetails
            {
                ErrorType = ex.GetType().Name,
                Message = ex.Message,
                Data = data,
                Endpoint = endpointName,
                Timestamp = DateTime.Now,
                userId = 1 // Replace with actual user ID if available
            };

            Serilog.Log.Error(ex, "Error occurred while processing request: {@ErrorDetails}", errorDetails);
            return false;
        }



       
       public async Task<bool> LogWarning<T>(WarningException warningException, string endpointName)
        {
            var errorDetails = new ErrorDetails
            {
                ErrorType = warningException.GetType().Name,
                Message = warningException.Message,
                Endpoint = endpointName,
                Timestamp = DateTime.UtcNow, // Use UTC for consistency
                userId = 1 // Replace with actual user ID if available
            };

            // Serialize error details
            Serilog.Log.Warning(JsonSerializer.Serialize(errorDetails, new JsonSerializerOptions
            {
                WriteIndented = true
            }).ToString() + ",");
          

         
            // Await any necessary asynchronous operations here if needed
            return false; // Placeholder for async operations
        }


    }


}