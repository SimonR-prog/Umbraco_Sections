using Microsoft.Data.SqlClient;
using NPoco;
using Umbraco_Sections.Data;
using Umbraco_Sections.Data.Interfaces;
using Umbraco_Sections.Models.Settings;
using Umbraco_Sections.Services;
using Umbraco_Sections.Services.Interfaces;

namespace Umbraco_Sections.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddSectionServices(this IServiceCollection services, IConfiguration configuration)
    {
        //Mailjet:
        services
            .AddOptions<MailjetSettings>()
            .Bind(configuration.GetSection("Mailjet"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddScoped<IContactMailjetService, ContactMailjetService>();


        //Contact:
        services.AddScoped<IEncryptionService, EncryptionService>();
        services.AddScoped<IContactTableCreatingService, ContactTableCreatingService>();
        services.AddScoped<IContactService, ContactService>();

        services.AddScoped(typeof(BaseRepository<>));
        services.AddScoped<IContactRepository, ContactRepository>();

        //IDatabase:
        services.AddScoped<IDatabase>(sp =>
        {
            var connectionString = configuration.GetConnectionString("umbracoDbDSN");

            return new Database(connectionString, DatabaseType.SqlServer2012, SqlClientFactory.Instance);
        });
    }
}
