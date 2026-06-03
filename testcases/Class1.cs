using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Playwrighttests.testcases
{
    // Author: Supriya
    internal class Class1

    {
        public static async Task Main() {
            using var playwright = await Playwright.CreateAsync();
            var browser=await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless=false});
            var page = await browser.NewPageAsync();
            await page.GotoAsync("https://www.amazon.com/");
            // await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await Task.Delay(3000);
            string title=await page.TitleAsync();
            Console.WriteLine("page title" + title);
            await page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "example1.png"
            });

            await browser.CloseAsync();


        }
    }
}
