using ApplicationLayer.Commen.DTOs;
using ApplicationLayer.Interfaces.UserInterface;
using AutoMapper;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfratructorLayer.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _appDbContext;
        private readonly IMapper _mapper;
        

        public UserRepository(AppDbContext appDbContext, IMapper mapper)
        {
            _appDbContext = appDbContext;
            _mapper = mapper;


    }

    public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _appDbContext.Users.ToListAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto> GetByIdAsync(int id)
        {
            var user = await _appDbContext.Users.FindAsync(id);
            return _mapper.Map<UserDto>(user);
        }

        public async Task AddAsync(CreateUserDto userDto)
        {
            var user = _mapper.Map<User>(userDto);
            await _appDbContext.Users.AddAsync(user);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, CreateUserDto userDto)
        {
            var user = await _appDbContext.Users.FindAsync(id);
            if (user != null)
            {
                _mapper.Map(userDto, user);
                _appDbContext.Users.Update(user);
                await _appDbContext.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _appDbContext.Users.FindAsync(id);
            if (user != null)
            {
                _appDbContext.Users.Remove(user);
                await _appDbContext.SaveChangesAsync();
            }
        }

        public async Task<UserDto?> GetByUsernameAsync(string username)
        {
            var user = await _appDbContext.Users.FirstOrDefaultAsync(u => u.UserName == username);
            return _mapper.Map<UserDto>(user);
        }
    }
}
