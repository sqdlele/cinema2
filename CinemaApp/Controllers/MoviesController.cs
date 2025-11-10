using CinemaApp.Repositories;
using CinemaApp.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CinemaApp.Controllers;

public class MoviesController : Controller
{
    private readonly IMovieRepository _movieRepository;
    private readonly ISessionRepository _sessionRepository;

    public MoviesController(
        IMovieRepository movieRepository,
        ISessionRepository sessionRepository)
    {
        _movieRepository = movieRepository;
        _sessionRepository = sessionRepository;
    }

    public async Task<IActionResult> Details(int id)
    {
        var movie = await _movieRepository.GetByIdAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        var sessions = await _sessionRepository.GetSessionsByMovieIdAsync(id);
<<<<<<< HEAD

=======
        
>>>>>>> d59debc (изменение в header и добавление аватарок)
        var viewModel = new MovieViewModel
        {
            Id = movie.Id,
            Title = movie.Title,
            Description = movie.Description,
            Genre = movie.Genre,
            Duration = movie.Duration,
            PosterUrl = movie.PosterUrl,
<<<<<<< HEAD
            TrailerFileName = movie.TrailerFileName,
=======
>>>>>>> d59debc (изменение в header и добавление аватарок)
            IsActive = movie.IsActive,
            Sessions = sessions.Select(s => new SessionViewModel
            {
                Id = s.Id,
                DateTime = s.DateTime,
<<<<<<< HEAD
=======
                Price = s.Price,
>>>>>>> d59debc (изменение в header и добавление аватарок)
                HallName = s.Hall.Name,
                HallId = s.HallId
            }).ToList()
        };

        return View(viewModel);
    }
<<<<<<< HEAD

    [HttpGet]
    public IActionResult GetVideoFiles()
    {
        try
        {
            var videoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "videos");
            var videoFiles = new List<string>();

            if (Directory.Exists(videoPath))
            {
                videoFiles = Directory.GetFiles(videoPath)
                    .Where(f => f.ToLower().EndsWith(".mp4") ||
                               f.ToLower().EndsWith(".webm") ||
                               f.ToLower().EndsWith(".mov"))
                    .Select(Path.GetFileName)
                    .Where(name => name != null)
                    .ToList()!;
            }

            return Json(videoFiles);
        }
        catch (Exception ex)
        {
            return Json(new List<string>());
        }
    }
}
=======
}

>>>>>>> d59debc (изменение в header и добавление аватарок)
