using Microsoft.AspNetCore.Mvc;
using EnterpriseApi.Models;
using EnterpriseApi.Data;
using EnterpriseApi.DTOs;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

namespace EnterpriseApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        ////////////////// WITH ///////////////
        //////////////// MAPPER /////////////// 
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public UsersController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        /*
        ////////////////// WITHOUT ///////////////
        //////////////// MAPPER //////////////////
        private readonly AppDbContext _context;
        public UsersController(AppDbContext context)
        {
            _context = context;
        }
        */

        ////////////////// ASYNC /////////////////
        //////////////// WITH DTOs ///////////////
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users.ToListAsync();
            var response = _mapper.Map<List<UserResponseDto>>(users);
            return Ok(response);

            /* WITHOUT MAPPER
            var users = await _context.Users
                .Select(user => new UserResponseDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email
                })
                .ToListAsync();

            return Ok(users);
            */
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound("User not found");

            return Ok(_mapper.Map<UserResponseDto>(user));
            
            /* WITHOUT MAPPER
            var user = await _context.Users
                .Where(x => x.Id == id)
                .Select(user => new UserResponseDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email
                })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound("User not found");
            }

            return Ok(user);
            */
        }        

        [HttpPost]
        public async Task<IActionResult> AddUser(CreateUserDto dto)
        {
            var user = _mapper.Map<User>(dto);

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var response = _mapper.Map<UserResponseDto>(user);

            return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, response);            

            /* WITHOUT MAPPER
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email
            };

            await _context.Users.AddAsync(user);

            await _context.SaveChangesAsync();

            var response = new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };

            return CreatedAtAction(
                nameof(GetUserById),
                new { id = user.Id },
                response);

            */    
        }        

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UpdateUserDto dto)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound("User not found");

            _mapper.Map(dto, user);

            await _context.SaveChangesAsync();

            return Ok(_mapper.Map<UserResponseDto>(user));

            /* WITHOUT MAPPER   
            var existingUser = await _context.Users.FindAsync(id);

            if (existingUser == null)
            {
                return NotFound("User not found");
            }

            existingUser.Name = dto.Name;
            existingUser.Email = dto.Email;

            await _context.SaveChangesAsync();

            var response = new UserResponseDto
            {
                Id = existingUser.Id,
                Name = existingUser.Name,
                Email = existingUser.Email
            };

            return Ok(response);
            */
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound("User not found");
            }

            _context.Users.Remove(user);

            await _context.SaveChangesAsync();

            return Ok("User deleted successfully");
        }

        ////////////////// ASYNC /////////////////
        ///////////// WITHOUT DTOs ///////////////
        /*
        // GET → reads/fetches data from database
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users.ToListAsync();

            return Ok(users);
        }

        // GET BY ID
        // GET → reads/fetches data from database id base
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound("User not found");
            }

            return Ok(user);
        }

        // POST → inserts/saves new data into database directly with "User" class, exposing all fields
        [HttpPost]
        public async Task<IActionResult> AddUser(User user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 404
            }

            await _context.Users.AddAsync(user);

            await _context.SaveChangesAsync();

            return Ok(user);
        }

        // PUT Method
        // UPDATE user data with respect user id
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, User updatedUser)
        {
            var existingUser = await _context.Users.FindAsync(id);

            if (existingUser == null)
            {
                return NotFound("User not found");
            }

            existingUser.Name = updatedUser.Name;
            existingUser.Email = updatedUser.Email;

            await _context.SaveChangesAsync();

            return Ok(existingUser);
        }

        // DELETE Method
        // DELETE user data with respect user id
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound("User not found");
            }

            _context.Users.Remove(user);

            await _context.SaveChangesAsync();

            return Ok("User deleted successfully");
        }
        */

    }
}