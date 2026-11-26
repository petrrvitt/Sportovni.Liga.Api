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
    }
}
