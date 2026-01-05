using System.ComponentModel.DataAnnotations;

namespace Corex.Configuration.Dto;

public class ChangeUiThemeInput
{
    [Required]
    [StringLength(32)]
    public string Theme { get; set; }
}
