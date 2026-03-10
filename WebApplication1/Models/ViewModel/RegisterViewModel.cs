using System.ComponentModel.DataAnnotations;



namespace WebApplication1.ViewModels;

public class RegisterViewModel
{
    [Required]
    [Display(Name = "Nombre completo")]
    public string Nombre { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Required]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Las contraseñas no coinciden")]
    [Display(Name = "Confirmar contraseña")]
    public string ConfirmPassword { get; set; }

    [Required]
    [Display(Name = "Rol")]
    public string Rol { get; set; } // Admin, Empresario, Trabajador
}