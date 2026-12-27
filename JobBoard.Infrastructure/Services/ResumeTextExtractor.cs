using System.Text;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace JobBoard.Infrastructure.Services;

public class ResumeTextExtractor
{
     public static string ExtractText(Stream stream, string extension)
     {
          return extension.ToLowerInvariant() switch
          {
               ".pdf" => ExtractFromPdf(stream),
               // @TODO: Soon 
              // ".doxc" => ExtractFromDoxc(stream),
               _ => throw new InvalidOperationException("Only .pdf and .docx files are supported.")
          };
     }

     private static string ExtractFromPdf(Stream stream)
     {
          var sb = new StringBuilder();
          using var documnet = PdfDocument.Open(stream);
          foreach (var page in documnet.GetPages())
          {
               var text = ContentOrderTextExtractor.GetText(page);
               if (!string.IsNullOrWhiteSpace(page.Text))
               {
                    sb.AppendLine(page.Text);
               }
          }
          return sb.ToString().Trim();
     }
}