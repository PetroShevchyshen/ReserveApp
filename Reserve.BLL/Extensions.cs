using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Reserve.DAL;

namespace Reserve.BLL;

public static class Extensions
{
    public static void AddBusinessLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDataLayer(configuration);
    }
}