using UserRegistrationSystem.WebApi.DTOs;

namespace UserRegistrationSystem.WebApi.DTOs;

public class CreateUserDto
{
    public string FullName { get; set; }

    public int Age { get; set; }

    public string PhoneNumber { get; set; }

    public AddressDto Address { get; set; }

    public HouseDto House { get; set; }

    public List<CarDto> Cars { get; set; }

    public List<FamilyMemberDto> FamilyMembers { get; set; }
}