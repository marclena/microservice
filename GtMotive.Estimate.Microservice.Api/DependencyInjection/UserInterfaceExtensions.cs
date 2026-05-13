using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicles;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ListVehicles;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicles;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicles;
using Microsoft.Extensions.DependencyInjection;

namespace GtMotive.Estimate.Microservice.Api.DependencyInjection
{
    public static class UserInterfaceExtensions
    {
        public static IServiceCollection AddPresenters(this IServiceCollection services)
        {
            services.AddScoped<CreateVehiclePresenter>();
            services.AddScoped<RentVehiclePresenter>();
            services.AddScoped<ReturnVehiclePresenter>();
            services.AddScoped<ListVehiclePresenter>();

            services.AddScoped<ICreateVehicleOutputPort>(sp =>
                sp.GetRequiredService<CreateVehiclePresenter>());

            services.AddScoped<IRentVehicleOutputPort>(sp =>
                sp.GetRequiredService<RentVehiclePresenter>());

            services.AddScoped<IReturnVehicleOutputPort>(sp =>
                sp.GetRequiredService<ReturnVehiclePresenter>());

            services.AddScoped<IListVehicleOutputPort>(sp =>
               sp.GetRequiredService<ListVehiclePresenter>());
            return services;
        }
    }
}
