using System.ComponentModel.DataAnnotations;
namespace PustokMvcApp.ViewModels;
public sealed class RegisterVm
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, StringLength(100, MinimumLength = 3)] public string UserName { get; set; } = "";
    [Required, DataType(DataType.Password), MinLength(8)] public string Password { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(Password))] public string ConfirmPassword { get; set; } = "";
}
public sealed class LoginVm
{
    [Required] public string UserNameOrEmail { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}
public sealed class CommentVm
{
    [Required, StringLength(2000, MinimumLength = 2)] public string Content { get; set; } = "";
    public Guid BookId { get; set; }
}
