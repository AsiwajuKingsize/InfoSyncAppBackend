using FluentValidation;
using InfoSyncAppBackend.Application.Common;
using InfoSyncAppBackend.Application.DTOs;
using InfoSyncAppBackend.Application.Interfaces.Common;
using InfoSyncAppBackend.Application.Interfaces.Members;
using InfoSyncAppBackend.Domain.Entities;
using Microsoft.AspNetCore.Http;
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


    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Response<MemberContactUpdate>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    [Produces("application/json")]
    [Consumes("application/json")]
    [HttpPost("/add-member")]
    public async Task<ActionResult<Response<MemberContactUpdate>>> AddMemberContact(MemberSubmissionDto memberSubmissionDto)
    {
        var result = new Response<MemberContactUpdate>();
        var validatorResult = await _validator.ValidateAsync(memberSubmissionDto);
        if (!validatorResult.IsValid)
        {
            return BadRequest(new ProblemDetails()
            {
                Type = "Invalid Request",
                Detail = validatorResult.Errors.First().ErrorMessage,
                Title = "Model validation Failure",
                Instance = HttpContext.Request.Path
            });
        }
        memberSubmissionDto.IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        memberSubmissionDto.OSAndBrowser = Request.Headers["User-Agent"].ToString();
        result.Data = await _submissionService.AddMemberContactUpdate(memberSubmissionDto);
        return Ok(result);
    }


    [HttpGet("/ping")]
    public IActionResult ping()
    {
        return Ok("App is Up!!!");
    }
}