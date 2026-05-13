using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Entities;

namespace GtMotive.Estimate.Microservice.Domain.Interfaces
{
    /// <summary>
    /// Repository interface for renting operations. This interface abstracts the data access layer for booking-related operations, allowing for flexibility in the underlying data storage implementation.
    /// </summary>
    public interface IRentingRepository
    {
        /// <summary>
        /// Checks if a customer has an active renting.
        /// </summary>
        /// <param name="customerId">The ID of the customer.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a boolean indicating whether the customer has an active renting.</returns>
        Task<bool> HasActiveRentingForCustomerAsync(string customerId);

        /// <summary>
        /// Adds a new renting record.
        /// </summary>
        /// <param name="renting">The renting entity to add.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task AddAsync(Renting renting);

        /// <summary>
        /// Updates an existing renting record.
        /// </summary>
        /// <param name="renting">The renting entity to update.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task UpdateAsync(Renting renting);

        /// <summary>
        /// Gets the active renting for a specific vehicle.
        /// </summary>
        /// <param name="vehicleId">The ID of the vehicle.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task<Renting> GetActiveByVehicleIdAsync(Guid vehicleId);
    }
}
