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
            // Název týmu nesmí být prázdný
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Název týmu nesmí být prázdný.");

            // Odstranění mezer na začátku a konci
            string name = dto.Name.Trim();

            // Kontrola, jestli tým se stejným názvem už existuje
            List<Team> all = await _repository.GetAllAsync();

            foreach (Team t in all)
            {
                if (t.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Tým s tímto názvem už existuje.");
            }

            Team team = new Team
            {
                Name = name
            };

            return await _repository.AddAsync(team);
        }

        public async Task<Team?> UpdateAsync(int id, UpdateTeamDto dto)
        {
            if (id <= 0)
                return null;

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Název týmu nesmí být prázdný.");

            string name = dto.Name.Trim();

            List<Team> all = await _repository.GetAllAsync();

            foreach (Team t in all)
            {
                if (t.Id != id &&
                    t.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("Tým s tímto názvem už existuje.");
                }
            }

            Team team = new Team
            {
                Name = name
            };

            return await _repository.UpdateAsync(id, team);
        }

    }
}
