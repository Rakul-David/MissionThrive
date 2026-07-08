using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using MissionThrive.Arise.Application.Common;
using MissionThrive.Arise.Application.DTOs;
using MissionThrive.Arise.Application.Interfaces;

namespace MissionThrive.Arise.Api.Controllers;

[ApiController]
[Route("api/register")]
public class RegisterController : ControllerBase
{
    private readonly IRegistrationService _registrationService;
    private readonly IValidator<RegistrationCreateDto> _validator;

    public RegisterController(
        IRegistrationService registrationService,
        IValidator<RegistrationCreateDto> validator)
    {
        _registrationService = registrationService;
        _validator = validator;
    }

    [HttpPost]
    public async Task<ActionResult<RegistrationResponseDto>> Register(
        [FromBody] RegistrationCreateDto dto,
        CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(dto, cancellationToken);
        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            return ValidationProblem(ModelState);
        }

        try
        {
            var result = await _registrationService.RegisterAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(Register), new { id = result.RegistrationId }, result);
        }
        catch (DuplicateRegistrationException ex)
        {
            ModelState.AddModelError(ex.Field, ex.Message);
            return ValidationProblem(ModelState);
        }
    }

    [HttpGet("check-email")]
    public async Task<ActionResult<ExistsResponseDto>> CheckEmail([FromQuery] string email, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Ok(new ExistsResponseDto { Exists = false });
        }

        var exists = await _registrationService.EmailExistsAsync(email, cancellationToken);
        return Ok(new ExistsResponseDto { Exists = exists });
    }

    [HttpGet("check-mobile")]
    public async Task<ActionResult<ExistsResponseDto>> CheckMobile([FromQuery] string mobile, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(mobile))
        {
            return Ok(new ExistsResponseDto { Exists = false });
        }

        var exists = await _registrationService.MobileExistsAsync(mobile, cancellationToken);
        return Ok(new ExistsResponseDto { Exists = exists });
    }
}
