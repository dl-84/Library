using SdfReader.Types;

namespace SdfReader.Dtos;

public class SdfErrorDto
{
    public required SdfErrorKind Kind { get; init; }

    public required string Message { get; init; }
}
