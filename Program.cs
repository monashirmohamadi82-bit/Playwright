using Microsoft.Playwright;

// 1. راه‌اندازی Playwright
using var playwright = await Playwright.CreateAsync();

// 2. اجرای مرورگر Google Chrome
await using var browser = await playwright.Chromium.LaunchAsync(new()
{
    Channel = "chrome",
    Headless = false
});

// 3. ایجاد یک صفحه جدید
var page = await browser.NewPageAsync();
// ایجاد LoginService
var loginService = new LoginService();

// ورود به سایت
var loginResult = await loginService.LoginAsync(page,
    "http://rahkaran.momgene.ir:8020/RahkaranSG3g/x4f55ecf6/Authentication/Login.aspx",
    "summary",
    "aA123456&*("
);

if (loginResult)
{
    // جستجو بعد از ورود
    var searchBox = page.Locator(
        "main#main_content nav div.general-menu.menu-style-desktop.menu-type-1 input"
    ).First;

    await searchBox.FillAsync("سند حسابداری");

    var voucherLink = page.Locator(
    "nav > div.general-menu > div.menu--filtered > div.menu-group > ul > li > a[data-path='Financial.GL.VoucherManagement.Lists.VoucherList']"
    );

    await voucherLink.ClickAsync();


    // صبر برای پایان فعالیت شبکه
    await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

    // ارسال میانبر Ctrl + B
    await page.Keyboard.PressAsync("Control+b");

    var frame = page.FrameLocator(
        "iframe[src*='VoucherPages/Edit.aspx']"
    );

    await frame.Locator("#txtDescription").FillAsync("تست");

    // انتخاب جدول
    var voucherGrid = frame.Locator(
        "div#grdVoucherItems_radGrid_GridData"
    );

    // فشردن کلید Insert
    await voucherGrid.PressAsync("Insert");

    // وارد کردن کد حساب معین
    var slSelector = frame.Locator(
        "#grdVoucherItems_ClientTemplates_sltSLSelector_Input"
    );

    await slSelector.FillAsync("121020");
    await page.WaitForTimeoutAsync(2000);

    // انتخاب گزینه با کلیدهای صفحه‌کلید
    await slSelector.PressAsync("ArrowDown");
    await slSelector.PressAsync("Enter");

    // صبر برای ثبت انتخاب
    await page.WaitForTimeoutAsync(1000);
}

Console.WriteLine("\nPress Enter to close the browser...");
Console.ReadLine();


//     string pdfUrl = "http://77.104.112.34:9467/System/ReportingServices/Print/Controls/Printer/PrintReport.ashx?SalesNewOrder&ID=7514&rs:Command=Render&rs:format=PDF&rc:OutputFormat=pdf";

//     // 6. دانلود با APIRequest (کوکی‌ها خودکار ارسال می‌شوند)
//     var response = await page.Context.APIRequest.GetAsync(pdfUrl);

//     if (!response.Ok)
//     {
//         Console.WriteLine($"Download failed: {response.Status}");
//     }
//     else
//     {
//         // 7. تبدیل به Stream
//         byte[] bytes = await response.BodyAsync();
//         await using var stream = new MemoryStream(bytes);


//         string contentItemJson = """
// {
//     "ContentTypeAlias": "Attachment",
//     "ParentId": "310209",
//     "Action": "publishNew",
//     "variants": [
//         {
//             "name": "Test",
//             "properties": [
//                 { "alias": "Subject", "value": "Test" },
//                 { "alias": "CreatedBy", "value": "umb://member/9dee752f-bdd6-40bd-a460-e93a8f2b5ee0" },
//                 { "alias": "RelatedTo", "value": "umb://document/8f0eb821caab460286eb5630507f1fbc" },
//                 { "alias": "PersianCreateAt", "value": "{PersianDateTime.Now}" },
//                 { "alias": "GregorianCreateAt", "value": "{DateTime.Now}" },
//                 { "alias": "Status", "value": "موفق" },
//                 { "alias": "Description", "value": "<p>Test......</p>" },
//                 { "alias": "AssignTo", "value": "umb://member/9dee752f-bdd6-40bd-a460-e93a8f2b5ee0" },
//                 { "alias": "File" }
//             ]
//         }
//     ]
// }
// """;

//         string uploadUrl = "https://panel.crm-support.ir/umbraco/backoffice/umbracoapi/content/save";

//         // 2. آپلود با HttpClient
//         using var client = new HttpClient();
//         client.DefaultRequestHeaders.Authorization =
//             new System.Net.Http.Headers.AuthenticationHeaderValue(
//                 "Basic",
//                 "c3VwcG9ydEB4YnVpbGRlci5pcjphQTEyMzQ1NiYqKA==");

//         var fileContent = new StreamContent(stream);

//         using var formData = new MultipartFormDataContent
//         {
//             { new StringContent(contentItemJson), "ContentItem" },
//             { fileContent, "file_File__", "Report_7514.pdf" }
//         };

//         using var uploadResponse = await client.PostAsync(uploadUrl, formData);

//         Console.WriteLine("Upload status: " + (int)uploadResponse.StatusCode);
//         Console.WriteLine(await uploadResponse.Content.ReadAsStringAsync());

//         if (uploadResponse.IsSuccessStatusCode)
//         {
//             Console.WriteLine("Upload success!");
//             using var httpClient = new HttpClient();
//             using var r = await httpClient.GetAsync(pdfUrl);

//             var fileName = r.Content.Headers.ContentDisposition?.FileNameStar
//                 ?? r.Content.Headers.ContentDisposition?.FileName;

//             fileName = fileName?.Trim('"');
//         }

//         else
//             Console.WriteLine("Upload fail!");

//     }

