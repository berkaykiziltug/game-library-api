using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLibrary.Application.Dtos.UserGameDtos
{
    public class UserGameResponseDto
    {
        public Guid GameId { get; set; }
        public string GameTitle { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public List<string> Platforms { get; set; } = new();
        public DateTime AddedAt { get; set; }
    }
}
