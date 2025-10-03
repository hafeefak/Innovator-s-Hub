using Innovator_s_Hub.DTOs;
using Innovator_s_Hub.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Innovator_s_Hub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Entrepreneur")]
    public class EntrepreneurController : ControllerBase
    {
        private readonly EntrepreneurService _service;

        public EntrepreneurController(EntrepreneurService service)
        {
            _service = service;
        }

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

        [HttpPost("create-idea")]
        public async Task<IActionResult> CreateIdea(IdeaCreateDto dto)
        {
            return Ok(await _service.CreateIdeaAsync(GetUserId(), dto));
        }

        [HttpGet("my-ideas")]
        public async Task<IActionResult> GetMyIdeas()
        {
            return Ok(await _service.GetMyIdeasAsync(GetUserId()));
        }

        [HttpGet("my-ideas/{id}")]
        public async Task<IActionResult> GetIdeaById(int id)
        {
            return Ok(await _service.GetIdeaByIdAsync(GetUserId(), id));
        }

        [HttpPut("update-idea/{id}")]
        public async Task<IActionResult> UpdateIdea(int id, IdeaUpdateDto dto)
        {
            return Ok(await _service.UpdateIdeaAsync(GetUserId(), id, dto));
        }

        [HttpDelete("delete-idea/{id}")]
        public async Task<IActionResult> DeleteIdea(int id)
        {
            return Ok(await _service.DeleteIdeaAsync(GetUserId(), id));
        }
    }
}
