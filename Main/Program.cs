
using Infrastructure;
using Domain.Models;

class Program
{
    static void Main()
    {
        var movieService = new MovieService();


        // var newMovie = new Movie
        // {
        //     Title = "Avicena",
        //     Director = "Abuali Ibn Sina",
        //     Year = 860
        // };

        // movieService.AddMovie(newMovie);


        // var movies = movieService.GetAllMovies();
        // Console.WriteLine("All Movies:");

        // foreach (var movie in movies)
        // {
        //     Console.WriteLine($"{movie.Id} | {movie.Title} | {movie.Director} | {movie.Year}");
        // }



        // var movieById = movieService.GetMovieById(1);
        // if (movieById != null)
        // {
        //     Console.WriteLine($"\nFound: {movieById.Title}");
        // }


        // var updatedMovie = new Movie
        // {
        //     Id = 1,
        //     Title = "Inception Updated",
        //     Director = "Christopher Nolan",
        //     Year = 2010
        // };

        // movieService.UpdateMovie(updatedMovie);


        //     movieService.DeleteMovie(2);
        //     Console.WriteLine("\nDone.");
    }
}
 