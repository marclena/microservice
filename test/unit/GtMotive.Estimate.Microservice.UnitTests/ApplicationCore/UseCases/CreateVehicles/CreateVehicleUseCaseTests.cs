using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Results;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicles;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using Moq;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.ApplicationCore.UseCases.CreateVehicles
{
    /// <summary>
    /// Unit tests for the <see cref="CreateVehicleUseCase"/> class.
    /// </summary>
    public sealed class CreateVehicleUseCaseTests
    {
        /// <summary>
        /// Tests the execution of the use case when the input is valid.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
        [Fact]
        public async Task ExecuteWhenInputIsValidShouldCreateVehicle()
        {
            // Arrange
            var repositoryMock = new Mock<IVehicleRepository>();
            var outputPortMock = new Mock<ICreateVehicleOutputPort>();
            var validatorMock = new Mock<IValidator<CreateVehicleInput>>();

            var input = new CreateVehicleInput
            {
                Plate = "1234ABC",
                ManufacturedDate = DateTime.UtcNow.AddYears(-15)
            };

            validatorMock
                .Setup(v => v.ValidateAsync(input, default))
                .ReturnsAsync(new ValidationResult(new List<ValidationFailure>()));

            var useCase = new CreateVehicleUseCase(
                outputPortMock.Object,
                validatorMock.Object,
                repositoryMock.Object);

            // Act
            await useCase.Execute(input);

            // Assert
            repositoryMock.Verify(
                r => r.AddAsync(It.Is<Vehicle>(v =>
                    v.Plate == input.Plate &&
                    v.ManufacturedDate == input.ManufacturedDate &&
                    !v.IsBooked)),
                Times.Once);

            outputPortMock.Verify(
                o => o.StandardHandle(It.Is<CreateVehicleOutput>(x =>
                    x.Success)),
                Times.Once);
        }
    }
}
