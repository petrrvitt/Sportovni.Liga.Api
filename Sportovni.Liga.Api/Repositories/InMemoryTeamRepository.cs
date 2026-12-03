using Sportovni.Liga.Api.Entities;

namespace Sportovni.Liga.Api.Repositories
{
    public class InMemoryTeamRepository : ITeamRepository
    {
        private readonly List<Team> _teams = new List<Team>
        {
            new Team {Id = 0, Name = "Florbal Hradec Králové"},
            new Team {Id = 1, Name = "FBC Dobruška"},
            new Team {Id = 2, Name = "FbK Kostelc nad Orlicí"}
        };

        public Task<List<Team>> GetAllAsync()
        {
            return Task.FromResult(_teams.ToList());
        }

        public Task<Team?> GetByIdAsync(int id)
        {
            foreach (var t in _teams)
            {
                if (t.Id == id)
                {
                    return Task.FromResult(t);
                }
            }
            return null;
        }

        public Task<bool> DeleteAsync(int id)
        {
            Team? found = null;
            foreach (Team t in _teams)
            {
                if (t.Id == id)
                {
                    found = t;
                    break;
                }
            }

            if (found is null)
                return Task.FromResult(false);

            _teams.Remove(found);
            return Task.FromResult(true);
        }

        public Task<Team> AddAsync(Team team)
        {
            int maxId = 0;
            foreach (Team t in _teams)
            {
                if (t.Id > maxId)
                    maxId = t.Id;
            }

            team.Id = maxId + 1;
            _teams.Add(team);
            return Task.FromResult(team);
        }
        public Task<Team?> UpdateAsync(int id, Team team)
        {
            Team? existing = null;

            foreach (Team t in _teams)
            {
                if (t.Id == id)
                {
                    existing = t;
                    break;
                }
            }

            if (existing is null)
                return Task.FromResult<Team?>(null);

            existing.Name = team.Name;

            return Task.FromResult<Team?>(existing);
        }
    }
}
