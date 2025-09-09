using AutoMapper;
using InfoSyncAppBackend.Application.DTOs;
using InfoSyncAppBackend.Application.Interfaces.Common;
using InfoSyncAppBackend.Application.Interfaces.Members;
using InfoSyncAppBackend.Application.Interfaces.Persistence;
using InfoSyncAppBackend.Domain.Entities;
using System.Text.Json;

namespace InfoSyncAppBackend.Infrastructure.Services.Members;

public class MemberSubmissionService: IMemberSubmissionService
{
    private readonly IMemberContactUpdateRepository _memberRepo;
    private readonly IMemberContactAnalyticsRepository _memberAnalyticsRepo;
    private readonly IMapper _mapper;
    private readonly ILoggerManager _logger;
    private readonly IPaginationService _paginationService;
    
    public MemberSubmissionService(IMemberContactUpdateRepository memberRepo, IMapper mapper, ILoggerManager logger, 
        IPaginationService paginationService, IMemberContactAnalyticsRepository memberAnalyticsRepo)
    {
        _memberRepo = memberRepo;
        _mapper = mapper;
        _logger = logger;
        _paginationService = paginationService;
        _memberAnalyticsRepo = memberAnalyticsRepo; 
    }

    public async Task<MemberContactUpdate> AddMemberContactUpdate(MemberSubmissionDto memberSubmissionDto)
    {
        _logger.LogInfo($"Creating membership info: {JsonSerializer.Serialize(memberSubmissionDto)}");
        var newMemberContact = _mapper.Map<MemberContactUpdate>(memberSubmissionDto);
        newMemberContact.Id = Guid.NewGuid();
        await _memberRepo.AddAsync(newMemberContact);   
        await _memberRepo.SaveChangesAsync();
        await AddMemberContactAnalytics(newMemberContact.Id, memberSubmissionDto);
        return newMemberContact;    
    }

    private async Task AddMemberContactAnalytics(Guid id, MemberSubmissionDto memberSubmissionDto)
    {
        var newMemberAnalytics = _mapper.Map<MemberContactAnalytics>(memberSubmissionDto);
        newMemberAnalytics.Id = id;
        await _memberAnalyticsRepo.AddAsync(newMemberAnalytics);
        await _memberAnalyticsRepo.SaveChangesAsync();
    }
}