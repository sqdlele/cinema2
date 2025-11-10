using CinemaApp.Models;
using CinemaApp.Repositories;
using CinemaApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CinemaApp.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ITicketRepository _ticketRepository;
<<<<<<< HEAD
=======
        private readonly IWebHostEnvironment _env;
>>>>>>> d59debc (изменение в header и добавление аватарок)

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
<<<<<<< HEAD
        ITicketRepository ticketRepository)
=======
            ITicketRepository ticketRepository,
            IWebHostEnvironment env)
>>>>>>> d59debc (изменение в header и добавление аватарок)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _ticketRepository = ticketRepository;
<<<<<<< HEAD
=======
            _env = env;
>>>>>>> d59debc (изменение в header и добавление аватарок)
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        return View(model);
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (ModelState.IsValid)
        {
            var result = await _signInManager.PasswordSignInAsync(
                model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return RedirectToLocal(returnUrl);
            }

            ModelState.AddModelError(string.Empty, "Неверный email или пароль");
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        var tickets = await _ticketRepository.GetTicketsByUserIdAsync(user.Id);

        var viewModel = new ProfileViewModel
        {
            User = user,
            Tickets = tickets.ToList()
        };

        return View(viewModel);
    }

    [Authorize]
<<<<<<< HEAD
=======
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadAvatar(IFormFile? avatar)
    {
        if (avatar == null || avatar.Length == 0)
        {
            TempData["ErrorMessage"] = "Выберите файл изображения.";
            return RedirectToAction("Profile");
        }

        if (avatar.Length > 2 * 1024 * 1024)
        {
            TempData["ErrorMessage"] = "Размер файла должен быть не более 2 МБ.";
            return RedirectToAction("Profile");
        }

        var allowed = new[] { "image/jpeg", "image/png", "image/webp", "image/gif" };
        if (!allowed.Contains(avatar.ContentType))
        {
            TempData["ErrorMessage"] = "Допустимые форматы: JPG, PNG, WEBP, GIF.";
            return RedirectToAction("Profile");
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        var uploadsRoot = Path.Combine(_env.WebRootPath, "uploads", "avatars");
        Directory.CreateDirectory(uploadsRoot);

        var ext = Path.GetExtension(avatar.FileName);
        var fileName = $"{user.Id}_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}{ext}";
        var filePath = Path.Combine(uploadsRoot, fileName);

        using (var stream = System.IO.File.Create(filePath))
        {
            await avatar.CopyToAsync(stream);
        }

        // Optional: delete old avatar file if exists and is under our uploads path
        if (!string.IsNullOrEmpty(user.AvatarUrl))
        {
            var oldPath = user.AvatarUrl.Replace('/', Path.DirectorySeparatorChar);
            var absoluteOld = Path.Combine(_env.WebRootPath, oldPath.TrimStart(Path.DirectorySeparatorChar));
            if (absoluteOld.StartsWith(uploadsRoot, StringComparison.OrdinalIgnoreCase) && System.IO.File.Exists(absoluteOld))
            {
                try { System.IO.File.Delete(absoluteOld); } catch { }
            }
        }

        user.AvatarUrl = $"/uploads/avatars/{fileName}".Replace("\\", "/");
        await _userManager.UpdateAsync(user);

        TempData["SuccessMessage"] = "Аватар обновлён.";
        return RedirectToAction("Profile");
    }

    [Authorize]
>>>>>>> d59debc (изменение в header и добавление аватарок)
    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View();
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
        if (result.Succeeded)
        {
            await _signInManager.SignInAsync(user, isPersistent: false);
            ViewBag.SuccessMessage = "Пароль успешно изменен";
            return View();
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }
        return RedirectToAction("Index", "Home");
    }
}

