using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLibrary.Domain.Entities
{
    public class Game
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public ICollection<GamePlatform> GamePlatforms { get; set; } = new List<GamePlatform>();

        public ICollection<UserGame> UserGames { get; set; } = new List<UserGame>();

    }
}
