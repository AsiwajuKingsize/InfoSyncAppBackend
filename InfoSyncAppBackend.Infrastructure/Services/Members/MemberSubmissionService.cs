using InfoSyncAppBackend.Application.DTOs;
using InfoSyncAppBackend.Application.Interfaces.Common;
using InfoSyncAppBackend.Application.Interfaces.Members;
using InfoSyncAppBackend.Application.Interfaces.Persistence;
using InfoSyncAppBackend.Domain.Entities;
using Mapster;
using System.Text.Json;

namespace InfoSyncAppBackend.Infrastructure.Services.Members;

public class MemberSubmissionService: IMemberSubmissionService
{
    private readonly IMemberContactUpdateRepository _memberRepo;
    private readonly IMemberContactAnalyticsRepository _memberAnalyticsRepo;
    private readonly ILoggerManager _logger;
    private readonly IPaginationService _paginationService;
    
    public MemberSubmissionService(IMemberContactUpdateRepository memberRepo, ILoggerManager logger, 
        IPaginationService paginationService, IMemberContactAnalyticsRepository memberAnalyticsRepo)
    {
        _memberRepo = memberRepo;      
        _logger = logger;
        _paginationService = paginationService;
        _memberAnalyticsRepo = memberAnalyticsRepo; 
    }

    public async Task<MemberContactUpdate> AddMemberContactUpdate(MemberSubmissionDto memberSubmissionDto)
    {
        _logger.LogInfo($"Creating member contact update : {JsonSerializer.Serialize(memberSubmissionDto)}");
        var newMemberContact = memberSubmissionDto.Adapt<MemberContactUpdate>();
        newMemberContact.Id = Guid.NewGuid();
        await _memberRepo.AddAsync(newMemberContact);   
        await _memberRepo.SaveChangesAsync();
        await AddMemberContactAnalytics(newMemberContact.Id, memberSubmissionDto);
        _logger.LogInfo($"End creating member contact update: {JsonSerializer.Serialize(newMemberContact)}");
        return newMemberContact;    
    }

    private async Task AddMemberContactAnalytics(Guid id, MemberSubmissionDto memberSubmissionDto)
    {
        var newMemberAnalytics = memberSubmissionDto.Adapt<MemberContactAnalytics>();
        newMemberAnalytics.Id = Guid.NewGuid();
        newMemberAnalytics.MemberContactUpdateId = id;
        await _memberAnalyticsRepo.AddAsync(newMemberAnalytics);
        await _memberAnalyticsRepo.SaveChangesAsync();
    }
}