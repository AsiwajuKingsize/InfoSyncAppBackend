using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfoSyncAppBackend.Domain.Entities
{
    public class MemberContactAnalytics
    {
        public Guid Id { get; set; }

        //Metrics
        public decimal? LocationLatitude { get; set; }
        public decimal? LocationLongitude { get; set; }
        public string? IPAddress { get; set; }
        public string? OSAndBrowser { get; set; }

       

    }
}
