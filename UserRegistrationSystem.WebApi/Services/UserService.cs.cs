using AutoMapper;
using Microsoft.EntityFrameworkCore;
using UserRegistrationSystem.WebApi.Data;
using UserRegistrationSystem.WebApi.DTOs;
using UserRegistrationSystem.WebApi.Models;
using UserRegistrationSystem.WebApi.Services;

namespace Project.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;

    private readonly IMapper _mapper;

    private readonly ILogger<UserService> _logger;

    public UserService(
        AppDbContext context,
        IMapper mapper,
        ILogger<UserService> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task CreateAsync(CreateUserDto dto)
    {
        _logger.LogInformation("User registration started");

        try
        {
            var user = _mapper.Map<User>(dto);

            await _context.Users.AddAsync(user);

            await _context.SaveChangesAsync();

            _logger.LogInformation("User added successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while adding user");

            throw;
        }
    }
}