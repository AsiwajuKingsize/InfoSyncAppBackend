using InfoSyncAppBackend.Application.Interfaces.Persistence;
using InfoSyncAppBackend.Domain.Entities;
using InfoSyncAppBackend.Infrastructure.Data;

namespace InfoSyncAppBackend.Infrastructure.Repositories;

public class MemberContactUpdateRepository : GenericRepository<MemberContactUpdate>, IMemberContactUpdateRepository
{
    public MemberContactUpdateRepository(AppDbContext context) : base(context)
    {
    }


    
}