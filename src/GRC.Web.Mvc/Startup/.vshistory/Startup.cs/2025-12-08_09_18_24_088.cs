using Abp.AspNetCore;
using Abp.AspNetCore.Configuration;
using Abp.AspNetCore.Mvc.Antiforgery;
using Abp.AspNetCore.Mvc.Extensions;
using Abp.AspNetCore.Mvc.Results;
using Abp.AspNetCore.Mvc.Results.Wrapping;
using Abp.AspNetCore.SignalR.Hubs;
using Abp.AspNetZeroCore.Web.Authentication.JwtBearer;
using Abp.Castle.Logging.Log4Net;
using Abp.Dependency;
using Abp.Hangfire;
using Abp.Json;
using Abp.PlugIns;
using Abp.Reflection.Extensions;
using Abp.Timing;
using Amazon.S3;
using Castle.Facilities.Logging;
using DevExpress.AspNetCore;
using DevExpress.AspNetCore.Reporting;
using DevExpress.DashboardAspNetCore;
using DevExpress.DashboardCommon;
using DevExpress.DashboardWeb;
using DevExpress.Data.Filtering;
using DevExpress.DataAccess.ConnectionParameters;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Kpi;
using DevExpress.XtraReports.Security;
using DevExpress.XtraReports.Web.Extensions;
using DevExpress.XtraReports.Web.ReportDesigner.Services;
using DevExpress.XtraReports.Web.WebDocumentViewer;
using DinkToPdf;
using DinkToPdf.Contracts;
using GraphQL.Server;
using GraphQL.Server.Ui.Playground;
using GRC.Authorization;
using GRC.Common;
using GRC.Configuration;
using GRC.Configure;
using GRC.EntityFrameworkCore;
using GRC.Identity;
using GRC.Schemas;
using GRC.Web.Areas.App;
using GRC.Web.Areas.App.Configuration;
using GRC.Web.Areas.App.DataSources;
using GRC.Web.Areas.App.PredefinedReports;
using GRC.Web.Areas.App.Services;
using GRC.Web.Chat.SignalR;
using GRC.Web.Common;
using GRC.Web.HealthCheck;
using GRC.Web.IdentityServer;
using GRC.Web.Resources;
using GRC.Web.Swagger;
using GRC.Web.Utility;
using Hangfire;
using HealthChecks.UI.Client;
using IdentityServer4.Configuration;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Server.Kestrel.Https;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.Internal;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Owl.reCAPTCHA;
using Stripe;
using Swashbuckle.AspNetCore.Swagger;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using WebEssentials.AspNetCore.Pwa;
using HealthChecksUISettings = HealthChecks.UI.Configuration.Settings;
namespace GRC.Web.Startup
{
    public class Startup
    {
        private readonly IConfigurationRoot _appConfiguration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        public IFileProvider FileProvider { get; }

        

        public Startup(IWebHostEnvironment env)
        {
            _appConfiguration = env.GetAppConfiguration();
            _hostingEnvironment = env;
            FileProvider = _hostingEnvironment.WebRootFileProvider;
            var arabicCulture = CultureInfo.GetCultureInfo("ar");
            var modifiedArabicCulture = (CultureInfo)arabicCulture.Clone();
            modifiedArabicCulture.DateTimeFormat.Calendar = new GregorianCalendar();

            // Register the modified culture
            CultureInfo.CurrentCulture = modifiedArabicCulture;
            CultureInfo.CurrentUICulture = modifiedArabicCulture;
            CultureInfo.DefaultThreadCurrentCulture = modifiedArabicCulture;
            CultureInfo.DefaultThreadCurrentUICulture = modifiedArabicCulture;
            //      DashboardExportSettings.CompatibilityMode = DashboardExportCompatibilityMode.Restricted;

        }

        public IServiceProvider ConfigureServices(IServiceCollection services)
        {
            // ConfigureElsa(services);
          
            // Add response compression services  
            services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true;
                options.Providers.Add<GzipCompressionProvider>();
                options.Providers.Add<BrotliCompressionProvider>();
            });

            services.Configure<GzipCompressionProviderOptions>(options =>
            {
                options.Level = System.IO.Compression.CompressionLevel.Fastest;
            });

            services.Configure<BrotliCompressionProviderOptions>(options =>
            {
                options.Level = System.IO.Compression.CompressionLevel.Fastest;
            });

            //// Add XAF modules  
            //services.AddXafCore<YourXafApplication>(configuration =>
            //{
            //    configuration.Modules
            //        .Add<KpiModule>()
            //        .Add<YourModule>(); // Add other modules as needed  

            //    configuration.ObjectSpaceProviders
            //        .AddSecuredXPO((serviceProvider, options) =>
            //        {
            //            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            //            options.ConnectionString = connectionString;
            //            options.ThreadSafe = true;
            //        });
            //});

                Clock.Provider = ClockProviders.Utc;
         //   CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
         //   CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-US");
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey: _appConfiguration["Syncfusion:LicenseKey"].ToString());
            var context = new CustomAssemblyLoadContext();
            context.LoadUnmanagedLibrary(Path.Combine(Directory.GetCurrentDirectory(), "libwkhtmltox.dll"));
            services.AddScoped<MeetingDataSource>();
            services.AddScoped<EmployeeList>();
            services.AddScoped<RiskDataSource>();
            services.AddScoped<StrategyDataSource>();
            services.AddScoped<AuditDataSource>();
            services.AddScoped<TodoDataSource>();
            services.AddScoped<IncidentDataSource>();
            services.AddScoped<ViewMinutesDataSource>();
            services.AddScoped<DocumentManagementDataSource>();
            



            services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
            services.AddDevExpressControls();
            ScriptPermissionManager.GlobalInstance = new ScriptPermissionManager(ExecutionMode.Unrestricted);

            services.AddScoped<IWebDocumentViewerAuthorizationService, DocumentViewerAuthorizationService>();
            services.AddScoped<WebDocumentViewerOperationLogger, DocumentViewerAuthorizationService>();
          //  services.AddScoped<IObjectDataSourceInjector, ObjectDataSourceInjector>();
            services.AddScoped<ReportStorageWebExtension, CustomReportStorageWebExtension>();
            services.AddScoped<IWebDocumentViewerReportResolver, CustomWebDocumentViewerReportResolver>();
            //   services.AddScoped<PreviewReportCustomizationService, CustomPreviewReportCustomizationService>();
            services.ConfigureReportingServices(configurator =>
            {
                configurator.ConfigureReportDesigner(designerConfigurator =>
                {
                    designerConfigurator.RegisterDataSourceWizardConfigFileConnectionStringsProvider();
                    designerConfigurator.RegisterObjectDataSourceWizardTypeProvider<ObjectDataSourceWizardTypeProvider>();
                    designerConfigurator.RegisterObjectDataSourceConstructorFilterService<CustomObjectDataSourceConstructorFilterService>();
                });
                configurator.ConfigureWebDocumentViewer(viewerConfigurator =>
                {
                    viewerConfigurator.UseCachedReportSourceBuilder();
                });
            });
            services.AddScoped<CustomDataSourceStorage>();

            services.AddScoped<DashboardConfigurator, MultiTenantDashboardConfigurator>();
            services.AddScoped<DocumentOperationService, CustomDocumentOperationService>();

            //services.AddScoped<DashboardConfigurator>((System.IServiceProvider serviceProvider) =>
            //{
            //    DashboardConfigurator configurator = new DashboardConfigurator();
            //    // Create and configure a dashboard storage.

            // ////   configurator.SetDashboardStorage(new DashboardFileStorage(Path.Combine(_hostingEnvironment.WebRootPath, "Data/Dashboards")));
            //    // Create and configure a data source storage.

            //    DataSourceInMemoryStorage dataSourceStorage = new DataSourceInMemoryStorage();

            //    //  SqlDataSourceConfigurator.ConfigureDataSource(dataSourceStorage);
            //    //     ExcelDataSourceConfigurator.ConfigureDataSource(configurator, dataSourceStorage, FileProvider);
            //    ObjectDataSourceConfigurator.ConfigureDataSource(configurator, dataSourceStorage);
            //    //   EFDataSourceConfigurator.ConfigureDataSource(dataSourceStorage);
            //    //    JsonDataSourceConfigurator.ConfigureDataSource(configurator, dataSourceStorage, FileProvider);
            //    //   ExtractDataSourceConfigurator.ConfigureDataSource(configurator, dataSourceStorage, FileProvider);
            //    //  OlapDataSourceConfigurator.ConfigureDataSource(configurator, dataSourceStorage);
            //    //  XpoDataSourceConfigurator.ConfigureDataSource(dataSourceStorage);

            //    configurator.SetDataSourceStorage(dataSourceStorage);
            //    // Uncomment the next line to allow users to create new data sources based on predefined connection strings.

            //    //   configurator.SetConnectionStringsProvider(new DashboardConnectionStringsProvider(_appConfiguration));
            //    var dataBaseDashboardStorage = new DataBaseEditaleDashboardStorage(_appConfiguration["ConnectionStrings:Default"].ToString());
            //    configurator.SetDashboardStorage(dataBaseDashboardStorage);

            //    configurator.CustomExport += (s, e) =>
            //    {

            //        ChartLineOptionsExtension.UpdateExportControl(e);
            //    };
            //    // Use the ConnectionStringProvider instance as the SetConnectionStringsProvider method's parameter.
            //    //   configurator.SetConnectionStringsProvider(new ConnectionStringProvider());
            //    return configurator;
            //});

            services.Configure<FormOptions>(options =>
            {
                options.ValueLengthLimit = int.MaxValue;
                options.MultipartBodyLengthLimit = int.MaxValue;
                options.MultipartHeadersLengthLimit = int.MaxValue;
                options.KeyLengthLimit = int.MaxValue;
                options.ValueCountLimit = int.MaxValue;

            });
        


            // MVC
            services.AddControllersWithViews(options =>
            {
                options.Filters.Add(new AbpAutoValidateAntiforgeryTokenAttribute());
            })
//#if DEBUG
                .AddRazorRuntimeCompilation()
//#endif
           
                .AddNewtonsoftJson(options=> {
                    options.SerializerSettings.PreserveReferencesHandling = Newtonsoft.Json.PreserveReferencesHandling.None;
                    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
                    options.SerializerSettings.Culture = CultureInfo.InvariantCulture;
                    options.SerializerSettings.DateFormatString = "dd/MM/yyyy HH:mm:ss";

                    // Remove ABP's DateTime converter
                    var abpConverter = options.SerializerSettings.Converters
                        .FirstOrDefault(c => c.GetType().Name == "AbpDateTimeConverter");

                    if (abpConverter != null)
                    {
                        options.SerializerSettings.Converters.Remove(abpConverter);
                    }

                    // Add custom converter that always uses Gregorian
                    options.SerializerSettings.Converters.Add(new ForceGregorianDateTimeConverter());

                })
                .AddSessionStateTempDataProvider();
            services.Configure<RequestLocalizationOptions>(options =>
            {
                var enCulture = new CultureInfo("en-US");
                var arGregorianCulture = CultureHelper.GetGregorianArabicCulture();

                options.DefaultRequestCulture = new RequestCulture(enCulture);
                options.SupportedCultures = new List<CultureInfo> { enCulture, arGregorianCulture };
                options.SupportedUICultures = new List<CultureInfo> { enCulture, arGregorianCulture };

                options.RequestCultureProviders = new List<IRequestCultureProvider>
            {
                new QueryStringRequestCultureProvider(),
                new CookieRequestCultureProvider(),
                new AcceptLanguageHeaderRequestCultureProvider()
            };
            });
            services.AddMemoryCache();
            services.AddDataProtection();
             services.AddProgressiveWebApp();


            services.AddSession();
            if (bool.Parse(_appConfiguration["KestrelServer:IsEnabled"]))
            {
                ConfigureKestrel(services);
            }

            services.Configure<IISServerOptions>(options =>
            {
                options.AllowSynchronousIO = true;
            });
            IdentityRegistrar.Register(services);

            //Identity server
            if (bool.Parse(_appConfiguration["IdentityServer:IsEnabled"]))
            {
                IdentityServerRegistrar.Register(services, _appConfiguration, options =>
                    options.UserInteraction = new UserInteractionOptions()
                    {
                        LoginUrl = "/Account/Login",
                        LogoutUrl = "/Account/LogOut",
                        ErrorUrl = "/Error"
                    });
            }

            AuthConfigurer.Configure(services, _appConfiguration);

            if (WebConsts.SwaggerUiEnabled)
            {
                //Swagger - Enable this line and the related lines in Configure method to enable swagger UI
                services.AddSwaggerGen(options =>
                {
                    options.SwaggerDoc("v1", new OpenApiInfo() { Title = "GRC API", Version = "v1" });
                    options.DocInclusionPredicate((docName, description) => true);
                    options.ParameterFilter<SwaggerEnumParameterFilter>();
                    options.SchemaFilter<SwaggerEnumSchemaFilter>();
                    options.OperationFilter<SwaggerOperationIdFilter>();
                    options.OperationFilter<SwaggerOperationFilter>();
                    options.CustomDefaultSchemaIdSelector();
                }).AddSwaggerGenNewtonsoftSupport();
            }
            services.AddHttpContextAccessor();
            services.AddDefaultAWSOptions(_appConfiguration.GetAWSOptions());
            services.AddAWSService<IAmazonS3>();
     //       services.AddSingleton<AzureBlobService>();
            //Recaptcha
            services.AddreCAPTCHAV3(x =>
            {
                x.SiteKey = _appConfiguration["Recaptcha:SiteKey"];
                x.SiteSecret = _appConfiguration["Recaptcha:SecretKey"];
            });

            if (WebConsts.HangfireDashboardEnabled)
            {
                //Hangfire (Enable to use Hangfire instead of default job manager)
                services.AddHangfire(config =>
                {
                    config.UseSqlServerStorage(_appConfiguration.GetConnectionString("Default"));
                });
            }

            services.AddScoped<IWebResourceManager, WebResourceManager>();

             services.AddSignalR();
          
            //services.AddSignalR(options =>
            //{
            //    options.EnableDetailedErrors = true;
            //});
            if (WebConsts.GraphQL.Enabled)
            {
                services.AddAndConfigureGraphQL();
            }

            services.Configure<SecurityStampValidatorOptions>(options =>
            {
                options.ValidationInterval = TimeSpan.Zero;
            });

            if (bool.Parse(_appConfiguration["HealthChecks:HealthChecksEnabled"]))
            {
                services.AddAbpZeroHealthCheck();

                var healthCheckUISection = _appConfiguration.GetSection("HealthChecks")?.GetSection("HealthChecksUI");

                if (bool.Parse(healthCheckUISection["HealthChecksUIEnabled"]))
                {
                    services.Configure<HealthChecksUISettings>(settings =>
                    {
                        healthCheckUISection.Bind(settings, c => c.BindNonPublicProperties = true);
                    });
                    services.AddHealthChecksUI();
                }
            }

            services.Configure<RazorViewEngineOptions>(options =>
            {
                options.ViewLocationExpanders.Add(new RazorViewLocationExpander());
            });

            //services.AddHsts(options =>
            //{
            //    options.Preload = true;
            //    options.IncludeSubDomains = true;
            //    options.MaxAge = TimeSpan.FromDays(60);
            //   // options.ExcludedHosts.Add("example.com");
            //   // options.ExcludedHosts.Add("www.example.com");
            //});

            // Production

            //if (!_hostingEnvironment.IsDevelopment())
            //{
            //    services.AddHttpsRedirection(options =>
            //    {
            //        options.RedirectStatusCode = StatusCodes.Status308PermanentRedirect;
            //        options.HttpsPort = 443;
            //    });
            //}
            //else
            //{
            //    services.AddHttpsRedirection(options =>
            //    {
            //        options.RedirectStatusCode = StatusCodes.Status307TemporaryRedirect;
            //        options.HttpsPort = 5001;
            //    });
            //}

            //Configure Abp and Dependency Injection
            return services.AddAbp<GRCWebMvcModule>(options =>
            {
                //Configure Log4Net logging
                options.IocManager.IocContainer.AddFacility<LoggingFacility>(
                    f => f.UseAbpLog4Net().WithConfig(_hostingEnvironment.IsDevelopment()
                        ? "log4net.config"
                        : "log4net.Production.config")
                );

                options.PlugInSources.AddFolder(Path.Combine(_hostingEnvironment.WebRootPath, "Plugins"), SearchOption.AllDirectories);
            });
        }

       public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
        {
            //Initializes ABP framework.
            app.UseResponseCompression();

           
            app.UseAbp(options =>
            {
                options.UseAbpRequestLocalization = false; //used below: UseAbpRequestLocalization
            });

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseStatusCodePagesWithRedirects("~/Error?statusCode={0}");
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }
            app.UseSession();
            app.UseHttpsRedirection();
           // app.UseWordPress();
            app.UseStaticFiles();
            app.UseCookiePolicy();

            var defaultCulture = new CultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentCulture = defaultCulture;
            CultureInfo.DefaultThreadCurrentUICulture = defaultCulture;

            // Your existing code - MODIFIED
            var supportedCultures = new[] { "en-US", "ar-SA", "en-GB" }; // both English & Arabic (Saudi)

            var localizationOptions = new RequestLocalizationOptions()
            {
                DefaultRequestCulture = new RequestCulture("en-US"),
                SupportedCultures = supportedCultures.Select(c =>
                {
                    var culture = new CultureInfo(c);

                    // CRITICAL FIX: Force Gregorian calendar for ALL cultures
                    if (culture.TwoLetterISOLanguageName == "ar" || culture.DateTimeFormat.Calendar is UmAlQuraCalendar)
                    {
                        // Clone to avoid modifying global instance
                        var modifiedCulture = (CultureInfo)culture.Clone();

                        // FORCE GREGORIAN CALENDAR
                        modifiedCulture.DateTimeFormat.Calendar = new GregorianCalendar();

                        // Set Arabic month names for Gregorian calendar
                        modifiedCulture.DateTimeFormat.MonthNames = new[]
                        {
                    "يناير", "فبراير", "مارس", "أبريل", "مايو", "يونيو",
                    "يوليو", "أغسطس", "سبتمبر", "أكتوبر", "نوفمبر", "ديسمبر", ""
                };

                        modifiedCulture.DateTimeFormat.AbbreviatedMonthNames = new[]
                        {
                    "يناير", "فبراير", "مارس", "أبريل", "مايو", "يونيو",
                    "يوليو", "أغسطس", "سبتمبر", "أكتوبر", "نوفمبر", "ديسمبر", ""
                };

                        // Keep date format as dd/MM/yyyy
                        modifiedCulture.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";
                        modifiedCulture.DateTimeFormat.LongDatePattern = "dd MMMM yyyy";

                        return modifiedCulture;
                    }

                    return culture;
                }).ToList(),

                // For UI cultures, use regular cultures
                SupportedUICultures = supportedCultures.Select(c => new CultureInfo(c)).ToList()
            };

            app.UseAbpRequestLocalization(opts =>
            {
                opts.RequestCultureProviders.Insert(0, new MyRequestCultureProvider());
            });

            app.Use(async (context, next) =>
            {
                // Get current culture
                var culture = CultureInfo.CurrentCulture;

                // Force Gregorian calendar for Arabic culture
                if (culture.TwoLetterISOLanguageName == "ar" &&
                    culture.DateTimeFormat.Calendar is UmAlQuraCalendar)
                {
                    var modifiedCulture = (CultureInfo)culture.Clone();
                    modifiedCulture.DateTimeFormat.Calendar = new GregorianCalendar();
                    CultureInfo.CurrentCulture = modifiedCulture;
                }

                await next();
            });
            // ELSA
            //app.UseHttpActivities();
            var reportingLogger = loggerFactory.CreateLogger("DXReporting");
            DevExpress.XtraReports.Web.ClientControls.LoggerService.Initialize((exception, message) => {
                var logMessage = $"[{DateTime.Now}]: Exception occurred. Message: '{message}'. Exception Details:\r\n{exception}";
                reportingLogger.LogError(logMessage);
            });
            DevExpress.XtraReports.Configuration.Settings.Default.UserDesignerOptions.DataBindingMode = DevExpress.XtraReports.UI.DataBindingMode.Expressions;
            app.UseDevExpressControls();
            app.UseRouting();

            app.UseAuthentication();

            if (bool.Parse(_appConfiguration["Authentication:JwtBearer:IsEnabled"]))
            {
                app.UseJwtTokenMiddleware();
            }

            if (bool.Parse(_appConfiguration["IdentityServer:IsEnabled"]))
            {
                app.UseJwtTokenMiddleware("IdentityBearer");
                app.UseIdentityServer();
            }
            //var supportedCultures = new[] { "en-US", "ar-SA", "en-GB" }; // both English & Arabic (Saudi)

            //var localizationOptions = new RequestLocalizationOptions()
            //{

            //    DefaultRequestCulture = new RequestCulture("en-US"),
            //    SupportedCultures = supportedCultures.Select(c => new CultureInfo(c)).ToList(),
            //    SupportedUICultures = supportedCultures.Select(c => new CultureInfo(c)).ToList()
            //};

            // Add query string and cookie providers for switching languages easily
            localizationOptions.RequestCultureProviders.Insert(0, new QueryStringRequestCultureProvider());
            localizationOptions.RequestCultureProviders.Insert(1, new CookieRequestCultureProvider());

            app.UseRequestLocalization(localizationOptions);
            app.UseAuthorization();

            using (var scope = app.ApplicationServices.CreateScope())
            {
                if (scope.ServiceProvider.GetService<DatabaseCheckHelper>().Exist(_appConfiguration["ConnectionStrings:Default"]))
                {
                    app.UseAbpRequestLocalization();
                }
            }

            if (WebConsts.HangfireDashboardEnabled)
            {
                //Hangfire dashboard & server (Enable to use Hangfire instead of default job manager)
                app.UseHangfireDashboard("/hangfire", new DashboardOptions
                {
                    Authorization = new[] { new AbpHangfireAuthorizationFilter(AppPermissions.Pages_Administration_HangfireDashboard) }
                });
                app.UseHangfireServer();
            }

            if (bool.Parse(_appConfiguration["Payment:Stripe:IsActive"]))
            {
                StripeConfiguration.ApiKey = _appConfiguration["Payment:Stripe:SecretKey"];
            }

            if (WebConsts.GraphQL.Enabled)
            {
                app.UseGraphQL<MainSchema>();
                if (WebConsts.GraphQL.PlaygroundEnabled)
                {
                    app.UseGraphQLPlayground(
                        new GraphQLPlaygroundOptions()); //to explorer API navigate https://*DOMAIN*/ui/playground
                }
            }

            if (bool.Parse(_appConfiguration["HealthChecks:HealthChecksEnabled"]))
            {
                if (bool.Parse(_appConfiguration["HealthChecks:HealthChecksUI:HealthChecksUIEnabled"]))
                {
                    app.UseHealthChecksUI();
                }
            }

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHub<AbpCommonHub>("/signalr");
                endpoints.MapHub<ChatHub>("/signalr-chat");
                endpoints.MapHub<GRC.Web.KPI.KPIHub>("/signalr-kpi");
                EndpointRouteBuilderExtension.MapDashboardRoute(endpoints, "api/dashboard", "DefaultDashboard");

                endpoints.MapControllerRoute("defaultWithArea", "{area}/{controller=Home}/{action=Index}/{id?}");
                endpoints.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

                if (bool.Parse(_appConfiguration["HealthChecks:HealthChecksEnabled"]))
                {
                    endpoints.MapHealthChecks("/health", new HealthCheckOptions()
                    {
                        Predicate = _ => true,
                        ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
                    });
                }
                // For Elsa Dashboard.
             //   endpoints.MapFallbackToPage("/_Host");
            });



            if (WebConsts.SwaggerUiEnabled)
            {
                // Enable middleware to serve generated Swagger as a JSON endpoint
                app.UseSwagger();
                //Enable middleware to serve swagger - ui assets(HTML, JS, CSS etc.)
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint(_appConfiguration["App:SwaggerEndPoint"], "GRC API V1");
                    options.IndexStream = () => Assembly.GetExecutingAssembly()
                        .GetManifestResourceStream("GRC.Web.wwwroot.swagger.ui.index.html");
                    options.InjectBaseUrl(_appConfiguration["App:WebSiteRootAddress"]);
                }); //URL: /swagger
            }
        }

        public class ForceGregorianDateTimeConverter : JsonConverter<DateTime>
        {
            private static readonly CultureInfo GregorianCulture = new CultureInfo("en-US");

            public override DateTime ReadJson(JsonReader reader, Type objectType, DateTime existingValue, bool hasExistingValue, JsonSerializer serializer)
            {
                return DateTime.Parse(reader.Value?.ToString() ?? string.Empty, GregorianCulture);
            }

            public override void WriteJson(JsonWriter writer, DateTime value, JsonSerializer serializer)
            {
                // Always format using Gregorian calendar
                writer.WriteValue(value.ToString("dd/MM/yyyy HH:mm:ss", GregorianCulture));
            }

            public override bool CanRead => true;
            public override bool CanWrite => true;
        }
        private CultureInfo CreateArabicGregorianCulture()
        {
            var arabicCulture = new CultureInfo("ar");
            var modifiedCulture = (CultureInfo)arabicCulture.Clone();
            modifiedCulture.DateTimeFormat.Calendar = new GregorianCalendar();
            return modifiedCulture;
        }
        // Create this helper class anywhere in your project
        public static class CultureHelper
        {
            private static CultureInfo _gregorianArabicCulture;

            public static CultureInfo GetGregorianArabicCulture()
            {
                if (_gregorianArabicCulture != null)
                    return _gregorianArabicCulture;

                // Create Arabic culture with Gregorian calendar
                var arabicCulture = new CultureInfo("ar");
                _gregorianArabicCulture = (CultureInfo)arabicCulture.Clone();

                // Force Gregorian calendar
                _gregorianArabicCulture.DateTimeFormat.Calendar = new GregorianCalendar();

                // Set Arabic month names for Gregorian calendar
                _gregorianArabicCulture.DateTimeFormat.MonthNames = new[]
                {
            "يناير", "فبراير", "مارس", "أبريل", "مايو", "يونيو",
            "يوليو", "أغسطس", "سبتمبر", "أكتوبر", "نوفمبر", "ديسمبر", ""
        };

                _gregorianArabicCulture.DateTimeFormat.AbbreviatedMonthNames = new[]
                {
            "يناير", "فبراير", "مارس", "أبريل", "مايو", "يونيو",
            "يوليو", "أغسطس", "سبتمبر", "أكتوبر", "نوفمبر", "ديسمبر", ""
        };

                // Set AM/PM designators in Arabic
                _gregorianArabicCulture.DateTimeFormat.AMDesignator = "ص";
                _gregorianArabicCulture.DateTimeFormat.PMDesignator = "م";

                // Set date format to dd/MM/yyyy (same as your English format)
                _gregorianArabicCulture.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";
                _gregorianArabicCulture.DateTimeFormat.LongDatePattern = "dd MMMM yyyy";
                _gregorianArabicCulture.DateTimeFormat.FullDateTimePattern = "dd MMMM yyyy hh:mm:ss tt";

                return _gregorianArabicCulture;
            }
        }

        private void ConfigureKestrel(IServiceCollection services)
        {
            services.Configure<Microsoft.AspNetCore.Server.Kestrel.Core.KestrelServerOptions>(options =>
            {
                options.Listen(new System.Net.IPEndPoint(System.Net.IPAddress.Any, 443),
                    listenOptions =>
                    {
                        var certPassword = _appConfiguration.GetValue<string>("Kestrel:Certificates:Default:Password");
                        var certPath = _appConfiguration.GetValue<string>("Kestrel:Certificates:Default:Path");
                        var cert = new System.Security.Cryptography.X509Certificates.X509Certificate2(certPath, certPassword);
                        listenOptions.UseHttps(new HttpsConnectionAdapterOptions()
                        {
                            ServerCertificate = cert
                        });
                    });
            });
        }


    }



    //public class ConnectionStringProvider : IDataSourceWizardConnectionStringsStorage
    //{
    //    readonly Dictionary<string, DataConnectionParametersBase> storage = new Dictionary<string, DataConnectionParametersBase>();
    //    public Dictionary<string, string> GetConnectionDescriptions()
    //    {
    //        return storage.ToDictionary(p => p.Key, p => p.Key);
    //    }
    //    public DataConnectionParametersBase GetDataConnectionParameters(string name)
    //    {
    //        return storage[name];
    //    }
    //    public void SaveDataConnectionParameters(string name, DataConnectionParametersBase connectionParameters, bool saveCredentials)
    //    {
    //        storage[name] = connectionParameters;
    //    }
    //}

    //public class ElsaResultFilter : IResultFilter, ITransientDependency
    //{
    //    private readonly IAbpAspNetCoreConfiguration _configuration;
    //    private readonly IAbpActionResultWrapperFactory _actionResultWrapperFactory;

    //    public ElsaResultFilter(IAbpAspNetCoreConfiguration configuration,
    //        IAbpActionResultWrapperFactory actionResultWrapper)
    //    {
    //        _configuration = configuration;
    //        _actionResultWrapperFactory = actionResultWrapper;
    //    }

    //    //public virtual void OnResultExecuting(ResultExecutingContext context)
    //    //{
    //    //    if (!context.ActionDescriptor.IsControllerAction())
    //    //    {
    //    //        return;
    //    //    }

    //    //    var controller = context.Controller;
    //    //    controller.GetType().GetAssembly();

    //    //    if (controller.GetType().Assembly == typeof(List).Assembly)
    //    //    {
    //    //        return;
    //    //    }

    //    //    var methodInfo = context.ActionDescriptor.GetMethodInfo();

    //    //    var wrapResultAttribute =
    //    //        GetSingleAttributeOfMemberOrDeclaringTypeOrDefault(
    //    //            methodInfo,
    //    //            _configuration.DefaultWrapResultAttribute
    //    //        );

    //    //    if (!wrapResultAttribute.WrapOnSuccess)
    //    //    {
    //    //        return;
    //    //    }

    //    //    _actionResultWrapperFactory.CreateFor(context).Wrap(context);
    //    //}

    //    public void OnResultExecuted(ResultExecutedContext context)
    //    {
    //    }

    //    public TAttribute GetSingleAttributeOfMemberOrDeclaringTypeOrDefault<TAttribute>(MemberInfo memberInfo, TAttribute defaultValue = default(TAttribute), bool inherit = true)
    //        where TAttribute : class
    //    {
    //        return memberInfo.GetCustomAttributes(true).OfType<TAttribute>().FirstOrDefault()
    //               ?? memberInfo.ReflectedType?.GetTypeInfo().GetCustomAttributes(true).OfType<TAttribute>().FirstOrDefault()
    //               ?? defaultValue;
    //    }
    //}


    //public static class SameSiteHandlingExtensions
    //{
    //    public static IServiceCollection AddSameSiteCookiePolicy(this IServiceCollection services)
    //    {
    //        services.Configure<CookiePolicyOptions>(options =>
    //        {
    //            options.MinimumSameSitePolicy = SameSiteMode.Unspecified;
    //            options.OnAppendCookie = cookieContext =>
    //                CheckSameSite(cookieContext.Context, cookieContext.CookieOptions);
    //            options.OnDeleteCookie = cookieContext =>
    //                CheckSameSite(cookieContext.Context, cookieContext.CookieOptions);
    //        });

    //        return services;
    //    }

    //    private static void CheckSameSite(HttpContext httpContext, CookieOptions options)
    //    {
    //        if (options.SameSite == SameSiteMode.None)
    //        {
    //            var userAgent = httpContext.Request.Headers["User-Agent"].ToString();
    //            if (!httpContext.Request.IsHttps || DisallowsSameSiteNone(userAgent))
    //            {
    //                // For .NET Core < 3.1 set SameSite = (SameSiteMode)(-1)
    //                options.SameSite = SameSiteMode.Unspecified;
    //            }
    //        }
    //    }

    //    private static bool DisallowsSameSiteNone(string userAgent)
    //    {
    //        // Cover all iOS based browsers here. This includes:
    //        // - Safari on iOS 12 for iPhone, iPod Touch, iPad
    //        // - WkWebview on iOS 12 for iPhone, iPod Touch, iPad
    //        // - Chrome on iOS 12 for iPhone, iPod Touch, iPad
    //        // All of which are broken by SameSite=None, because they use the iOS networking stack
    //        if (userAgent.Contains("CPU iPhone OS 12") || userAgent.Contains("iPad; CPU OS 12"))
    //        {
    //            return true;
    //        }

    //        // Cover Mac OS X based browsers that use the Mac OS networking stack. This includes:
    //        // - Safari on Mac OS X.
    //        // This does not include:
    //        // - Chrome on Mac OS X
    //        // Because they do not use the Mac OS networking stack.
    //        if (userAgent.Contains("Macintosh; Intel Mac OS X 10_14") &&
    //            userAgent.Contains("Version/") && userAgent.Contains("Safari"))
    //        {
    //            return true;
    //        }

    //        // Cover Chrome 50-69, because some versions are broken by SameSite=None, 
    //        // and none in this range require it.
    //        // Note: this covers some pre-Chromium Edge versions, 
    //        // but pre-Chromium Edge does not require SameSite=None.
    //        if (userAgent.Contains("Chrome/5") || userAgent.Contains("Chrome/6"))
    //        {
    //            return true;
    //        }

    //        return false;
    //    }
    //}

}
