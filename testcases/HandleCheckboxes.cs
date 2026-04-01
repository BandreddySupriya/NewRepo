using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Playwrighttests.testcases
{
    internal class HandleCheckboxes
    {
        public static async Task Main()
        {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
                Args = new[] { "--start-fullscreen" },
                SlowMo=500

            });
            var context = await browser.NewContextAsync(new BrowserNewContextOptions
            {
                ViewportSize = null

            });

            var page = await browser.NewPageAsync();
            await page.GotoAsync("https://testautomationpractice.blogspot.com/");
            
            //Click on the checkbox
         /* var chcbox1 =page.Locator("#sunday");
            await chcbox1.CheckAsync();
            await Task.Delay(2000);

            await Assertions.Expect(chcbox1).ToBeCheckedAsync();
            Console.WriteLine("checkbox checked");*/

            //Click on Multiple checkboxes
            var checkboxes= page.Locator("//div[@class='form-group']//div[@class='form-check form-check-inline']//input[@type='checkbox']");
           var count=checkboxes.CountAsync();
            Console.WriteLine(count);
            for (int i = 0; i < await count; i++) {
                await checkboxes.Nth(i).CheckAsync();
               
            }
            //verify the all checkboxes checked or not
            for (int i = 0; i < await count; i++) {
            await Assertions.Expect(checkboxes.Nth(i)).ToBeCheckedAsync();
                Console.WriteLine("checkboxes checked");
            }
        }
    }
}
