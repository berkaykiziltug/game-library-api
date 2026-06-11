using GameLibrary.Application.Dtos.UserGameDtos;
using GameLibrary.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GameLibraryProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserGameController : ControllerBase
    {
        private readonly IUserGameService _userGameService;

        public UserGameController(IUserGameService userGameService)
        {
            _userGameService = userGameService;
        }

        //GetAll

        [HttpGet]
        public async Task<IActionResult> GetMyGames() {

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var games =await _userGameService.GetMyGames(userId);

            return Ok(games);
        }

        //Add
        [HttpPost("{gameId:guid}")]
        public async Task<IActionResult> AddUserGame(Guid gameId)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _userGameService.AddGameAsync(gameId, userId);
            return Ok("Game Added Succesfully");
        }

        //Remove.
        [HttpDelete("{gameId:guid}")]
        public async Task<IActionResult> RemoveUserGame( Guid gameId )
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _userGameService.RemoveGameFromLibrary(gameId, userId);
            return NoContent();
        }

    }
}
