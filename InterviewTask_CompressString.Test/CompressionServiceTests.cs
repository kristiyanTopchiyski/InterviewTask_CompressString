using InterviewTask_CompressString.Services;
using Xunit;

namespace InterviewTask_CompressString.Tests;

public class CompressionServiceTests
{
    private readonly CompressionService _service;
    private readonly IMemorySizeService _memorySizeService;

    private const char Separator = '§';

    public CompressionServiceTests()
    {
        _memorySizeService = new MemorySizeService();
        _service = new CompressionService(_memorySizeService);
    }

    [Theory]
    [InlineData("AAAAAA", "§6A")]
    [InlineData("ABCDEF", "ABCDEF")]
    [InlineData("AAA", "AAA")]
    [InlineData("AAAAABBBBB", "§5A§5B")]
    [InlineData("111111", "§6:1")]
    [InlineData("::::::", "§6::")]
    [InlineData("ABC§DEF", "ABC§§DEF")]
    [InlineData("§§§§§§", "§6§")]
    [InlineData("", "")]
    public void Compress_ReturnsExpectedResult(
        string input, string expected)
    {
        var result = _service.Compress(input, Separator);

        Assert.Equal(expected, result.Text);
    }

    [Theory]
    [InlineData("§6A", "AAAAAA")]
    [InlineData("ABCDEF", "ABCDEF")]
    [InlineData("§5A§5B", "AAAAABBBBB")]
    [InlineData("§6:1", "111111")]
    [InlineData("§6::", "::::::")]
    [InlineData("ABC§§DEF", "ABC§DEF")]
    [InlineData("", "")]
    public void Decompress_ReturnsExpectedResult(
        string input, string expected)
    {
        var result = _service.Decompress(input, Separator);

        Assert.Equal(expected, result.Text);
    }

    [Theory]
    [InlineData("AAAAABBBBCCCC123")]
    [InlineData("ABC123##AAAAAAxyz")]
    [InlineData("1111111111")]
    [InlineData("ABC§DEF§§§§")]
    [InlineData(":::::::")]
    [InlineData("Hello World!")]
    [InlineData("")]
    [InlineData("\0\t\r\n\u00FF")]
    public void CompressAndDecompress_ReturnsOriginalText(string input)
    {
        var compressed = _service.Compress(input, Separator);
        var decompressed = _service.Decompress(compressed.Text, Separator);

        Assert.Equal(input, decompressed.Text);
    }

    [Fact]
    public void Compress_HandlesMaximumInputLength()
    {
        string input = new string('A', 10000);

        var compressed = _service.Compress(input, Separator);
        var decompressed = _service.Decompress(compressed.Text, Separator);

        Assert.True(compressed.Text.Length < input.Length);
        Assert.Equal(input, decompressed.Text);
    }

    [Fact]
    public void Compress_ThrowsWhenInputIsTooLong()
    {
        string input = new string('A', 10001);

        Assert.Throws<ArgumentException>(() =>
            _service.Compress(input, Separator));
    }

    [Fact]
    public void Compress_ThrowsForUnsupportedCharacters()
    {
        Assert.Throws<ArgumentException>(() =>
            _service.Compress("Здравей", Separator));
    }

    [Theory]
    [InlineData("§")]
    [InlineData("§ABC")]
    [InlineData("§0A")]
    [InlineData("§10001A")]
    [InlineData("§10")]
    [InlineData("§6000A§6000B")]
    public void Decompress_ThrowsForInvalidInput(string input)
    {
        Assert.Throws<FormatException>(() =>
            _service.Decompress(input, Separator));
    }

    [Theory]
    [InlineData('#')]
    [InlineData('~')]
    [InlineData('$')]
    [InlineData(':')]
    public void Compression_WorksWithDifferentSeparators(char separator)
    {
        string input = "AAAAAA111111" + separator + "BBBBBB";

        var compressed = _service.Compress(input, separator);
        var decompressed = _service.Decompress(compressed.Text, separator);

        Assert.Equal(input, decompressed.Text);
    }

    [Fact]
    public void Compress_ThrowsWhenSeparatorIsDigit()
    {
        Assert.Throws<ArgumentException>(() =>
            _service.Compress("AAAAAA", '1'));
    }

    [Fact]
    public void Compression_HandlesAllSupportedCharacters()
    {
        string input = new string(
            Enumerable.Range(0, 256)
                .Select(x => (char)x)
                .ToArray());

        var compressed = _service.Compress(input, Separator);
        var decompressed = _service.Decompress(compressed.Text, Separator);

        Assert.Equal(input, decompressed.Text);
    }

    [Fact]
    public void Compress_ReturnsCorrectMemorySizes()
    {
        string input = new string('A', 100);

        var result = _service.Compress(input, Separator);

        int expectedOriginalSize = _memorySizeService.GetStringSize(input);
        int expectedCompressedSize = _memorySizeService.GetStringSize(result.Text);

        Assert.Equal(expectedOriginalSize, result.OriginalMemorySize);
        Assert.Equal(expectedCompressedSize, result.CompressedMemorySize);
    }

    [Fact]
    public void Compress_ReducesMemorySize()
    {
        string input = new string('A', 1000);

        var result = _service.Compress(input, Separator);

        Assert.True(result.CompressedMemorySize < result.OriginalMemorySize);
    }

    [Fact]
    public void Decompress_ReturnsCorrectMemorySizes()
    {
        string input = new string('A', 100);

        var compressed = _service.Compress(input, Separator);
        var decompressed = _service.Decompress(compressed.Text, Separator);

        Assert.Equal(compressed.OriginalMemorySize,
            decompressed.OriginalMemorySize);

        Assert.Equal(compressed.CompressedMemorySize,
            decompressed.CompressedMemorySize);
    }

    [Fact]
    public void Compress_ThrowsWhenInputIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _service.Compress(null!, Separator));
    }

    [Fact]
    public void Decompress_ThrowsWhenInputIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _service.Decompress(null!, Separator));
    }

    [Fact]
    public void Compress_ThrowsForUnsupportedSeparator()
    {
        Assert.Throws<ArgumentException>(() =>
            _service.Compress("AAAAAA", 'Ж'));
    }
}