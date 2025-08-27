using InfoSyncAppBackend.Application.Interfaces.Common;
using InfoSyncAppBackend.Application.Interfaces.Persistence;
using InfoSyncAppBackend.Application.Mappings;

namespace InfoSyncAppBackend.Tests.Services;

using AutoMapper;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using InfoSyncAppBackend.Application.DTOs;
using Moq;
using Xunit;

public class MemberSubmissionServiceTests
{
    private readonly Mock<IMemberContactUpdateRepository> _repoMock = new();
    private readonly Mock<ILoggerManager> _loggerMock = new();
    private readonly Mock<IValidator<MemberSubmissionDto>> _validatorMock = new();
    private readonly IMapper _mapper;

    public MemberSubmissionServiceTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<AutoMapperProfile>();
        },null);

        _mapper = config.CreateMapper();
    }

    //[Fact]
    //public async Task CreateMemberConctUpdateAsync_ReturnsFalse_WhenInvalidInput()
    //{
    //    // Arrange
    //    var mockRepo = new Mock<IUserRepository>();
    //    var service = new UserService(mockRepo.Object);

    //    // Act
    //    var success = await service.CreateUserAsync("", ""); // invalid

    //    // Assert
    //    Assert.False(success);
    //    mockRepo.Verify(repo => repo.AddAsync(It.IsAny<User>()), Times.Never);
    //}
}