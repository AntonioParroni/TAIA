using System.IO;
using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Microsoft.Extensions.Logging;
using TAIA.App.Services;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.IRepositories;
using TAIA.Domain.IServices;
using TAIA.Infrastructure.Data.MySQL.BaseRepositories;
using TAIA.Api.Middleware;
using TAIA.Api.Models.MapperProfiles;
using AutoMapper;

namespace TAIA.Api
{
    public class Startup
    {
        public Startup(IWebHostEnvironment env)
        {
            IConfigurationBuilder builder = new ConfigurationBuilder().SetBasePath(env.ContentRootPath)
                .AddJsonFile("appsettings.json", false, true)
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", true)
                .AddEnvironmentVariables();

            Configuration = builder.Build();
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

            services.AddCors(options =>
            {
                 options.AddPolicy("Allow-Cross-Origin",options => options
                    .AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .WithExposedHeaders()
                    .SetIsOriginAllowed(hostName => true));
            });

            string connectionString = Configuration.GetConnectionString("TaiaDB");
            string connectionSecret = GetAppValue("TaiaConnectionSecret");
            if (!string.IsNullOrEmpty(connectionSecret))
            {
                connectionString = SecretManager.GetDbConnectionString(connectionSecret);
            }

            CheckCognitoKeyFile();

            // Repositories injections
            services.AddScoped<IBaseRepository<CountryEntity>, CountriesRepository<CountryEntity>>(implementation =>
                new CountriesRepository<CountryEntity>(connectionString));
            services.AddScoped<IBaseRepository<PositionEntity>, PositionsRepository<PositionEntity>>(implementation =>
                new PositionsRepository<PositionEntity>(connectionString));
            services.AddScoped<IReportedHoursRepository, ReportedHoursRepository>(implementation =>
                new ReportedHoursRepository(connectionString));
            services.AddScoped<ICustomersRepository, CustomersRepository>(implementation =>
                new CustomersRepository(connectionString));
            services.AddScoped<IPeopleAndProjectsRepository, PeopleAndProjectsRepository>(implementation =>
                new PeopleAndProjectsRepository(connectionString));
            services.AddScoped<IPeopleRepository, PeopleRepository>(implementation =>
                new PeopleRepository(connectionString));
            services.AddScoped<IProjectsRepository, ProjectsRepository>(implementation =>
                new ProjectsRepository(connectionString));
            services.AddScoped<IReportedHoursRepository, ReportedHoursRepository>(implementation =>
                new ReportedHoursRepository(connectionString));
            services.AddScoped<ITimeReportsRepository, ITimeReportsRepository>(implementation =>
                new TimeReportsRepository(connectionString));
            services.AddScoped<ITimesheetsRepository, TimesheetsRepository>(implementation =>
                new TimesheetsRepository(connectionString));
            services.AddScoped<IInvoiceRepository, InvoicesRepository>(implementation =>
                new InvoicesRepository(connectionString));
            services.AddScoped<IDashboardRepository, DashboardRepository>(implementation =>
                new DashboardRepository(connectionString));
            services.AddScoped<ICustomerRateCardsRepository, CustomerRateCardsRepository>(implementation =>
                new CustomerRateCardsRepository(connectionString));
            services.AddScoped<IAppUsersRepository, AppUsersRepository>(implementation =>
                new AppUsersRepository(connectionString));

            // Services injections
            services.AddScoped<IFilesParsingService<HiBobFileModel>, HiBobFilesParsingService<HiBobFileModel>>();
            services.AddScoped<IParsedFilesSavingService<HiBobFileModel>, HiBobFilesSavingService<HiBobFileModel>>();
            services.AddScoped<IFilesProcessingService, HiBobFilesProcessingService>();
            services.AddScoped<IPdfGenerator, PdfGenerator>();
            services.AddScoped<ITimesheetService, TimesheetService>();
            services.AddScoped<IInvoiceService, InvoiceService>();
            services.AddScoped<IInvoiceService, InvoiceService>();
            services.AddScoped<IUserCheckService, UserCheckService>();
            services.AddScoped<ITokenCheckService, TokenCheckService>();

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "TAIA (in development)", Version = "v1" });
            });

            var mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new CustomerProfile());
                mc.AddProfile(new PositionProfile());
                mc.AddProfile(new PersonProfile());
                mc.AddProfile(new CustomerRateCardProfile());
                mc.AddProfile(new PersonAndProjectProfile());
            });
            IMapper mapper = mappingConfig.CreateMapper();
            services.AddSingleton(mapper);
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILogger<Startup> logger)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "TAIA v1"));
            }
            app.UseMiddleware<UserMiddleware>();
            app.ConfigureExceptionHandler(logger);

            app.UseRouting();
            app.UseCors("Allow-Cross-Origin");

            app.UseHttpsRedirection();
            app.UseAuthorization();

            app.UseEndpoints(endpoints => { endpoints.MapControllers(); });
        }

        private string GetAppValue(string key)
        {
            var section = Configuration.GetSection(key);
            if (section != null)
            {
                return section.Value;
            }

            return string.Empty;
        }

        private void CheckCognitoKeyFile()
        {
            string cognitoIdpLink = Configuration.GetSection("CognitoIdp").Value;
            string pathString = $"{Directory.GetCurrentDirectory()}/keys.json";
            if (!File.Exists(pathString))
            {
                string finalWellKnownLink = cognitoIdpLink + "/.well-known/jwks.json";
                using (WebClient w = new WebClient())
                {
                    w.DownloadFile(finalWellKnownLink,"keys.json");
                }
            }
        }
    }
}