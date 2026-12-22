namespace MovieReviewer.DTOs
{
    public class MovieDTO
    {
        public string Title { get; set; }
        public decimal IMDB_Rating { get; set; }
        public decimal MovieReviewerRating { get; set; }
        public string Poster { get; set; }
        public string Background { get; set; }
        public string Director { get; set; }
        public int YearOfProduction { get; set; }
        public string TrailerUrl { get; set; }
        public int CountOfReviews { get; set; }
    }
}
