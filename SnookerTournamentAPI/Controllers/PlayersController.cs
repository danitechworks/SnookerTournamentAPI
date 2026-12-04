using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SnookerTournamentAPI.Data;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Services;
using SnookerTournamentAPI.DTOs;

namespace SnookerTournamentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayersController : ControllerBase
    {
        private readonly IPlayerService _playerService;

        public PlayersController(IPlayerService playerService)
        {
            _playerService = playerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var players = await _playerService.GetAllAsync();
            return Ok(players);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var player = await _playerService.GetByIdAsync(id);

            if (player is null)
                return NotFound();

            return Ok(player);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePlayerRequestDTO createPlayerRequest)
        {
            var player = new Player
            {
                FirstName = createPlayerRequest.FirstName,
                LastName = createPlayerRequest.LastName,
                Email = createPlayerRequest.Email
            };

            var createdPlayer = await _playerService.CreateAsync(player);
                        
            return CreatedAtAction(nameof(GetById), new { id = createdPlayer.Id }, createdPlayer);
        }
    }
}
