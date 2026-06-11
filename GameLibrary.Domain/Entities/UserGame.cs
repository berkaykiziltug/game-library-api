using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLibrary.Domain.Entities
{
    public class UserGame
    {
        public Guid UserId { get; set; }
        public AppUser User { get; set; }
        public Guid GameId { get; set; }
        public Game Game { get; set; } = null;
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    }
}
