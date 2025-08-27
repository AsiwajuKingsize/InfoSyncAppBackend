using InfoSyncAppBackend.Application.Common;

namespace InfoSyncAppBackend.Application.Interfaces.Common;

public interface IPaginationService
{
    Task<List<T>> ApplyPaginationAsync<T>(IQueryable<T> query, PagedQuery queryParams);
}