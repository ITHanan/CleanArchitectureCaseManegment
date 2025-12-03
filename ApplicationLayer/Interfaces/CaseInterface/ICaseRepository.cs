using ApplicationLayer.Commen.DTOs;
using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Interfaces.CaseInterface
{
    public interface ICaseRepository
    {

        Task AddAsync(CaseDto caseDto);
        Task<CaseDto> GetByIdAsync(Guid id);
        Task<IEnumerable<CaseDto>> GetAllAsync();
        Task UpdateAsync(Guid id, CaseDto caseDto);
        Task DeleteAsync(Guid id);
    }

}

