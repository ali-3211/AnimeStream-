using AnimeStream.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimeStream.Core.Entities
{
    public class Studio : BaseEntity
    {
        public string Name { get; set; } = null!;

        public ICollection<Anime> Animes { get; set; } = new List<Anime>();
    }
}
