using GameLibrary.Application.Dtos.GameDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLibrary.Application.Interfaces
{
    public interface IGameService
    {
        Task<List<GameResponseDto>> GetAllAsync();
        Task<GameResponseDto?> GetByIdAsync(Guid id);
        Task<GameResponseDto> UpdateAsync(Guid id, UpdateGameDto dto);
        Task DeleteAsync(Guid id);
        Task<GameResponseDto> CreateAsync(CreateGameDto dto);
        Task AddPlatformToGameAsync(Guid id, Guid platformId);
    }
}
