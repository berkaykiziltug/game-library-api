using GameLibrary.Application.Dtos.GameDtos;
using GameLibrary.Application.Interfaces;
using GameLibrary.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLibrary.Application.Services
{
    public class GameService : IGameService
    {

        private readonly IGenericRepository<Game> _gameRepository;
        private readonly IGenericRepository<Platform> _platformRepository;
        private readonly IGenericRepository<GamePlatform> _gamePlatformRepository;
        public GameService(IGenericRepository<Game> gameRepository, IGenericRepository<Platform> platformRepository, IGenericRepository<GamePlatform> gamePlatformRepository)
        {
            _gameRepository = gameRepository;
            _platformRepository = platformRepository;
            _gamePlatformRepository = gamePlatformRepository;
        }


        public async Task AddPlatformToGameAsync(Guid id, Guid platformId)
        {
            var game = await _gameRepository.GetByIdAsync(id);
            if(game == null)
            {
                throw new KeyNotFoundException("Could not find the game");
            }
            var platform = await _platformRepository.GetByIdAsync(platformId);
            if (platform == null)
            {
                throw new KeyNotFoundException("Could not find platform");
            }
            GamePlatform gamePlatform = new GamePlatform
            {
                GameId = id,
                PlatformId = platformId,
            };
            await _gamePlatformRepository.AddAsync(gamePlatform);
            await _gamePlatformRepository.SaveChangesAsync();
        }

        public async Task<GameResponseDto> CreateAsync(CreateGameDto dto)
        {
            var addedGame = new Game
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Genre = dto.Genre
            };
            await _gameRepository.AddAsync(addedGame);
            await _gameRepository.SaveChangesAsync();
            return new GameResponseDto
            {
                Id = addedGame.Id,
                Title = dto.Title,
                Genre = dto.Genre,
            };
        }

        public async Task DeleteAsync(Guid id)
        {
            var gameToDelete = await _gameRepository.GetByIdAsync(id);
            if(gameToDelete == null)
            {
                throw new KeyNotFoundException("Game you are trying to delete does not exist");
            };
           _gameRepository.Delete(gameToDelete);
           await _gameRepository.SaveChangesAsync();
        }

        public async Task<List<GameResponseDto>> GetAllAsync()
        {
            var games = await _gameRepository.GetAllAsync(q=>q.Include(x=> x.GamePlatforms).ThenInclude(x => x.Platform));
            
            return games.Select(game => new GameResponseDto
            {
                Id = game.Id,
                Title = game.Title,
                Genre = game.Genre,
                Platforms = game.GamePlatforms.Select(x => x.Platform.Name).ToList()
            }).ToList();
        }

        public async Task<GameResponseDto?> GetByIdAsync(Guid id)
        {
            var game = await _gameRepository.GetByIdAsync(id, q => q.Include(x => x.GamePlatforms).ThenInclude(x=>x.Platform));
            if(game == null)
            {
                return null;
            }

            GameResponseDto response = new GameResponseDto
            {
                Id = game.Id,
                Title = game.Title,
                Genre = game.Genre,
                Platforms = game.GamePlatforms.Select(x=> x.Platform.Name).ToList()
            };
            return response;

        }

        public async Task<GameResponseDto> UpdateAsync(Guid id, UpdateGameDto dto)
        {
            var game = await _gameRepository.GetByIdAsync(id);
            if(game == null)
            {
                throw new KeyNotFoundException("Game with the given id does not exist");
            }
            game.Title = dto.Title;
            game.Genre = dto.Genre;
            _gameRepository.Update(game);
            await _gameRepository.SaveChangesAsync();
            return new GameResponseDto
            {
                Id =game.Id,
                Title = game.Title,
                Genre = game.Genre,
            };
        }
    }
}
