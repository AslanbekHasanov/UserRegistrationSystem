using Microsoft.AspNetCore.Mvc;
using UserRegistrationSystem.WebApi.DTOs;
using Project.Services;
using UserRegistrationSystem.WebApi.Services;

namespace Project.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _service;

    private readonly ILogger<UserController> _logger;

    public UserController(
        IUserService service,
        ILogger<UserController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserDto dto)
    {
        _logger.LogInformation("Create endpoint called");

        await _service.CreateAsync(dto);

        return Ok("User created");
    }
}