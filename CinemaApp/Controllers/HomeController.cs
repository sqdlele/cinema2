<<<<<<< HEAD
﻿using CinemaApp.Repositories;
=======
using CinemaApp.Repositories;
>>>>>>> d59debc (изменение в header и добавление аватарок)
using CinemaApp.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CinemaApp.Controllers;

public class HomeController : Controller
{
    private readonly IMovieRepository _movieRepository;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IMovieRepository movieRepository, ILogger<HomeController> logger)
    {
        _movieRepository = movieRepository;
        _logger = logger;
    }

<<<<<<< HEAD
    public async Task<IActionResult> Index()
    {
        var movies = await _movieRepository.GetActiveMoviesAsync();

        // Преобразуем в MovieViewModel чтобы передать TrailerUrl
        var viewModels = movies.Select(m => new MovieViewModel
        {
            Id = m.Id,
            Title = m.Title,
            Description = m.Description,
            Genre = m.Genre,
            Duration = m.Duration,
            PosterUrl = m.PosterUrl,
            TrailerFileName = m.TrailerFileName, // ← ДОБАВЬТЕ ЭТУ СТРОКУ
            IsActive = m.IsActive
        }).ToList();

        return View(viewModels);
=======
    public async Task<IActionResult> Index(string? q)
    {
        var movies = await _movieRepository.GetActiveMoviesAsync();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var query = q.Trim();
            movies = movies
                .Where(m => (!string.IsNullOrEmpty(m.Title) && m.Title.Contains(query, StringComparison.OrdinalIgnoreCase)) 
                            || (!string.IsNullOrEmpty(m.Genre) && m.Genre.Contains(query, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        ViewData["q"] = q ?? string.Empty;
        return View(movies);
>>>>>>> d59debc (изменение в header и добавление аватарок)
    }

    public IActionResult Privacy()
    {
        return View();
    }
<<<<<<< HEAD
}
=======
}

>>>>>>> d59debc (изменение в header и добавление аватарок)
