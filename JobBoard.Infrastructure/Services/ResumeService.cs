using AutoMapper;
using DocumentFormat.OpenXml.Office.Word;
using JobBoard.Application.DTOs.Resume;
using JobBoard.Application.Interfaces;
using JobBoard.Domain.Entities;
using JobBoard.Infrastructure.Persistence;

namespace JobBoard.Infrastructure.Services;

public class ResumeService : IResumeService
{
    private readonly ApplicationDbContext _context;
    private static readonly string[] AllowedExtensions = [".pdf"]; 
    private const long MaxFileSize = 5 * 1024 * 1024;
    private readonly IMapper _mapper;
    public ResumeService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    public async Task<ResumeResponse> UploadAndExtractAsync(Guid UserId, Stream fileStream, string originalFileName, long fileSize)
    {
        if(UserId == Guid.Empty)
            throw new ArgumentNullException(nameof(UserId));
        var userFromDb = _context.Users.FirstOrDefault(u => u.Id == UserId);
        if(userFromDb == null)
            throw new UnauthorizedAccessException("User not found.");
        if(fileSize <= 0)
            throw new InvalidOperationException("Uploaded File is Empty.");
        if(fileSize > MaxFileSize)
            throw new InvalidOperationException("Uploaded File size exceeds maximum allowed file size (5 MB).");
        var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
        if(!AllowedExtensions.Contains(extension))
            throw new InvalidOperationException("Only .pdf files are supported.");
        // extract text from resume
        string extractedText;
        try
        {
            extractedText = ResumeTextExtractor.ExtractText(fileStream, extension);
        }
        catch (Exception e) when (e is not InvalidOperationException)
        {
            throw new InvalidOperationException
                ("Could not read text from the uploaded document. Ensure the file is not corrupted or password-protected.");
        }
        // Save physical file to wwwroot/uploads/resumes
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot","uploads","resumes");
        Directory.CreateDirectory(uploadsFolder);
        var safeFileName = Path.GetFileName(originalFileName);
        var uniqueFileName = $"{Guid.NewGuid()}{extension}";
        var fullFilePath = Path.Combine(uploadsFolder, uniqueFileName);
        
        await using (var output = new FileStream(fullFilePath, FileMode.Create))
        {
            if (fileStream.CanSeek)
                fileStream.Position = 0;
            await fileStream.CopyToAsync(output);
        }

        var resume = new Resume
        {
            FileName = safeFileName,
            FileUrl = $"/uploads/resumes/{uniqueFileName}",
            RawText = extractedText,
            UserId = UserId
        };
        await _context.Resumes.AddAsync(resume);
        await _context.SaveChangesAsync();
        var resumeResponse = _mapper.Map<ResumeResponse>(resume);
        return resumeResponse;
    }
    // @TODO: Implementaition the GetMyResumesAsync method
    public async Task<IEnumerable<ResumeResponse>> GetMyResumesAsync(Guid userId)
    {
        throw new NotImplementedException();
    }

}