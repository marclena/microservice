using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using MongoDB.Driver;

namespace GtMotive.Estimate.Microservice.Infrastructure.Repositories
{
    public class RentingRepository(IMongoDatabase database) : IRentingRepository
    {
        private readonly IMongoCollection<Renting> _rentings = database?.GetCollection<Renting>("rentings");

        public async Task<bool> HasActiveRentingForCustomerAsync(string customerId)
        {
            return await _rentings
                .Find(x => x.UserID == customerId && x.ReturnedAt == null)
                .AnyAsync();
        }

        public Task AddAsync(Renting renting)
        {
            return _rentings.InsertOneAsync(renting);
        }

        public async Task UpdateAsync(Renting renting)
        {
            var result = await _rentings.ReplaceOneAsync(
                r => r.VehicleId == renting.VehicleId,
                renting);
            if (result.MatchedCount == 0)
            {
                throw new InvalidOperationException("Renting not found for update.");
            }
        }

        public async Task<Renting> GetActiveByVehicleIdAsync(Guid vehicleId)
        {
            return await _rentings
        .Find(r => r.VehicleId == vehicleId && r.ReturnedAt == null)
        .FirstOrDefaultAsync();
        }
    }
}
