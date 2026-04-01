using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Playwrighttests.testcases
{
    internal class HandleDropdowns
    {

        public static async Task Main() {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
                Args = new[] { "--start-fullscreen" }

            });
            var context = await browser.NewContextAsync(new BrowserNewContextOptions
            {
                ViewportSize = null

            });

            var page = await browser.NewPageAsync();
            await page.GotoAsync("https://www.google.com");
            await Task.Delay(2000);
            await page.GotoAsync("https://www.wikipedia.org/");
            //await Task.Delay(5000);
            await page.WaitForLoadStateAsync(LoadState.Load);
            await Task.Delay(5000);
            //single selection matching value from dropdown
            await page.SelectOptionAsync("select#searchLanguage", new[] { "af" });
            var text=await page.Locator("select#searchLanguage option:checked").InnerTextAsync();
            Console.WriteLine(text);
            //Toprint all elements that present on the dropdown
            var values=await page.QuerySelectorAllAsync("//select[@id='searchLanguage']//option");
            Console.WriteLine(values.Count);
            foreach (var value in values) {
                var text1=await value.InnerTextAsync();
                Console.WriteLine(text1);
            
            }
        }
    }
}
