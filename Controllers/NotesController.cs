using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesApi.Data;
using NotesApi.Models;

namespace NotesApi.Controllers;

[ApiController]
[Authorize]
[Route("notes")]
public class NotesController(NotesContext context) : ControllerBase
{
    private int CurrentUserId => int.Parse(
        User.FindFirstValue(JwtRegisteredClaimNames.Sub)!, CultureInfo.InvariantCulture);

    [HttpGet]
    public async Task<ActionResult<List<NoteResponse>>> GetAll()
    {
        var userId = CurrentUserId;
        return await context.Notes
            .Where(note => note.UserId == userId)
            .OrderBy(note => note.Id)
            .Select(note => new NoteResponse(note.Id, note.Content))
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<NoteResponse>> GetById(int id)
    {
        var note = await context.Notes.FindAsync(id);
        if (note is null)
        {
            return NotFound();
        }

        if (note.UserId != CurrentUserId)
        {
            return Forbid();
        }

        return new NoteResponse(note.Id, note.Content);
    }

    [HttpPost]
    public async Task<ActionResult<NoteResponse>> Create(NoteRequest request)
    {
        var note = new Note { Content = request.Content, UserId = CurrentUserId };
        context.Notes.Add(note);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = note.Id }, new NoteResponse(note.Id, note.Content));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, NoteRequest request)
    {
        var userId = CurrentUserId;
        var count = await context.Notes
            .Where(note => note.Id == id && note.UserId == userId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(note => note.Content, request.Content));

        return count == 0 ? await NoteUnavailable(id) : NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = CurrentUserId;
        var count = await context.Notes
            .Where(note => note.Id == id && note.UserId == userId)
            .ExecuteDeleteAsync();

        return count == 0 ? await NoteUnavailable(id) : NoContent();
    }

    private async Task<IActionResult> NoteUnavailable(int id)
    {
        return await context.Notes.AnyAsync(note => note.Id == id) ? Forbid() : NotFound();
    }
}
