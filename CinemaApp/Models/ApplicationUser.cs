using Microsoft.AspNetCore.Identity;

namespace CinemaApp.Models;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
<<<<<<< HEAD
=======
    public string? AvatarUrl { get; set; }
>>>>>>> d59debc (изменение в header и добавление аватарок)
    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}

