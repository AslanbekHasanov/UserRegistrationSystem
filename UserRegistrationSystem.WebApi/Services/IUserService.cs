using UserRegistrationSystem.WebApi.DTOs;

namespace UserRegistrationSystem.WebApi.Services
{
    public interface IUserService
    {
        Task CreateAsync(CreateUserDto dto);
    }
}
