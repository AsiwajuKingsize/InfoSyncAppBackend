using InfoSyncAppBackend.Application.DTOs;
using InfoSyncAppBackend.Domain.Entities;

namespace InfoSyncAppBackend.Application.Interfaces.Members;

public interface IMemberSubmissionService
{
    public Task<MemberContactUpdate> AddMemberContactUpdate(MemberSubmissionDto memberSubmissionDto);
}