using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using EcommerceTEX_APIv01.Interfaces;
using EcommerceTEX_APIv01.DTOs;
using EcommerceTEX_APIv01.Models.Dtos;

namespace EcommerceTEX_APIv01.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // GET: api/Users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserReadDTO>>> GetAllUsers()
        {
            var users = await _userRepository.GetAllUsersAsync();
            return Ok(users);
        }

        // GET: api/Users/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserReadDTO>> GetUserById(int id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null)
                return NotFound(new { message = $"Usuario con id {id} no encontrado." });

            return Ok(user);
        }

        // POST: api/Users
        [HttpPost]
        public async Task<ActionResult> CreateUser([FromBody] UserCreateDTO userDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newId = await _userRepository.CreateUserAsync(userDto);
            if (newId <= 0)
                return StatusCode(500, new { message = "Error al crear el usuario." });

            return CreatedAtAction(nameof(GetUserById), new { id = newId }, new { Id = newId });
        }

        // PUT: api/Users/{id}
        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateUser(int id, [FromBody] UserUpdateDTO userDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _userRepository.UpdateUserAsync(id, userDto);
            if (!updated)
                return NotFound(new { message = $"Usuario con id {id} no encontrado." });

            return NoContent();
        }

        // DELETE: api/Users/{id}
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> SoftDeleteUser(int id)
        {
            var deleted = await _userRepository.SoftDeleteUserAsync(id);
            if (!deleted)
                return NotFound(new { message = $"Usuario con id {id} no encontrado o ya eliminado." });

            return NoContent();
        }

        // POST: api/Users/login
        [HttpPost("login")]
        public async Task<ActionResult<UserLoginResponseDTO>> Login([FromBody] UserLoginDTO loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _userRepository.LoginUserAsync(loginDto);
            if (result == null)
                return Unauthorized(new { message = "Credenciales inválidas." });

            return Ok(result);
        }
    }
}
