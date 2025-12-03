using ApplicationLayer.Commen.DTOs;
using ApplicationLayer.Interfaces.CaseHandlerInterface;
using AutoMapper;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InfratructorLayer.Repository
{
    public class CaseHandlerRepository : ICaseHandlerRepository   
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CaseHandlerRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CaseHandlerDto>> GetAllCaseHandlersFromRepositoryAndDbAsync()
        {
            var entities = await _context.CaseHandlers
                .Include(ch => ch.HandledCases)
                .ToListAsync();

            return _mapper.Map<IEnumerable<CaseHandlerDto>>(entities);
        }

        public async Task<CaseHandlerDto> GetCaseHandlerByIdAsync(int id)
        {
            var entity = await _context.CaseHandlers
                .Include(ch => ch.HandledCases)
                .FirstOrDefaultAsync(ch => ch.Id == id);

            return _mapper.Map<CaseHandlerDto>(entity);
        }

        public async Task AddCaseHandlerAsync(CaseHandlerDto handlerDto)
        {
            var entity = _mapper.Map<CaseHandler>(handlerDto);
            await _context.CaseHandlers.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCaseHandlerAsync(int id, CaseHandlerDto updatedDto)
        {
            var entity = await _context.CaseHandlers.FindAsync(id);
            if (entity != null)
            {
                _mapper.Map(updatedDto, entity);
                _context.CaseHandlers.Update(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteCaseHandlerAsync(int id)
        {
            var entity = await _context.CaseHandlers.FindAsync(id);
            if (entity != null)
            {
                _context.CaseHandlers.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
