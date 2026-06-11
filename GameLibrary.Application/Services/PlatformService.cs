using GameLibrary.Application.Dtos.PlatformDtos;
using GameLibrary.Application.Interfaces;
using GameLibrary.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLibrary.Application.Services
{
    public class PlatformService : IPlatformService
    {
        private readonly IGenericRepository<Platform> _platformRepository;

        public PlatformService(IGenericRepository<Platform> platformRepository)
        {
            _platformRepository = platformRepository;
        }

        public async Task<PlatformResponseDto> CreateAsync(CreatePlatformDto dto)
        {
            var platform = new Platform
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
            };
            await _platformRepository.AddAsync(platform);
            await _platformRepository.SaveChangesAsync();

            return new PlatformResponseDto
            {
                Id = platform.Id,
                Name = platform.Name
            };
        }

        public async Task DeleteAsync(Guid id)
        {
            var platform = await _platformRepository.GetByIdAsync(id);
            if (platform == null)
                throw new KeyNotFoundException($"Could not find platform with {id}");

            _platformRepository.Delete(platform);

            await _platformRepository.SaveChangesAsync();
        }

        public async Task<List<PlatformResponseDto>> GetAllAsync()
        {
            var platforms = await _platformRepository.GetAllAsync();
            return platforms.Select(p => new PlatformResponseDto
            {
                Id = p.Id,
                Name = p.Name
            }).ToList();
        }

        public async Task<PlatformResponseDto?> GetByIdAsync(Guid id)
        {
            var platform = await _platformRepository.GetByIdAsync(id);
            if (platform == null)
                return null;
            return new PlatformResponseDto
            {
                Id = platform.Id,
                Name = platform.Name
            };
        }

        public async Task<PlatformResponseDto> UpdateAsync(UpdatePlatformDto dto)
        {
            var platform = await _platformRepository.GetByIdAsync(dto.Id);
            if (platform == null)
                throw new KeyNotFoundException($"Platform could not be found {dto.Id}");
            platform.Name = dto.Name;
            _platformRepository.Update(platform);
            await _platformRepository.SaveChangesAsync();

            return new PlatformResponseDto
            {
                Id = platform.Id,
                Name = platform.Name
            };
        }
    }
}
