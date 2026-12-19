using SdfReader.Enums;

namespace SdfReader.Dtos;

public class SdfErrorDto
{
    public required SdfErrorType Kind { get; init; }

    public required string Message { get; init; }
}
