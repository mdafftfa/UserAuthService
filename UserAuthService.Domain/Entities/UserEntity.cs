using System.ComponentModel.DataAnnotations;

namespace UserAuthService.Domain.Entities;

public class UserEntity
{

    [Key]
    public long Id { get; set; }

    [Required]
    [MaxLength(10)]
    public string Username { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string Password { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string Email { get; set; } = null!;

    [Required]
    [MaxLength(5)]
    public List<string> Roles { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

}