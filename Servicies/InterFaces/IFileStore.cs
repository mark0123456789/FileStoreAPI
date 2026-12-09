namespace FileStoreAPI.Servicies.InterFaces
{
    public interface IFileStore
    {
        Task<object> UploadAssync(IFormFile formFile);
        Task<object> DownloadAssync(Guid id);
    }
}
