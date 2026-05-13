using System.Collections.Generic;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Entities;

namespace GtMotive.Estimate.Microservice.Domain.Interfaces
{
    /// <summary>
    /// Repository interface for renting operations. This interface abstracts the data access layer for booking-related operations, allowing for flexibility in the underlying data storage implementation.
    /// </summary>
    public interface IVehicleRepository
    {
        /// <summary>
        /// Adds a new vehicle to the repository.
        /// </summary>
        /// <param name="vehicle">The vehicle entity to add.</param>
        /// <returns>A task that represents the asynchronous operation. </returns>
        Task AddAsync(Vehicle vehicle);

        /// <summary>
        /// Retrieves a list of all vehicles in the repository.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains a read-only collection of vehicles.</returns>
        Task<IReadOnlyCollection<Vehicle>> ListAsync();

        /// <summary>
        /// Retrieves a vehicle by its unique identifier.
        /// </summary>
        /// <param name="plate">The unique identifier of the vehicle.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the vehicle if found; otherwise, null.</returns>
        Task<Vehicle> GetByPlateAsync(string plate);

        /// <summary>
        /// Updates an existing vehicle in the repository.
        /// </summary>
        /// <param name="vehicle">The vehicle entity to update.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task UpdateAsync(Vehicle vehicle);
    }
}
