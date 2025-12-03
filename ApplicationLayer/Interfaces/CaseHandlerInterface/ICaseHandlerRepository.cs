using ApplicationLayer.Commen.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApplicationLayer.Interfaces.CaseHandlerInterface
{
    public interface ICaseHandlerRepository
    {
        Task<IEnumerable<CaseHandlerDto>> GetAllCaseHandlersFromRepositoryAndDbAsync();
        Task<CaseHandlerDto> GetCaseHandlerByIdAsync(int id);
        Task AddCaseHandlerAsync(CaseHandlerDto handlerDto);
        Task UpdateCaseHandlerAsync(int id, CaseHandlerDto updatedHandlerDto);
        Task DeleteCaseHandlerAsync(int id);
    }
}
