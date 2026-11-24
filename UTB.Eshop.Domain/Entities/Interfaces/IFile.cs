namespace UTB.Eshop.Domain.Entities.Interfaces
{
    public interface IFile
    {
        string ContentType { get; }
        long Length { get; }
        string Name { get; }
        string FileName { get; }

        Stream OpenReadStream();

        void CopyTo(Stream target);

        Task CopyToAsync(Stream target, CancellationToken cancellationToken = default(CancellationToken));
    }
}
