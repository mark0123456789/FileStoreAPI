using FileStoreAPI.Servicies.InterFaces;

namespace FileStoreAPI.Servicies
{
    public class FileStore : IFileStore
    {
        public Task<object> DownloadAssync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<object> UploadAssync(IFormFile formFile)
        {
            throw new NotImplementedException();
        }
    }
}
