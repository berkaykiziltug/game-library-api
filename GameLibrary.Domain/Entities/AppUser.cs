using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLibrary.Domain.Entities
{
    public class AppUser : IdentityUser<Guid>
    {
        public ICollection<UserGame> UserGames { get; set; } = new List<UserGame>();
    }
}
