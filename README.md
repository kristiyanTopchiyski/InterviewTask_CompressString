# String Compression

A simple ASP.NET Core MVC application for lossless string compression and decompression using a custom Run-Length Encoding (RLE) algorithm.

## Features

- String compression and decompression.
- Configurable separation symbol.
- Support for character codes from 0 to 255.
- Maximum input length of 10,000 characters.
- Original and compressed memory size calculation.
- Compression percentage calculation.
- Input validation and error handling.
- Unit tests covering common scenarios and edge cases.

## How It Works

The algorithm replaces consecutive repeating characters with their repetition count and character. Compression is applied when the encoded sequence is shorter than its escaped representation.

Example using `§` as the separator:

| Original | Compressed |
|---|---|
| AAAAAA | §6A |
| AAAAABBBBB | §5A§5B |
| ABCDEF | ABCDEF |
| 111111 | §6:1 |

The algorithm has O(n) time complexity and O(n) space complexity.

## Technologies

- .NET 10
- ASP.NET Core MVC
- C#
- Bootstrap
- Dependency Injection
- xUnit

## Running the Application

```bash
dotnet restore
dotnet run --project InterviewTask_CompressString
```

## Running the Tests

```bash
dotnet test
```

The compression algorithm is implemented from scratch without using external compression libraries.
