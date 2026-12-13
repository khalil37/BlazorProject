using System;
using BlazorApp3.empty.Models;

namespace BlazorApp3.empty.Clients;

public class GenresClient
{
    private readonly Genre[] genres = [
        new() { Id = 1, Name = "Learning" },
        new() { Id = 2, Name = "Sports" },      
        new() { Id = 3, Name = "Action" },
        new() { Id = 4, Name = "Adventure" },
        new() { Id = 5, Name = "Puzzle" },
        new() { Id = 6, Name = "Strategy" },
        new() { Id = 7, Name = "Racing" }
    ];

    public Genre[] GetGenres() => genres; // [..genres] creates a copy of the genres array and returns it as an array since the return type is Genre[].
}
