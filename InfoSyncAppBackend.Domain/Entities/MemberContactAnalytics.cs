using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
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

        public Guid MemberContactUpdateId { get; set; }
        [JsonIgnore]
        public MemberContactUpdate MemberContactUpdate { get; set; }

    }
}
