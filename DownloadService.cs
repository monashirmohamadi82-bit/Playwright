
using Microsoft.Playwright;

public class DownloadService
{
    public async Task<string?> DownloadPdfAsync(
        IPage page,
        string pdfUrl,
        string filePath)
    {
        try
        {
            var response = await page.Context.APIRequest.GetAsync(pdfUrl);

            if (!response.Ok)
            {
                Console.WriteLine($"Download failed: {response.Status}");
                return null;
            }

            byte[] bytes = await response.BodyAsync();

            await File.WriteAllBytesAsync(filePath, bytes);

            Console.WriteLine("Download successful!");
            Console.WriteLine($"File: {filePath}");

            return filePath;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Download error: " + ex.Message);
            return null;
        }
    }
}
