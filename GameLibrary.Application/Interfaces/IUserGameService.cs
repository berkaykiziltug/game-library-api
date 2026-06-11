using GameLibrary.Application.Dtos.GameDtos;
using GameLibrary.Application.Dtos.UserGameDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLibrary.Application.Interfaces
{
    public interface IUserGameService
    {
        public Task AddGameAsync(Guid gameId,Guid userId);
        public Task<List<UserGameResponseDto>> GetMyGames(Guid userId);
        public Task RemoveGameFromLibrary(Guid gameId, Guid userId);
    }
}
