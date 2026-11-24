namespace UTB.Eshop.Domain.Entities.Interfaces.Storage
{
    public interface IFileStorage
    {
        string FileUpload(IFile fileToStore, string relativeFolderPathTarget);
        bool Delete(string relativePath);
    }
}
