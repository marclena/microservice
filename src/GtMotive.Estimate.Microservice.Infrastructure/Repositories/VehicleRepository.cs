using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using MongoDB.Driver;

namespace GtMotive.Estimate.Microservice.Infrastructure.Repositories
{
    public class VehicleRepository(IMongoDatabase database) : IVehicleRepository
    {
        private readonly IMongoCollection<Vehicle> _vehicles = database?.GetCollection<Vehicle>("vehicles");

        public Task AddAsync(Vehicle vehicle)
        {
            return _vehicles.InsertOneAsync(vehicle);
        }

        public async Task<Vehicle> GetByPlateAsync(string plate)
        {
            return await _vehicles
         .Find(vehicle => vehicle.Plate == plate)
         .FirstOrDefaultAsync();
        }

        public async Task<IReadOnlyCollection<Vehicle>> ListAsync()
        {
            return await _vehicles
        .Find(v => !v.IsBooked)
        .ToListAsync();
        }

        public async Task UpdateAsync(Vehicle vehicle)
        {
            var result = await _vehicles.ReplaceOneAsync(
                v => v.Id == vehicle.Id,
                vehicle);

            if (result.MatchedCount == 0)
            {
                throw new InvalidOperationException("Vehicle not found for update.");
            }
        }
    }
}
