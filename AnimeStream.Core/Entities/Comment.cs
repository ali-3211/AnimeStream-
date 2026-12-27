using AnimeStream.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimeStream.Core.Entities
{
    public class Comment : BaseEntity
    {
        public string Content { get; set; } = null!;

        public int AnimeId { get; set; }
        public Anime Anime { get; set; } = null!;

        public string AppUserId { get; set; } = null!;
        public AppUser AppUser { get; set; } = null!;
    }
}
