using FluentValidation;
using InfoSyncAppBackend.Application.DTOs;
using InfoSyncAppBackend.Application.Interfaces.Common;
using InfoSyncAppBackend.Application.Interfaces.Members;
using InfoSyncAppBackend.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System;
using System.ComponentModel.DataAnnotations;

namespace InfoSyncAppBackend.API.Controllers;

[ApiController]
[Route("api/members")]
[EnableRateLimiting("fixed")]
public class MemberSubmissionController : ControllerBase
{
    private readonly IMemberSubmissionService _submissionService;
    private readonly IValidator<MemberSubmissionDto> _validator;
    public MemberSubmissionController(IMemberSubmissionService submissionService, IValidator<MemberSubmissionDto> validator)
    {
        _submissionService = submissionService;
        _validator = validator;
    }

   
    [HttpPost("/add-member")]
    public async Task<ActionResult<MemberContactUpdate>> AddMemberContact(MemberSubmissionDto memberSubmissionDto)
    {
        var result = await _validator.ValidateAsync(memberSubmissionDto);
        if (!result.IsValid)
        {
            return BadRequest(new ProblemDetails()
            {
                Type = "Invalid Request",
                Detail = result.Errors.Single().ErrorMessage,
                Title = "Model validaation Failure",
                Instance = HttpContext.Request.Path
            });
        }
        var model = await _submissionService.AddMemberContactUpdate(memberSubmissionDto);
        return Ok(model);
    }


    [HttpGet("/ping")]
    public IActionResult ping()
    {
        return Ok("App is Up!!!");
    }
}