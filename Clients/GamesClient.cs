using System;
using BlazorApp3.empty.Models;

namespace BlazorApp3.empty.Clients;

public class GamesClient
{
    private readonly List<GameSummary> games = [
        
            new() { Id = 1, Name = "Math", Genre = "Learning", Price = 59.99m, ReleaseDate = new DateOnly(2023, 1, 1) },
            new() { Id = 2, Name = "Baseball", Genre = "Sports", Price = 69.99m, ReleaseDate = new DateOnly(2023, 2, 1) },
            new() { Id = 3, Name = "Basketball", Genre = "Sports", Price = 79.99m, ReleaseDate = new DateOnly(2023, 3, 1) }  
    ];

    private readonly Genre[] genres = new GenresClient().GetGenres();

    public GameSummary[] GetGames() => [..games]; // [..games] creates a copy of the games list and returns it as an array since the return type is GameSummary[].

    public void AddGame(GameDetails gameDetails)
    {
        var newId = games.Max(g => g.Id) + 1;
        Genre genre = GetGenreById(gameDetails.GenreId);
        var gameSummary = new GameSummary
        {
            Id = newId,
            Name = gameDetails.Name,
            Genre = genre.Name,
            Price = gameDetails.Price,
            ReleaseDate = gameDetails.ReleaseDate
        };
        games.Add(gameSummary);
    }

    public GameDetails GetGame(int id)
    {
        GameSummary game = GetGameSummaryById(id);

        var genre = genres.Single(genre => String.Equals(genre.Name, game.Genre, StringComparison.OrdinalIgnoreCase));
        return new GameDetails
        {
            Id = game.Id,
            Name = game.Name,
            GenreId = genre.Id.ToString(),
            Price = game.Price,
            ReleaseDate = game.ReleaseDate
        };
    }

    public void UpdateGame(GameDetails updatedGame)
    {
        GameSummary existingGame = GetGameSummaryById(updatedGame.Id);
        Genre genre = GetGenreById(updatedGame.GenreId);

        existingGame.Name = updatedGame.Name;
        existingGame.Genre = genre.Name;
        existingGame.Price = updatedGame.Price;
        existingGame.ReleaseDate = updatedGame.ReleaseDate;
    }

    public void DeleteGame(int id)
    {
        GameSummary game = GetGameSummaryById(id);
        games.Remove(game);
    }

    private GameSummary GetGameSummaryById(int id)
    {
        GameSummary? game = games.Find(game => game.Id == id);
        ArgumentNullException.ThrowIfNull(game);
        return game;
    }

    private Genre GetGenreById(String? id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return genres.Single(genre => genre.Id == int.Parse(id));
    }
}
