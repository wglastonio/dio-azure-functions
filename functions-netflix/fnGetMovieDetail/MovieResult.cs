using System;

namespace FunctionsNetflix
{
    public class MovieResult
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Genre { get; set; }
        public DateTime ReleaseDate { get; set; }
        public double Rating { get; set; }
        public string Director { get; set; }
        public string[] Cast { get; set; }
    }
}