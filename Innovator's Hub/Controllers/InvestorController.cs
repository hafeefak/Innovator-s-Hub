using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Innovator_s_Hub.DTOs;
using Innovator_s_Hub.Services;
using System.Security.Claims;
using InnovatorsHub.Dto;

namespace Innovator_s_Hub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Investor")]
    public class InvestorController : ControllerBase
    {
        private readonly IInvestorService _service;

        public InvestorController(IInvestorService service)
        {
            _service = service;
        }

        [HttpGet("ideas")]
        public async Task<IActionResult> GetAllIdeas()
        {
            var investorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var response = await _service.GetAllIdeasAsync(investorId);
            return Ok(response);
        }

        [HttpGet("ideas/{id}")]
        public async Task<IActionResult> GetIdeaById(int id)
        {
            var investorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var response = await _service.GetIdeaByIdAsync(investorId, id);
            return Ok(response);
        }

  
        [HttpGet("ideas/liked")]
        public async Task<IActionResult> GetLikedIdeas()
        {
            var investorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var response = await _service.GetLikedIdeasAsync(investorId);
            return Ok(response);
        }

        [HttpGet("ideas/saved")]
        public async Task<IActionResult> GetSavedIdeas()
        {
            var investorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var response = await _service.GetSavedIdeasAsync(investorId);
            return Ok(response);
        }

        [HttpGet("ideas/search")]
        public async Task<IActionResult> SearchIdeasByCategory([FromQuery] string category)
        {
            var investorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var response = await _service.SearchIdeasByCategoryAsync(investorId, category);
            return Ok(response);
        }

       
        [HttpPost("ideas/like")]
        public async Task<IActionResult> LikeIdea([FromBody] LikeSaveDto dto)
        {
            var investorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var response = await _service.LikeIdeaAsync(investorId, dto.IdeaId);
            return Ok(response);
        }

      
        [HttpPost("ideas/unlike")]
        public async Task<IActionResult> UnlikeIdea([FromBody] LikeSaveDto dto)
        {
            var investorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var response = await _service.UnlikeIdeaAsync(investorId, dto.IdeaId);
            return Ok(response);
        }

 
        [HttpPost("ideas/save")]
        public async Task<IActionResult> SaveIdea([FromBody] LikeSaveDto dto)
        {
            var investorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var response = await _service.SaveIdeaAsync(investorId, dto.IdeaId);
            return Ok(response);
        }

  
        [HttpPost("ideas/unsave")]
        public async Task<IActionResult> UnsaveIdea([FromBody] LikeSaveDto dto)
        {
            var investorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var response = await _service.UnsaveIdeaAsync(investorId, dto.IdeaId);
            return Ok(response);
        }

        [HttpPost("message")]
        public async Task<IActionResult> SendMessage([FromBody] MessageDto dto)
        {
            dto.FromUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var response = await _service.SendMessageAsync(dto);
            return Ok(response);
        }

        [HttpGet("messages/{otherUserId}")]
        public async Task<IActionResult> GetMessages(int otherUserId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var response = await _service.GetMessagesAsync(userId, otherUserId);
            return Ok(response);
        }
    }
}
