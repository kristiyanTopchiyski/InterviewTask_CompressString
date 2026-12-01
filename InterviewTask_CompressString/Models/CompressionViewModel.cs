using System.ComponentModel.DataAnnotations;

namespace InterviewTask_CompressString.Models;

public class CompressionViewModel
{
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string OriginalText { get; set; } = string.Empty;

    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string CompressedText { get; set; } = string.Empty;

    public char SepparationSymbol { get; set; } = '§';

    public string? Error { get; set; }

    public int OriginalSize => OriginalText?.Length ?? 0;

    public int CompressedSize => CompressedText?.Length ?? 0;

    public int OriginalMemorySize { get; set; }

    public int CompressedMemorySize { get; set; }

    public double CompressionPercentage
    {
        get
        {
            if (OriginalSize == 0)
                return 0;

            double difference = OriginalSize - CompressedSize;

            return difference / OriginalSize * 100;
        }
    }
}