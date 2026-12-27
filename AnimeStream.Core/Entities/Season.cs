using AnimeStream.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimeStream.Core.Entities
{
    public class Season : BaseEntity
    {
        public int SeasonNumber { get; set; }
        public string? Title { get; set; } 

        public int AnimeId { get; set; }
        public Anime Anime { get; set; } = null!;

        public ICollection<Episode> Episodes { get; set; } = new List<Episode>();
    }
}
