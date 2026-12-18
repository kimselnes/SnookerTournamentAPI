using Microsoft.AspNetCore.Mvc;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Services;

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
        public async Task<IActionResult> Create(Player player)
        {
            try
            {
                var createdPlayer = await _playerService.CreateAsync(player);
                return CreatedAtAction(nameof(GetById), new { id = createdPlayer.Id }, createdPlayer);
            }
            catch (InvalidOperationException ex)
            {

                return Conflict(ex.Message);
            }


            //try
            //{
            //    var createdPlayer = await _playerService.CreateAsync(player);

            //    return CreatedAtAction(nameof(GetById), new { id = createdPlayer.Id }, createdPlayer);
            //}
            //catch (InvalidOperationException ex)
            //{

            //    return Conflict(ex.Message);
            //}
        }
    }
}
