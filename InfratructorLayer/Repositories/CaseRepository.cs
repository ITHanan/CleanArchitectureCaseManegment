using ApplicationLayer.Commen.DTOs;
using ApplicationLayer.Interfaces.CaseInterface;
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
    public class CaseRepository : ICaseRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CaseRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task AddAsync(CaseDto caseDto)
        {
            var entity = _mapper.Map<Case>(caseDto);
            await _context.Cases.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<CaseDto> GetByIdAsync(Guid id)
        {
            var entity = await _context.Cases.FindAsync(id);
            return _mapper.Map<CaseDto>(entity);
        }

        public async Task<IEnumerable<CaseDto>> GetAllAsync()
        {
            var entities = await _context.Cases.ToListAsync();
            return _mapper.Map<IEnumerable<CaseDto>>(entities);
        }

        public async Task UpdateAsync(Guid id, CaseDto caseDto)
        {
            var entity = await _context.Cases.FindAsync(id);
            if (entity != null)
            {
                _mapper.Map(caseDto, entity);
                _context.Cases.Update(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _context.Cases.FindAsync(id);
            if (entity != null)
            {
                _context.Cases.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

    }
}
