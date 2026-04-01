using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Playwrighttests.testcases
{
    internal class MultipleSelection
    {
        public static async Task Main()
        {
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
            await page.GotoAsync("https://testautomationpractice.blogspot.com/");
            await page.WaitForLoadStateAsync(LoadState.Load);
            await Task.Delay(5000);
            // scroll to middle section
            await page.Locator("select#colors").ScrollIntoViewIfNeededAsync();
            /*await page.SelectOptionAsync("select#colors", new[] {
                new SelectOptionValue() { Value = "blue" },
                 new SelectOptionValue() { Value = "green" },
                 new SelectOptionValue(){Value="yellow"}
                 

            });
            */
            //or anotheer way we can write
            await page.SelectOptionAsync("select#colors", new[] { "blue", "green", "yellow", "red", "white" });
            // get selected values
            var selected = await page.Locator("#colors option:checked").AllInnerTextsAsync();

            foreach (var item in selected)
            {
                Console.WriteLine(item);
            }
        }
    }
}
