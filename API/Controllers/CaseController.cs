using ApplicationLayer.Commen.DTOs;
using ApplicationLayer.Interfaces.CaseInterface;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CaseController : ControllerBase
    {
        private readonly ICaseRepository _caseRepository;
        private readonly IMediator _mediator;

        public CaseController( ICaseRepository caseRepository, IMediator mediator)
        {
            _caseRepository = caseRepository;
            _mediator = mediator;
    }

    // GET: api/case
    [HttpGet]
        public async Task<IActionResult> GetAllCases()                      
        {
            var cases = await _caseRepository.GetAllAsync();
            return Ok(cases);
        }

        // GET: api/case/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCaseById(Guid id)
        {
            var caseItem = await _caseRepository.GetByIdAsync(id);
            if (caseItem == null)
                return NotFound($"Case with ID {id} not found.");

            return Ok(caseItem);
        }

        // POST: api/case
        [HttpPost]
        public async Task<IActionResult> CreateCase([FromBody] CaseDto caseDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _caseRepository.AddAsync(caseDto);
            return CreatedAtAction(nameof(GetCaseById), new { id = caseDto.CaseID }, caseDto);
        }

        // PATCH: api/case/{id}
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateCase(Guid id, [FromBody] CaseDto caseDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingCase = await _caseRepository.GetByIdAsync(id);
            if (existingCase == null)
                return NotFound($"Case with ID {id} not found.");

            await _caseRepository.UpdateAsync(id, caseDto);
            return NoContent();
        }

        // DELETE: api/case/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCase(Guid id)
        {
            var existingCase = await _caseRepository.GetByIdAsync(id);
            if (existingCase == null)
                return NotFound($"Case with ID {id} not found.");

            await _caseRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}
