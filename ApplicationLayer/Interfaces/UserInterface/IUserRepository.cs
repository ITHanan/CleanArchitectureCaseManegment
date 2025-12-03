using ApplicationLayer.Commen.DTOs;
using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Interfaces.UserInterface
{
    public interface IUserRepository
    {
        // Gets all users from both the in-memory repository and the database
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto> GetByIdAsync(int id);
        Task AddAsync(CreateUserDto userDto);
        Task UpdateAsync(int id, CreateUserDto userDto);
        Task DeleteAsync(int id);
        Task<UserDto?> GetByUsernameAsync(string username);
    }
}

