using System.Text;

namespace InterviewTask_CompressString.Services;

public class CompressionService : ICompressionService
{
    public string Compress(string input, char sepparationSymbol)
    {
        if (string.IsNullOrEmpty(input))
            return "";

        var result = new StringBuilder();
        int count = 1;

        for (int i = 0; i < input.Length; i++)
        {
            if (i + 1 < input.Length && input[i] == input[i + 1])
            {
                count++;
            }
            else
            {
                if (count > 3)
                {
                    result.Append(sepparationSymbol);
                    result.Append(count);
                    result.Append(input[i]);
                }
                else
                {
                    result.Append(input[i], count);
                }

                count = 1;
            }
        }

        return result.ToString();
    }

    public string Decompress(string input, char sepparationSymbol)
    {
        var result = new StringBuilder();

        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] == sepparationSymbol)
            {
                i++;
                string number = "";

                while (i < input.Length && char.IsDigit(input[i]))
                {
                    number += input[i];
                    i++;
                }

                int count = int.Parse(number);
                result.Append(input[i], count);
            }
            else
            {
                result.Append(input[i]);
            }
        }

        return result.ToString();
    }
}