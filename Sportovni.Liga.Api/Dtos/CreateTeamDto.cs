using System.ComponentModel.DataAnnotations;

namespace Sportovni.Liga.Api.Dtos
{
    public class CreateTeamDto
    {
        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
