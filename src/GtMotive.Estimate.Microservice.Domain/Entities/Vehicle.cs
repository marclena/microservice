using System;

namespace GtMotive.Estimate.Microservice.Domain.Entities
{
    /// <summary>
    /// Represents a vehicle in the system.
    /// </summary>
    public class Vehicle
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Vehicle"/> class.
        /// </summary>
        /// <param name="name">The name of the vehicle.</param>
        /// <param name="model">The model of the vehicle.</param>
        /// <param name="plate">The plate number of the vehicle.</param>
        /// <param name="manufactured">The manufactured date of the vehicle.</param>
        public Vehicle(string name, string model, string plate, DateTime manufactured)
        {
            if (manufactured < DateTime.UtcNow.AddYears(-5))
            {
                throw new ArgumentException("Vehicle cannot be older than 5 years.");
            }

            Id = Guid.NewGuid();
            Name = name;
            Model = model;
            Plate = plate;
            ManufacturedDate = manufactured;
            IsBooked = false;
        }

        /// <summary>
        /// Gets the unique identifier for the vehicle.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Gets the name of the vehicle.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Gets the model of the vehicle.
        /// </summary>
        public string Model { get; private set; }

        /// <summary>
        /// Gets the plate number of the vehicle.
        /// </summary>
        public string Plate { get; private set; }

        /// <summary>
        /// Gets the manufactured date of the vehicle.
        /// </summary>
        public DateTime ManufacturedDate { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the vehicle is currently booked.
        /// </summary>
        public bool IsBooked { get; private set; }

        /// <summary>
        /// Books the vehicle.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when the vehicle is already booked.</exception>
        public void Book()
        {
            if (IsBooked)
            {
                throw new InvalidOperationException("Vehicle is already booked.");
            }

            IsBooked = true;
        }

        /// <summary>
        /// Returns the vehicle.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when the vehicle is not booked.</exception>
        public void Return()
        {
            if (!IsBooked)
            {
                throw new InvalidOperationException("Vehicle is not booked.");
            }

            IsBooked = false;
        }
    }
}
