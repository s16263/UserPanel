using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserPanel.Services;
using UserPanel.ViewModels;

namespace UserPanel.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly NoteService _noteService;

    public DashboardController(NoteService noteService)
    {
        _noteService = noteService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();
        var notes = await _noteService.GetUserNotesAsync(userId);
        return View(notes);
    }

    public IActionResult CreateNote()
    {
        return View(new CreateNoteViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateNote(CreateNoteViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _noteService.AddNoteAsync(GetCurrentUserId(), model);
        return RedirectToAction(nameof(Index));
    }

    private int GetCurrentUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}
