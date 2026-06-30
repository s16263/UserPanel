using System.ComponentModel.DataAnnotations;

namespace UserPanel.ViewModels;

public class CreateNoteViewModel
{
    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;
}
