
using CinemaApp.Data;
using CinemaApp.Models;
using CinemaApp.Repositories;
using CinemaApp.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 3;
    options.SignIn.RequireConfirmedEmail = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Register repositories
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IHallRepository, HallRepository>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<ITicketRepository, TicketRepository>();
builder.Services.AddScoped<ISeatRepository, SeatRepository>();

// Register services
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<ISeatService, SeatService>();

// Register hosted service for cleaning expired reservations
builder.Services.AddHostedService<ReservationCleanupService>();

// Configure cookie settings
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();



        // Try to add AvatarUrl column to AspNetUsers if it doesn't exist (SQLite, no migrations flow)
        try
        {
            await context.Database.ExecuteSqlRawAsync("ALTER TABLE AspNetUsers ADD COLUMN AvatarUrl TEXT NULL;");
        }
        catch
        {
            // Ignore if column already exists
        }

        
        // Seed initial data
        await SeedData.Initialize(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}


// Добавьте этот код в Program.cs перед app.Run()
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    try
    {
        // Пытаемся изменить колонку TrailerUrl на TrailerFileName
        db.Database.ExecuteSqlRaw(@"
            PRAGMA foreign_keys=off;
            
            -- Создаем временную таблицу
            CREATE TEMPORARY TABLE temp_movies AS 
            SELECT 
                Id, Title, Description, Genre, Duration, 
                PosterUrl, 
                CASE 
                    WHEN TrailerUrl LIKE '%.mp4' OR TrailerUrl LIKE '%.webm' OR TrailerUrl LIKE '%.mov' 
                    THEN TrailerUrl 
                    ELSE NULL 
                END as TrailerFileName,
                IsActive, CreatedAt
            FROM Movies;
            
            -- Удаляем старую таблицу
            DROP TABLE Movies;
            
            -- Создаем новую таблицу с правильной структурой
            CREATE TABLE Movies (
                Id INTEGER NOT NULL CONSTRAINT PK_Movies PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Description TEXT NOT NULL,
                Genre TEXT NOT NULL,
                Duration INTEGER NOT NULL,
                PosterUrl TEXT NULL,
                TrailerFileName TEXT NULL,
                IsActive INTEGER NOT NULL,
                CreatedAt TEXT NOT NULL
            );
            
            -- Копируем данные обратно
            INSERT INTO Movies (Id, Title, Description, Genre, Duration, PosterUrl, TrailerFileName, IsActive, CreatedAt)
            SELECT Id, Title, Description, Genre, Duration, PosterUrl, TrailerFileName, IsActive, CreatedAt 
            FROM temp_movies;
            
            -- Удаляем временную таблицу
            DROP TABLE temp_movies;
            
            PRAGMA foreign_keys=on;
        ");

        Console.WriteLine(" Колонка TrailerFileName успешно создана в таблице Movies");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"ℹ Колонка уже существует или ошибка: {ex.Message}");
    }
}

app.Run();

