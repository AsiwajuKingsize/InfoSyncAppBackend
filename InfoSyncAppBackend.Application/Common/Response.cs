using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfoSyncAppBackend.Application.Common
{
    public class Response<T>
    {
        public string? Status { get; set; } = "00";
        public string? Message { get; set; } = "sucesss";
        public T? Data { get; set; }
    }

}
