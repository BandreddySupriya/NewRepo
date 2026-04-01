using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Playwrighttests.testcases
{
    internal class AllLinks
    {

        public static async Task Main(string[] args) {

            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless =false,
                Args = new[] { "--start-fullscreen"}

            });
           var context= await browser.NewContextAsync(new BrowserNewContextOptions
            {
                ViewportSize = null

            });

            var page=await browser.NewPageAsync();
            await page.GotoAsync("https://www.google.com");
            await Task.Delay(3000);
            await page.GotoAsync("https://www.way2automation.com/");
            var block=page.Locator("//h2[text()='Ⓒ Way2Automation - All Rights Are Reserved ']/ancestor::div[@class='elementor-widget-wrap elementor-element-populated'][2]");
            var links=block.Locator("a");
            Console.WriteLine(await links.CountAsync());
            for(int i=0;i< await links.CountAsync();i++) {
               var link=links.Nth(i);
                //Console.WriteLine(link.ToString());
                Console.WriteLine($"{await link.AllInnerTextsAsync()}---URL---{await link.GetAttributeAsync("href")}");
                
            }
           
        
        
        }
    }
}
