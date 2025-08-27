using InfoSyncAppBackend.Application.Common;
using InfoSyncAppBackend.Application.Interfaces.Common;
using Microsoft.EntityFrameworkCore;

namespace InfoSyncAppBackend.Infrastructure.Services.Common;

public class PaginationService : IPaginationService
{
    public async Task<List<T>> ApplyPaginationAsync<T>(IQueryable<T> query, PagedQuery queryParams)
    {
        int page = queryParams.PageNumber <= 0 ? 1 : queryParams.PageNumber;
        int pageSize = queryParams.PageSize <= 0 ? 10 : queryParams.PageSize;

        return await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
}