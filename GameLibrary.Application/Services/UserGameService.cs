using GameLibrary.Application.Dtos.UserGameDtos;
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
    public class UserGameService : IUserGameService
    {
        private readonly IGenericRepository<UserGame> _userGameRepository;
        private readonly IGenericRepository<Game> _gameRepository;
        public UserGameService(IGenericRepository<UserGame> userGameRepository, IGenericRepository<Game> gameRepository)
        {
            _userGameRepository = userGameRepository;
            _gameRepository = gameRepository;
        }

        public async Task AddGameAsync(Guid gameId, Guid userId)
        {
            var game = await _gameRepository.GetByIdAsync(gameId);
            if (game == null)
            {
                throw new KeyNotFoundException("Game does not exist");
            }
            var existing = await _userGameRepository.GetAllAsync(q => q.Where(x => x.UserId == userId && x.GameId == gameId));
            if (existing.Any())
            {
                throw new InvalidOperationException("Game already in your library");
            }
            var newUserGame = new UserGame
            {
                UserId = userId,
                GameId = gameId,
            };
            await _userGameRepository.AddAsync(newUserGame);
            await _userGameRepository.SaveChangesAsync();
        }

        public async Task<List<UserGameResponseDto>> GetMyGames(Guid userId)
        {
            var userGames = await _userGameRepository.GetAllAsync(p=>p.Where(x=>x.UserId == userId).Include(x=> x.Game).ThenInclude(y=>y.GamePlatforms).ThenInclude(j=> j.Platform));
            
            return userGames.Select(x => new UserGameResponseDto
            {
                GameId = x.GameId,
                GameTitle = x.Game.Title,
                Genre = x.Game.Genre,
                Platforms = x.Game.GamePlatforms.Select(x => x.Platform.Name).ToList(),
                AddedAt = x.AddedAt

            }).ToList();
        }

        public async Task RemoveGameFromLibrary(Guid gameId, Guid userId)
        {
            var games = await _userGameRepository.GetAllAsync(p => p.Where(x => x.UserId == userId && x.GameId == gameId));
            if (!games.Any())
            {
                throw new KeyNotFoundException("Game you're trying to remove is not present in your library");
            }
            //UserGame matchedGame= new();
            //foreach (var game in games)
            //{
            //    if(game.GameId == gameId && game.UserId == userId)
            //    {
            //        matchedGame = game;
            //        break;
            //    }
            var userGame = games.First();
            _userGameRepository.Delete(userGame);
            await _userGameRepository.SaveChangesAsync();
        }
    }
}
