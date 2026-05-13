using System;

namespace GtMotive.Estimate.Microservice.Domain.Entities
{
    /// <summary>
    /// Represents a Renting in the system.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="Renting"/> class.
    /// </remarks>
    /// <param name="vehicleID">The ID of the vehicle.</param>
    /// <param name="userID">The ID of the user.</param>
    public class Renting(Guid vehicleID, string userID)
    {
        /// <summary>
        /// Gets the unique identifier for the renting.
        /// </summary>
        public Guid Id { get; private set; } = Guid.NewGuid();

        /// <summary>
        /// Gets the unique identifier for the vehicle.
        /// </summary>
        public Guid VehicleId { get; private set; } = vehicleID;

        /// <summary>
        /// Gets the name of the vehicle.
        /// </summary>
        public string UserID { get; private set; } = userID;

        /// <summary>
        /// Gets a value indicating whether the renting is active.
        /// </summary>
        public bool IsActive => ReturnedAt == null;

        /// <summary>
        /// Gets the date and time when the renting was booked.
        /// </summary>
        public DateTime BookedAt { get; private set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets the date and time when the renting was returned.
        /// </summary>
        public DateTime? ReturnedAt { get; private set; }

        /// <summary>
        /// Marks the renting as returned.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when the renting has already been returned.</exception>
        public void Return()
        {
            if (ReturnedAt != null)
            {
                throw new InvalidOperationException("Renting already returned.");
            }

            ReturnedAt = DateTime.UtcNow;
        }
    }
}
