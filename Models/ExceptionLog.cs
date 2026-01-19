using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ValetaxTest.Models;

public class ExceptionLog
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    public long EventId { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }

    [Required]
    public string ExceptionType { get; set; } = string.Empty;

    [Required]
    public string Message { get; set; } = string.Empty;

    public string? StackTrace { get; set; }

    public string? QueryParameters { get; set; }

    public string? BodyParameters { get; set; }

    [Required]
    [MaxLength(50)]
    public string RequestMethod { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string RequestPath { get; set; } = string.Empty;
}
