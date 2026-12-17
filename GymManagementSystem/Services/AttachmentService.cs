using GymManagementSystem.Services.Contract;

namespace GymManagementSystem.Services
{
    public class AttachmentService : IAttachmentService
    {
        const long MaxFileSize = 5 * 1024 * 1024;
        static readonly string[] AllowedExtentions = [".jpeg", ".png", ".jpg"];
        private readonly ILogger<AttachmentService> _logger;
        private readonly IWebHostEnvironment _env;

        public AttachmentService(ILogger<AttachmentService> logger,IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }
        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken cancellationToken = default)
        {
            //1
            if(fileStream is null || !fileStream.CanRead)
                return null;

            //2
            if(fileStream.Length > MaxFileSize)
            {
                _logger.LogWarning("File is too large.");
                return null;
            }

            //3
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !AllowedExtentions.Contains(extension))
            {
                _logger.LogWarning("Wrong Extenstion!!!\nPhoto extenstions must be .jpeg, .jpg, .png");
                return null;
            }

            //4
            var folderFullPath = Path.Combine(_env.ContentRootPath, folderName);
            Directory.CreateDirectory(folderFullPath);

            //5
            var storedFileName = $"{Guid.NewGuid()}{extension}";

            //6
            var filePath = Path.Combine(folderFullPath, storedFileName);

            try
            {
                await using var fs = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                //File Mode: determine how file physically opened or created
                //1)Create new: Create new File throw ex if already exist
                //2)Create : Create new file if not exist , Override existed filepath
                //3)open:Open existing file ,throw ex if not exist
                //4) openOrCreate:Open existing file, If not exist will Create it then open
                //5)Truncate : open exisiting file ,clear content of this bytes Length =0
                //6)Append :Open exisitng file , Append bytes at end of the file

                //FileAccess: our app access to this file
                //1)Read :Allow reading bytes from file only
                //2) write :Allow writing to file only
                //3)ReadWrite :Allow Reading and writing

                //FileShare :Control Other Processes access to this file [external Threads or apps]
                //None : Prevent any other process except main proccess to do anything with file
                //Read : Allow other proccesses to read from file
                //ite : Allow other proccesses to write into file

                await fileStream.CopyToAsync(fs, cancellationToken);

                return storedFileName;

            }catch (Exception ex)
            {
                _logger.LogError($"Failed to upload file: {storedFileName}");
                return null;
            }
        }
    }
}
