namespace InterviewTask_CompressString.Models;

public class CompressionResult
{
    public string Text { get; set; } = string.Empty;

    public int OriginalMemorySize { get; set; }

    public int CompressedMemorySize { get; set; }
}