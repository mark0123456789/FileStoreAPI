using FileStoreAPI.Models;
using FileStoreAPI.Servicies.InterFaces;

namespace FileStoreAPI.Servicies
{
    public class FileStore : IFileStore
    {
        private readonly FilestoreContext _contetnt;
        private readonly MemoryStream _memoryStream;

        public FileStore(FilestoreContext contetnt, MemoryStream memoryStream)
        {
            _contetnt = contetnt;
            _memoryStream = memoryStream;
        }

        public Task<object> DownloadAssync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<object> UploadAssync(IFormFile formFile)
        {
            try {
                if (formFile != null||formFile.Length !=0)
                {
                    await formFile.CopyToAsync(_memoryStream);
                    var file = new FileStoreAPI.Models.File {
                    Id = Guid.NewGuid(),
                    FileData = _memoryStream.ToArray(),
                    FileName = formFile.FileName,
                    ContetntType = formFile.ContentType,
                    Regtime = DateTime.Now
                    };
                    await _contetnt.Files.AddAsync(file);
                    await _contetnt.SaveChangesAsync();
                    return new {message ="Sikeres Felvétel" };

                }
                return new { message = "Nincs Adat" };
            }
            catch(Exception ex) {
                return new { message = ex };
            }
        }
    }
}
