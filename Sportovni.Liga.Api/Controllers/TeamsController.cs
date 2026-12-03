using Microsoft.AspNetCore.Mvc;
using Sportovni.Liga.Api.Dtos;
using Sportovni.Liga.Api.Entities;
using Sportovni.Liga.Api.Services;

namespace Sportovni.Liga.Api.Controllers
{
    [ApiController]
    [Route("api/teams")]
    public class TeamsController : ControllerBase
    {
        private readonly TeamService _service;

        public TeamsController(TeamService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Team>>> GetAll()
        {
            List<Team> teams = await _service.GetAllAsync();
            return Ok(teams);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Team>> GetById(int id)
        {
            Team? team = await _service.GetByIdAsync(id);

            if (team is null)
                return NotFound(); // 404
            return Ok(team);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _service.DeleteAsync(id);
            if (!deleted)
                return NotFound(); // 404
            return NoContent(); // 204
        }

        [HttpPost]
        public async Task<ActionResult<Team>> Create(CreateTeamDto dto)
        {
            Team created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }


    }
}
