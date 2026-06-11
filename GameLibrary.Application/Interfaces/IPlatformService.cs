using GameLibrary.Application.Dtos.PlatformDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLibrary.Application.Interfaces
{
    public interface IPlatformService
    {
        Task<List<PlatformResponseDto>> GetAllAsync();
        Task<PlatformResponseDto?> GetByIdAsync(Guid id);
        Task<PlatformResponseDto> CreateAsync(CreatePlatformDto dto);
        Task<PlatformResponseDto> UpdateAsync(UpdatePlatformDto dto);
        Task DeleteAsync(Guid id);

    }
}
