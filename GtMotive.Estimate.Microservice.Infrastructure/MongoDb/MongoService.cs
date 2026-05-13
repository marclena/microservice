using GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace GtMotive.Estimate.Microservice.Infrastructure.MongoDb
{
    public class MongoService
    {
        public MongoService(IOptions<MongoDbSettings> options)
        {
            RegisterBsonClasses();
            MongoClient = new MongoClient(options.Value.ConnectionString);
        }

        public MongoClient MongoClient { get; }

        private static void RegisterBsonClasses()
        {
            try
            {
                BsonSerializer.RegisterSerializer(
                    new GuidSerializer(GuidRepresentation.Standard));
            }
            catch (BsonSerializationException)
            {
                // already registered → ignore
            }
        }
    }
}
