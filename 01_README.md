## .NET 9 + EF Core 9 project, we must use the latest stable AutoMapper that supports modern .NET (9).
## Install AutoMapper via terminal
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection --version 12.0.1
dotnet restore
dotnet build

## create Mapping/UserProfile.cs and add following code
using AutoMapper;
using EnterpriseApi.Models;
using EnterpriseApi.DTOs;

namespace EnterpriseApi.Mapping;

public class UserProfile : Profile
{
    public UserProfile()
    {
        // DTO → Entity
        CreateMap<CreateUserDto, User>();

        CreateMap<UpdateUserDto, User>();

        // Entity → DTO
        CreateMap<User, UserResponseDto>();
    }
}

## Register AutoMapper in Program.cs
Add this line on top: using EnterpriseApi.Mapping;
Then register service: builder.Services.AddAutoMapper(typeof(UserProfile));

## Update Controllers/UsersController.cs
Now inject AutoMapper: using AutoMapper;
Add field: private readonly IMapper _mapper;
Update constructor:
public UserController(AppDbContext context, IMapper mapper)
{
    _context = context;
    _mapper = mapper;
}

## Replace Manual Mapping with AutoMapper
## REPLACE THIS:
var users = await _context.Users
    .Select(user => new UserResponseDto
    {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email
    })
    .ToListAsync();
return Ok(users);
## WITH:
var users = await _context.Users.ToListAsync();
var response = _mapper.Map<List<UserResponseDto>>(users);
return Ok(response);

all other changes are also done in code
without DTOs and without mapper codes are also present in commented section

## AutoMapper works in 3 ways:
## Type	                    Meaning
Map<T>()	                Create new object
Map(source, destination)	Update existing object
Profile	                    Central mapping rules