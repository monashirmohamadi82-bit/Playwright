
using Microsoft.Playwright;

public class LoginService
{
    public async Task<bool> LoginAsync(
        IPage page,
        string url,
        string username,
        string password)
    {
        // باز کردن صفحه ورود
        await page.GotoAsync(url);

        // وارد کردن اطلاعات
        await page.Locator("#txtUsername").FillAsync(username);
        await page.Locator("#txtPassword").FillAsync(password);

        // کلیک روی ورود
        await page.Locator("#submit").ClickAsync();

        // صبر برای بررسی نتیجه
        await page.WaitForTimeoutAsync(2000);

        // بررسی خطای ورود
        var errorContainer = page.Locator("#divErrorContainer");

        if (await errorContainer.IsVisibleAsync())
        {
            var errorMessage =
                await page.Locator("#divErrorMessage").InnerTextAsync();

            Console.WriteLine("Login Failed!");
            Console.WriteLine("Error: " + errorMessage);

            return false;
        }

        Console.WriteLine("Login successful!");

        return true;
    }
}
