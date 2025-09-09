using AutoMapper;
using InfoSyncAppBackend.Application.DTOs;
using InfoSyncAppBackend.Domain.Entities;

namespace InfoSyncAppBackend.Application.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<MemberSubmissionDto, MemberContactUpdate>();
        CreateMap<MemberSubmissionDto, MemberContactAnalytics>();
    }
}