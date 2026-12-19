using SdfReader.Services;

namespace SdfReader.Dtos;

internal class DatabaseContextDto
{
    public DatabaseContextDto(PageStorage storage)
    {
        Storage = storage;
        Resolver = new LogicalPageResolver(storage);
        Lobs = new LobReader(storage, Resolver);
    }

    public LobReader Lobs { get; }

    public LogicalPageResolver Resolver { get; }

    public PageStorage Storage { get; }
}
