using Sportovni.Liga.Api.Dtos;
using Sportovni.Liga.Api.Entities;
using Sportovni.Liga.Api.Repositories;
using System.Reflection.Metadata.Ecma335;

namespace Sportovni.Liga.Api.Services
{
    public class TeamService
    {
        private readonly ITeamRepository _repository;

        public TeamService(ITeamRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Team>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Team?> GetByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _repository.GetByIdAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                return false;
            return await _repository.DeleteAsync(id);
        }

        public async Task<Team> CreateAsync(CreateTeamDto dto)
        {
            Team team = new Team
            {
                Name = dto.Name
            };
            return await _repository.AddAsync(team);
        }
    }
}
