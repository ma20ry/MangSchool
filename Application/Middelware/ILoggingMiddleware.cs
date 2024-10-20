using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Middelware
{
    public interface ILoggingMiddleware
    {
         Task InvokeAsync(HttpContext context);
    }
}
