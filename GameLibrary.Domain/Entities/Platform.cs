using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLibrary.Domain.Entities
{
    public class Platform
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<GamePlatform> GamePlatforms { get; set; } = new List<GamePlatform>();
    }
}
