using Application.Helper.LoggingSystem.LoggingData;
using Domains.DTO;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Functions;

namespace Application.Helper.LoggingSystem
{
    public interface ILoggingService<T>
    {

        Task<LogDataFormat> LogCreationSuccess<T>(T genriclogger, string endpointName);
        Task<UpdateInformation> LogUpdateSuccess<T>(T data, string endpointName, T olddata);
        Task<LogDataFormat> LogDeleteSuccess<T>(string endpointName, T olddata);
        Task<bool> LogGeneralError<T>(Exception ex, T genriclogger, string endpointName);
    }
}