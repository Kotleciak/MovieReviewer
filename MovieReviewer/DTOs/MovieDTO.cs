namespace MovieReviewer.DTOs
{
    public class MovieDTO
    {
        public string Title { get; set; }
        public decimal IMDB_Rating { get; set; }
        public decimal MovieReviewerRating { get; set; }
        public int Poster { get; set; } // Do poprawy
        public int Background { get; set; } // Do poprawy
        public string Director { get; set; }
        public int YearOfProduction { get; set; }
        public string TrailerUrl { get; set; }
        public int CountOfReviews { get; set; }
    }
}
