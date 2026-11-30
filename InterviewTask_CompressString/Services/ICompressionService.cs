namespace InterviewTask_CompressString.Services
{
    public interface ICompressionService
    {
        string Compress(string input, char sepparationSymbol);

        string Decompress(string input, char sepparationSymbol);
    }
}
