using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MissionThrive.Arise.Application.DTOs;
using MissionThrive.Arise.Application.Interfaces;

namespace MissionThrive.Arise.Api.Controllers;

[ApiController]
[Route("api/registrations")]
[Authorize(Roles = "Admin")]
public class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RegistrationListItemDto>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await _registrationService.GetAllAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<RegistrationDetailDto>> GetById(long id, CancellationToken cancellationToken)
    {
        var detail = await _registrationService.GetByIdAsync(id, cancellationToken);
        return detail is null ? NotFound() : Ok(detail);
    }
}
