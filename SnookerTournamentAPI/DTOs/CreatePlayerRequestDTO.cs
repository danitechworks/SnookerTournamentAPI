using System.ComponentModel.DataAnnotations;

namespace SnookerTournamentAPI.DTOs
{
    public class CreatePlayerRequestDTO
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } = string.Empty;
    }
}