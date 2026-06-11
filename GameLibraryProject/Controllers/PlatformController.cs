using FluentValidation;
using GameLibrary.Application.Dtos.PlatformDtos;
using GameLibrary.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GameLibraryProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PlatformController : ControllerBase
    {
        private readonly IPlatformService _platformService;
        private readonly IValidator<CreatePlatformDto> _createValidator;
        private readonly IValidator<UpdatePlatformDto> _updateValidator;
        public PlatformController(IPlatformService platformService, IValidator<CreatePlatformDto> createValidator, IValidator<UpdatePlatformDto> updateValidator)
        {
            _platformService = platformService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var platform = await _platformService.GetByIdAsync(id);
            if (platform == null)
                return NotFound($"Could not found platform with {id}");

            return Ok(platform);
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllPlatforms()
        {
            var platforms  = await _platformService.GetAllAsync();
            return Ok(platforms);
        }
        

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePlatformDto dto)
        {
            var validationResult = await _createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));
            }

            var result = await _platformService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }


        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdatePlatformDto dto)
        {
            var validationResult = await _updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));
            }
            var result = await _platformService.UpdateAsync(dto);

            return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _platformService.DeleteAsync(id);
            return NoContent();
        }

    }
}
