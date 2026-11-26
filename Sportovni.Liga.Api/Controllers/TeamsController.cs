using Microsoft.AspNetCore.Mvc;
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
    }
}
