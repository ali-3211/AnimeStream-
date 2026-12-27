using AnimeStream.Core.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimeStream.Core.Entities
{
    public class Genre : BaseEntity
    {
        public string Name { get; set; } = null!;

        public ICollection<AnimeGenre> AnimeGenres { get; set; } = new List<AnimeGenre>();
    }
}
