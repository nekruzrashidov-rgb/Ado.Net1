using Dapper;
using Domain.Models;
using Infrastructure.Interfaces;
using Npgsql;
namespace Infrastructure;

public class MovieService : IMovieService
{
    const string connectionString = "Host=localhost;Port=5432;Database=Movie;Username=postgres;Password=07806634";
    public NpgsqlConnection connection = new NpgsqlConnection(connectionString);
   
    public void AddMovie(Movie movie)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

    
        if(string.IsNullOrWhiteSpace(movie.Title) || string.IsNullOrWhiteSpace(movie.Director))
        {
            Console.WriteLine("Invalid movie Title, Director cannot be empty.");
            return;
        }
    
    
        const string checkSql = "select * from movies where title = @title";
        var existingMovie = connection.QueryFirstOrDefault<Movie>(checkSql, new { title = movie.Title });
    
    
        if (existingMovie != null)
        {
           Console.WriteLine("A movie with this title already exists.");
           return;
        }
        var sql = "insert into movies (Title, Director, Year) values (@Title, @Director, @Year)";
        connection.Execute(sql, movie);
    }


    public List<Movie> GetAllMovies()
    {
    
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        const string sql = "SELECT * FROM movies";
        return connection.Query<Movie>(sql).ToList();
         
    }


    public Movie GetMovieById(int id)
    {   
        Movie movie = new Movie();
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = "SELECT * FROM movies WHERE id = @id";
        var movies =  connection.QueryFirstOrDefault<Movie>(sql, new { id });
        return movies;
    }


    public void UpdateMovie(Movie movie)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

    
        if(string.IsNullOrWhiteSpace(movie.Title) || string.IsNullOrWhiteSpace(movie.Director))
        {
            Console.WriteLine("Invalid movie Title, Director cannot be empty.");
            return;
        }
    
    
        const string checkSql = "select * from movies where title = @title";
        var existingMovie = connection.QueryFirstOrDefault<Movie>(checkSql, new { title = movie.Title });
    
    
        if (existingMovie != null)
        {
           Console.WriteLine("A movie with this title already exists.");
           return;
        }
        var sql = "update movies SET Title = @Title, Director = @Director, Year = @Year WHERE id = @id";
        connection.Execute(sql, movie);
    }


    public void DeleteMovie(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = "delete from movies where id = @id";
        connection.Execute(sql, new { id });
    }
}
