namespace InterviewTask_CompressString.Models;

public class CompressionViewModel
{
    public string OriginalText { get; set; } = string.Empty;

    public string CompressedText { get; set; } = string.Empty;

    public char SepparationSymbol { get; set; } = '§';
}