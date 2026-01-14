namespace NetaVault.Api.Domain;

public sealed record FileMetadata(
    Guid Id,
    string FileName,
    long Size,
    DateTimeOffset UploadedAt
);