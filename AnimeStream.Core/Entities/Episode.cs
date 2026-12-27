using AnimeStream.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimeStream.Core.Entities
{
    public class Episode : BaseEntity
    {
        public int EpisodeNumber { get; set; }
        public string Title { get; set; } = null!;
        public string VideoUrl { get; set; } = null!;
        public string? ThumbnailUrl { get; set; }
        public int DurationMinutes { get; set; }
        
        public int SeasonId { get; set; }
        public Season Season { get; set; } = null!;
    }

}
