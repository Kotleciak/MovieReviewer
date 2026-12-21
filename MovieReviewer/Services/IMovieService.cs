using MovieReviewer.ViewModels;

namespace MovieReviewer.Services
{
    public interface IMovieService
    {
        MovieAndComments GetMovie(string title);
    }
}
