using InterviewTask_CompressString.Models;
using System.Text;

namespace InterviewTask_CompressString.Services;

public class CompressionService : ICompressionService
{
    private const int MaxLength = 10000;

    private readonly IMemorySizeService _memorySizeService;

    public CompressionService(IMemorySizeService memorySizeService)
    {
        _memorySizeService = memorySizeService;
    }

    public CompressionResult Compress(string input, char sepparationSymbol)
    {
        ValidateInput(input);
        ValidateSeparator(sepparationSymbol);

        var result = new StringBuilder(input.Length);
        int i = 0;

        while (i < input.Length)
        {
            char current = input[i];
            int count = 1;

            // Check how many times the current character repeats.
            while (i + count < input.Length && input[i + count] == current)
            {
                count++;
            }

            string encoded = Encode(current, count, sepparationSymbol);

            int originalSize = count;

            if (current == sepparationSymbol)
                originalSize *= 2;

            // Use compression only if the encoded value is shorter.
            if (encoded.Length < originalSize)
            {
                result.Append(encoded);
            }
            else if (current == sepparationSymbol)
            {
                result.Append(current, count * 2);
            }
            else
            {
                result.Append(current, count);
            }

            i += count;
        }

        string compressedText = result.ToString();

        return CreateResult(input, compressedText, compressedText);
    }

    public CompressionResult Decompress(string input, char sepparationSymbol)
    {
        ArgumentNullException.ThrowIfNull(input);
        ValidateSeparator(sepparationSymbol);

        var result = new StringBuilder();
        int i = 0;

        while (i < input.Length)
        {
            if (input[i] != sepparationSymbol)
            {
                result.Append(input[i]);
                i++;
            }
            else
            {
                i++;

                if (i >= input.Length)
                    throw new FormatException("Invalid separator.");

                // Two separators mean that the character is part of the text.
                if (input[i] == sepparationSymbol)
                {
                    result.Append(sepparationSymbol);
                    i++;
                }
                else
                {
                    int count = ReadCount(input, ref i);

                    if (i < input.Length && input[i] == ':')
                        i++;

                    if (i >= input.Length)
                        throw new FormatException("Missing character.");

                    if (count > MaxLength - result.Length)
                        throw new FormatException("Output is too long.");

                    result.Append(input[i], count);
                    i++;
                }
            }

            if (result.Length > MaxLength)
                throw new FormatException("Output is too long.");
        }

        string originalText = result.ToString();

        return CreateResult(originalText, input, originalText);
    }

    private string Encode(char character, int count, char separator)
    {
        // Add ':' to separate digits from the repetition count.
        if (char.IsAsciiDigit(character) || character == ':')
            return $"{separator}{count}:{character}";

        return $"{separator}{count}{character}";
    }

    private int ReadCount(string input, ref int index)
    {
        int start = index;

        while (index < input.Length && char.IsAsciiDigit(input[index]))
        {
            index++;
        }

        var number = input.AsSpan(start, index - start);

        if (!int.TryParse(number, out int count))
            throw new FormatException("Invalid count.");

        if (count <= 0 || count > MaxLength)
            throw new FormatException("Count is out of range.");

        return count;
    }

    private void ValidateInput(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (input.Length > MaxLength)
            throw new ArgumentException("Input cannot exceed 10000 characters.");

        if (input.Any(c => c > 255))
            throw new ArgumentException("Only characters with codes 0-255 are supported.");
    }

    private void ValidateSeparator(char separator)
    {
        if (char.IsAsciiDigit(separator))
            throw new ArgumentException("Separator cannot be a number.");

        if (separator > 255)
            throw new ArgumentException("Separator must be within the 0-255 character range.");
    }

    private CompressionResult CreateResult(
        string originalText,
        string compressedText,
        string output)
    {
        // Calculate the memory size of both strings.
        return new CompressionResult
        {
            Text = output,
            OriginalMemorySize = _memorySizeService.GetStringSize(originalText),
            CompressedMemorySize = _memorySizeService.GetStringSize(compressedText)
        };
    }
}