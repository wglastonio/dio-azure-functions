using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsunami.fnPostDatabase
{
    internal class MovieRequest
    {
        public int Id { get {return Guid.NewGuid().GetHashCode();} }
        public required string Title { get; set; }
        public required string Director { get; set; }
        public required int ReleaseYear { get; set; }
        public required string Thumbnail { get; set; }
    }
}