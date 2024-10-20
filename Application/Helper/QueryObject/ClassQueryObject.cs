using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Helper.QueryObject
{
    public class ClassQueryObject
    {
        public int? Id { get; set; } = null;
        public string? NameClass { get; set; } = null;
        public DateOnly? startdate { get; set; } = null;
        public DateOnly? enddate { get; set; } = null;
        public string? Endpoint { get; set; } = null;
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public int userId { get; set; } = 1;



    }
}
