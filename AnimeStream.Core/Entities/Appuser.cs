using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimeStream.Core.Entities
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = null!;
        public string? AvatarUrl { get; set; }

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
