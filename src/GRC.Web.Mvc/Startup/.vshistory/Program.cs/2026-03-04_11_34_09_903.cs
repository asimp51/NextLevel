using GRC.Web.Helpers;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections;
using System.Globalization;
using System.IO;

namespace GRC.Web.Startup
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CurrentDirectoryHelpers.SetCurrentDirectory();
            //   SetGregorianCalendarGlobally();

            CreateHostBuilder(args).Build().Run();
        }

        //private static void SetGregorianCalendarGlobally()
        //{
        //    try
        //    {
        //        // Get the Arabic culture
        //        var arabicCulture = CultureInfo.GetCultureInfo("ar");

        //        // Create a modified version with Gregorian calendar
        //        var gregorianArabicCulture = (CultureInfo)arabicCulture.Clone();
        //        gregorianArabicCulture.DateTimeFormat.Calendar = new GregorianCalendar();

        //        // Replace the culture in the internal cache using reflection
        //        var cultureTableField = typeof(CultureInfo).GetField("s_cachedCultures",
        //            System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);

        //        if (cultureTableField != null)
        //        {
        //            var cachedCultures = cultureTableField.GetValue(null) as Hashtable;
        //            if (cachedCultures != null)
        //            {
        //                cachedCultures["ar"] = gregorianArabicCulture;
        //                cachedCultures["ar-SA"] = gregorianArabicCulture;
        //                cachedCultures["ar-AE"] = gregorianArabicCulture;
        //                cachedCultures["ar-BH"] = gregorianArabicCulture;
        //                cachedCultures["ar-DZ"] = gregorianArabicCulture;
        //                cachedCultures["ar-EG"] = gregorianArabicCulture;
        //                cachedCultures["ar-IQ"] = gregorianArabicCulture;
        //                cachedCultures["ar-JO"] = gregorianArabicCulture;
        //                cachedCultures["ar-KW"] = gregorianArabicCulture;
        //                cachedCultures["ar-LB"] = gregorianArabicCulture;
        //                cachedCultures["ar-LY"] = gregorianArabicCulture;
        //                cachedCultures["ar-MA"] = gregorianArabicCulture;
        //                cachedCultures["ar-OM"] = gregorianArabicCulture;
        //                cachedCultures["ar-QA"] = gregorianArabicCulture;
        //                cachedCultures["ar-SY"] = gregorianArabicCulture;
        //                cachedCultures["ar-TN"] = gregorianArabicCulture;
        //                cachedCultures["ar-YE"] = gregorianArabicCulture;
        //            }
        //        }

        //        // Also set current culture
        //        CultureInfo.CurrentCulture = gregorianArabicCulture;
        //        CultureInfo.CurrentUICulture = gregorianArabicCulture;
        //        CultureInfo.DefaultThreadCurrentCulture = gregorianArabicCulture;
        //        CultureInfo.DefaultThreadCurrentUICulture = gregorianArabicCulture;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log error but continue
        //        Console.WriteLine($"Warning: Could not set Gregorian calendar globally: {ex.Message}");
        //    }
        //}
        public static IHostBuilder CreateHostBuilder(string[] args) =>
    Host.CreateDefaultBuilder(args)
        .ConfigureWebHostDefaults(webBuilder =>
        {
            // IIS integration is automatic here — no need to call UseIIS() or UseIISIntegration()
            // Do not hardcode ports or override Kestrel when running under IIS
            webBuilder.UseStartup<Startup>();
        });
        //public static IWebHostBuilder CreateWebHostBuilder(string[] args)
        //{
        //    return WebHost.CreateDefaultBuilder()
        //        .UseKestrel(opt =>
        //        {
        //            opt.AddServerHeader = false;
        //            opt.Limits.MaxRequestLineSize = 16 * 1024;
        //            opt.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(30);
        //        })
        //        .UseContentRoot(Directory.GetCurrentDirectory())
        //        .UseIIS()
        //        .UseIISIntegration()
        //        .UseStartup<Startup>();
        //}
    }
}
