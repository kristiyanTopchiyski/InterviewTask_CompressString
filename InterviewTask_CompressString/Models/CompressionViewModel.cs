namespace InterviewTask_CompressString.Models;

using System.ComponentModel.DataAnnotations;

public class CompressionViewModel
{
    public string OriginalText { get; set; } = string.Empty;
    public string CompressedText { get; set; } = string.Empty;
}