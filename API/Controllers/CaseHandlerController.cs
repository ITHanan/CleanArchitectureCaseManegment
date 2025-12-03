using ApplicationLayer.Commen.DTOs;
using ApplicationLayer.Interfaces.CaseHandlerInterface;
using DomainLayer.Models;
using Microsoft.AspNetCore.Mvc;
using System;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CaseHandlerController : ControllerBase
    {
        private readonly ICaseHandlerRepository _caseHandlerRepository;

        public CaseHandlerController(ICaseHandlerRepository caseHandlerRepository)
        {
            _caseHandlerRepository = caseHandlerRepository;
        }

        // GET: api/casehandler
        [HttpGet]
        public IActionResult GetAllCaseHandlers()
        {
            var handlers = _caseHandlerRepository.GetAllCaseHandlersFromRepositoryAndDbAsync();
            return Ok(handlers);
        }

        // GET: api/casehandler/{id}
        [HttpGet("{id}")]
        public IActionResult GetCaseHandlerById(int id)
        {
            var handler = _caseHandlerRepository.GetCaseHandlerByIdAsync(id);
            if (handler == null)
                return NotFound($"CaseHandler with ID {id} not found.");

            return Ok(handler);
        }

        // POST: api/casehandler
        [HttpPost]
        public IActionResult CreateCaseHandler([FromBody] CaseHandlerDto handlerDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _caseHandlerRepository.AddCaseHandlerAsync(handlerDto);
            return CreatedAtAction(nameof(GetCaseHandlerById), new { id = handlerDto.Id }, handlerDto);
        }

        // PATCH: api/casehandler/{id}
        [HttpPatch("{id}")]
        public IActionResult UpdateCaseHandler(int id, [FromBody] CaseHandlerDto updatedHandlerDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingHandler = _caseHandlerRepository.GetCaseHandlerByIdAsync(id);
            if (existingHandler == null)
                return NotFound($"CaseHandler with ID {id} not found.");

            // Optional: Ensure the ID in route and body match
            updatedHandlerDto.Id = id;

            _caseHandlerRepository.UpdateCaseHandlerAsync( id, updatedHandlerDto);
            return NoContent();
        }

        // DELETE: api/casehandler/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteCaseHandler(int id)
        {
            var existingHandler = _caseHandlerRepository.GetCaseHandlerByIdAsync(id);
            if (existingHandler == null)
                return NotFound($"CaseHandler with ID {id} not found.");

            _caseHandlerRepository.DeleteCaseHandlerAsync(id);
            return NoContent();
        }
    }
}
