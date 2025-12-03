using ApplicationLayer.Commen.DTOs;
using ApplicationLayer.Interfaces.UserInterface;
using DomainLayer.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var usersDto = await _userRepository.GetAllAsync();
            return Ok(usersDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userDto = await _userRepository.GetByIdAsync(id);
            if (userDto == null) return NotFound();
            return Ok(userDto);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserDto userDto)
        {
            await _userRepository.AddAsync(userDto);
            return CreatedAtAction(nameof(GetById), new { id = 0 }, userDto); // Replace 0 with actual ID if needed
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateUserDto userDto)
        {
            await _userRepository.UpdateAsync(id, userDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _userRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}
