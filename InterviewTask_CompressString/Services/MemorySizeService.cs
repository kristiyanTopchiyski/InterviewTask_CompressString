namespace InterviewTask_CompressString.Services;

public class MemorySizeService : IMemorySizeService
{
    public int GetStringSize(string? text)
    {
        if (text == null)
            return 0;

        int characterSize = text.Length * sizeof(char);

        // Formula for calculating memory size.
        int totalSize = 22 + characterSize;

        // Round up to the next multiple of 8 ас.
        return (totalSize + 7) / 8 * 8;
    }
}