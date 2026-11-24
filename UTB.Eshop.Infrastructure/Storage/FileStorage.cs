using UTB.Eshop.Domain.Entities.Interfaces;
using UTB.Eshop.Domain.Entities.Interfaces.Storage;

namespace UTB.Eshop.Infrastructure.Storage
{
    public class FileStorage : IFileStorage
    {
        public string RootPath { get; }

        public FileStorage(string rootPath)
        {
            RootPath = rootPath;
        }


        public string FileUpload(IFile fileToStore, string relativeFolderPathTarget)
        {
            string filePathOutput = String.Empty;

            var fileName = Path.GetFileNameWithoutExtension(fileToStore.FileName);
            var fileExtension = Path.GetExtension(fileToStore.FileName);
            //var fileNameGenerated = Path.GetRandomFileName(); //use this for random generated filename

            var fileRelative = Path.Combine(relativeFolderPathTarget, fileName + fileExtension);
            var filePath = Path.Combine(RootPath, fileRelative);

            Directory.CreateDirectory(Path.Combine(RootPath, relativeFolderPathTarget));
            using (Stream stream = new FileStream(filePath, FileMode.Create))
            {
                fileToStore.CopyTo(stream);
            }

            filePathOutput = Path.DirectorySeparatorChar + fileRelative;

            return filePathOutput;
        }

        public bool Delete(string relativePath)
        {
            if (String.IsNullOrEmpty(relativePath) == false)
            {
                var path = Path.Join(RootPath, relativePath);
                if (File.Exists(path))
                {
                    File.Delete(path);
                    return true;
                }
            }
            return false;
        }
    }
}
