
using System.Net.Http.Headers;

public class UploadService
{
    public async Task<bool> UploadPdfAsync(
        string filePath,
        string uploadUrl,
        string contentItemJson,
        string fileName,
        string username,
        string password)
    {
        try
        {
            using var client = new HttpClient();

            var credentials = Convert.ToBase64String(
                System.Text.Encoding.UTF8.GetBytes(
                    $"{username}:{password}"
                )
            );

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", credentials);

            using var fileStream = File.OpenRead(filePath);
            using var fileContent = new StreamContent(fileStream);

            using var formData = new MultipartFormDataContent
            {
                {
                    new StringContent(contentItemJson),
                    "ContentItem"
                },
                {
                    fileContent,
                    "file_File__",
                    fileName
                }
            };

            using var response = await client.PostAsync(
                uploadUrl,
                formData
            );

            var responseBody =
                await response.Content.ReadAsStringAsync();

            Console.WriteLine("Upload Status: " + (int)response.StatusCode);
            Console.WriteLine(responseBody);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("Upload failed!");
                return false;
            }

            Console.WriteLine("Upload successful!");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Upload error: " + ex.Message);
            return false;
        }
    }
}
