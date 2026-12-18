using System.ComponentModel.DataAnnotations;

namespace NotesApi.Models;

public class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";
}

public class NoteRequest
{
    [Required]
    public string Content { get; set; } = "";
}

public record NoteResponse(int Id, string Content);
