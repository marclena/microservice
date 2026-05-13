using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.FunctionalTests.Infrastructure;
using Xunit;

namespace GtMotive.Estimate.Microservice.FunctionalTests.Specs.Vehicles
{
    public sealed class WhenCreatingVehicle(CompositionRootTestFixture fixture) : FunctionalTestBase(fixture)
    {
        [Fact]
        public async Task ShouldCreateVehicle()
        {
            var input = new CreateVehicleInput
            {
                Plate = "B3302JHT",
                ManufacturedDate = DateTime.UtcNow.AddYears(-1)
            };

            await Fixture.UsingUseCase<CreateVehicleInput>(async useCase =>
            {
                await useCase.Execute(input);
            });

            await Fixture.UsingRepository<IVehicleRepository>(async repository =>
            {
                var vehicle = await repository.GetByPlateAsync("B3302JHT");

                Assert.NotNull(vehicle);
                Assert.Equal("1234ABC", vehicle.Plate);
                Assert.False(vehicle.IsBooked);
            });
        }
    }
}
