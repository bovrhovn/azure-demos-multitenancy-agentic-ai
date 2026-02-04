using Microsoft.Extensions.Logging;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace MTOA.GeneralServices;

public class PdfFileGeneration(ILogger logger)
{
    public async Task<byte[]> GetPdfAsync(string title, string htmlContent)
    {
        try
        {
            logger.LogInformation("Starting PDF generation.");
            var document = new PdfDocument();
            document.Info.Title = title;
            var page = document.AddPage();
            var gfx = XGraphics.FromPdfPage(page);
            var font = new XFont("Verdana", 16, XFontStyleEx.Regular);
            gfx.DrawString(htmlContent, font, XBrushes.Black, new XPoint(100, 100));
            logger.LogInformation("Finishing with PDF generation.");
            using var stream = new MemoryStream();
            await document.SaveAsync(stream);
            var bytes = stream.ToArray();
            return bytes;
        }
        catch (Exception e)
        {
            logger.LogError(e.Message);
            return [];
        }
    }
}