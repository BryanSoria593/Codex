using System.ComponentModel.DataAnnotations;

namespace Corex.Users.Dto;

public class ChangeUserLanguageDto
{
    [Required]
    public string LanguageName { get; set; }
}