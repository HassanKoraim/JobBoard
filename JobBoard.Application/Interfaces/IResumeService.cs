using JobBoard.Application.DTOs.Resume;

namespace JobBoard.Application.Interfaces;

public interface IResumeService
{
    Task<ResumeResponse> UploadAndExtractAsync(
        Guid UserId,
        Stream fileStream,
        string originalFileName,
        long fileSize);
    Task<IEnumerable<ResumeResponse>> GetMyResumesAsync(Guid userId);
}