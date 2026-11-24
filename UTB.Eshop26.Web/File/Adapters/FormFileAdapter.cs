using UTB.Eshop.Domain.Entities.Interfaces;

namespace UTB.Eshop26.Web.File.Adapters
{
    public sealed class FormFileAdapter : IFile
    {
        private readonly IFormFile _formFile;

        public FormFileAdapter(IFormFile formFile)
        {
            _formFile = formFile;
        }

        public string ContentType => _formFile.ContentType;
        public long Length => _formFile.Length;
        public string Name => _formFile.Name;
        public string FileName => _formFile.FileName;

        public Stream OpenReadStream()
            => _formFile.OpenReadStream();

        public void CopyTo(Stream target)
            => _formFile.CopyTo(target);

        public Task CopyToAsync(Stream target, CancellationToken cancellationToken = default)
            => _formFile.CopyToAsync(target, cancellationToken);
    }
}
