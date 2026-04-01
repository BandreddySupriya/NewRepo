using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Playwrighttests.testcases
{
    internal class Navigationmethods
    {
        public static async Task Main() {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false });
            var page = await browser.NewPageAsync();
            await page.SetViewportSizeAsync(1920, 1080);
            await page.GotoAsync("https://www.google.com/");
            var title=await page.TitleAsync();
            Console.WriteLine(title);
            await Task.Delay(2000);
            await page.GotoAsync("https://gmail.com/");
            await Task.Delay(2000);
            //to go back
            await page.GoBackAsync();
            await Task.Delay(2000);
            //to go forward
            await page.GoForwardAsync();
            await Task.Delay(2000);
            //to reload th page
            await page.ReloadAsync();
            await Task.Delay(2000);
            await browser.CloseAsync();



        }

    }
}
