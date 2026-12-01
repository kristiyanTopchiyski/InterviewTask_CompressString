using InterviewTask_CompressString.Models;

namespace InterviewTask_CompressString.Services;

public interface ICompressionService
{
    CompressionResult Compress(string input, char sepparationSymbol);

    CompressionResult Decompress(string input, char sepparationSymbol);
}