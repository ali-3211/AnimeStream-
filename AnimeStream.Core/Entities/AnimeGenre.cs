using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimeStream.Core.Entities
{
    public class AnimeGenre
    {
        public int AnimeId { get; set; }
        public Anime Anime { get; set; } = null!;

        public int GenreId { get; set; }
        public Genre Genre { get; set; } = null!;
    }
}
