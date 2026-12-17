namespace GymManagementSystem.Services.Contract
{
    public interface IAttachmentService
    {
        //Upload
        Task<string?> UploadAsync(Stream stream,string fileName, string folderName, CancellationToken cancellationToken = default!);

        //Delete

        //GetFile
    }
}
