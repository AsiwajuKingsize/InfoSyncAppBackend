using InfoSyncAppBackend.Application.Interfaces.Persistence;
using InfoSyncAppBackend.Domain.Entities;
using InfoSyncAppBackend.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfoSyncAppBackend.Infrastructure.Repositories
{
    public class MemberContactAnalyticsRepository : GenericRepository<MemberContactAnalytics>, IMemberContactAnalyticsRepository
    {
        public MemberContactAnalyticsRepository(AppDbContext context) : base(context)
        {
        }



    }
}
