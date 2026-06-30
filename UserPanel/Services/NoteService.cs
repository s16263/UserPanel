using Microsoft.EntityFrameworkCore;
using UserPanel.Data;
using UserPanel.Models;
using UserPanel.ViewModels;

namespace UserPanel.Services;

public class NoteService
{
    private readonly AppDbContext _context;

    public NoteService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserNote>> GetUserNotesAsync(int userId)
    {
        return await _context.UserNotes
            .Where(n => n.AppUserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task AddNoteAsync(int userId, CreateNoteViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Title))
            throw new ArgumentException("Title is required.");

        if (string.IsNullOrWhiteSpace(model.Content))
            throw new ArgumentException("Content is required.");

        _context.UserNotes.Add(new UserNote
        {
            AppUserId = userId,
            Title = model.Title,
            Content = model.Content,
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
    }
}
