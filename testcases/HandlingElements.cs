using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Playwrighttests.testcases
{
    internal class HandlingElements
    {

        public static async Task Main()
        {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions {
                Headless = false,
                Args = new[] { "--start-fullscreen" }
            });
            var context = await browser.NewContextAsync(new BrowserNewContextOptions
            {
                ViewportSize = null // Important!
            });

            var page = await browser.NewPageAsync();
            //await page.SetViewportSizeAsync(1920, 1080);
            await page.GotoAsync("https://opensource-demo.orangehrmlive.com/web/index.php/auth/login");
            //Verify the Username Text on UI
            var text = await page.GetByText("Username",new() { Exact = true }).InnerTextAsync();
            Console.WriteLine(text);
            //verify thee password text on UI
            var text1 = await page.GetByText("Password", new() { Exact = true }).InnerTextAsync();
            Console.WriteLine(text1);
            //Using Css Selector--
            await page.Locator("input[name='username']").FillAsync("Admin");
            await Task.Delay(1000);
            //GtByPlaceHolder method
            await page.GetByPlaceholder("Password").FillAsync("admin123");
            await Task.Delay(1000);
            //GetByRole
            await page.GetByRole(AriaRole.Button, new() { Name = " Login " }).ClickAsync();
            await Task.Delay(5000);
            //verify home page Dashboard visible
            var title=await page.TitleAsync();
            Console.WriteLine(title);   
 



        }
    }
}