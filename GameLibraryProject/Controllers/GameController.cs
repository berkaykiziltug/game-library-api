using FluentValidation;
using GameLibrary.Application.Dtos.GameDtos;
using GameLibrary.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameLibraryProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GameController : ControllerBase
    {
        private readonly IGameService _gameService;
        private readonly IValidator<CreateGameDto> _createGameValidator;
        private readonly IValidator<UpdateGameDto> _updateGameValidator;
        public GameController(IGameService gameService, IValidator<CreateGameDto> createGameValidator, IValidator<UpdateGameDto> updateGameValidator)
        {
            _gameService = gameService;
            _createGameValidator = createGameValidator;
            _updateGameValidator = updateGameValidator;
        }
        [HttpPost("{id:guid}/platforms/{platformId:guid}")]
        public async Task<IActionResult> AddPlatform(Guid id, Guid platformId)
        {
            await _gameService.AddPlatformToGameAsync(id, platformId);
            return Ok("Platform added succesfully");
        }

        [HttpGet]
        public async Task<IActionResult> GetAllGames()
        {
            var games = await _gameService.GetAllAsync();
            return Ok(games);
        }

        [HttpPost]
        public async Task<IActionResult> CreateGame([FromBody] CreateGameDto dto)
        {
            var result = _createGameValidator.Validate(dto);
            if (!result.IsValid)
            {
                return BadRequest(result.Errors.Select(x => x.ErrorMessage));
            }
            var createdGame = await _gameService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdGame.Id, }, createdGame);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var game = await _gameService.GetByIdAsync(id);
            if(game== null)
            {
                return NotFound("Could not find the game with given id");
            }
            return Ok(game);

        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteGame(Guid id)
        {
            await _gameService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateGame(Guid id, [FromBody]UpdateGameDto dto)
        {
            var result =  _updateGameValidator.Validate(dto);
            if (!result.IsValid) {
                return BadRequest(result.Errors.Select(x => x.ErrorMessage));
            }

            var responseDto = await _gameService.UpdateAsync(id, dto);
            return Ok(responseDto);
        }
    }
}
