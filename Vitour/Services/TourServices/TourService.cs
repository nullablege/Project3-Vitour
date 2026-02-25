using AutoMapper;
using MongoDB.Driver;
using Vitour.Dtos.TourDtos;
using Vitour.Entities;
using Vitour.Settings;

namespace Vitour.Services.TourServices
{
    public class TourService : ITourService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Tour> _tourCollection;
        private readonly IMongoCollection<Destination> _destinationCollection;

        public TourService(IMapper mapper, IDatabaseSettings settings)
        {
            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);
            _tourCollection = database.GetCollection<Tour>(settings.TourCollectionName);
            _destinationCollection = database.GetCollection<Destination>(settings.DestinationCollectionName);
            _mapper = mapper;
        }

        public async Task CreateTourAsync(CreateTourDto createTourDto)
        {
            var value = _mapper.Map<Tour>(createTourDto);
            value.ImageUrls ??= new List<string>();
            value.WhatToExpect ??= new List<string>();
            value.Included ??= new List<string>();
            value.Excluded ??= new List<string>();
            value.Amenities ??= new List<string>();
            value.TourPlan ??= new List<TourPlanDay>();
            value.Pricings ??= new List<TourPricing>();

            await _tourCollection.InsertOneAsync(value);
            await RefreshDestinationTourCountAsync(value.DestinationId);
        }

        public async Task DeleteTourAsync(string id)
        {
            var deletedTour = await _tourCollection.FindOneAndDeleteAsync(x => x.TourId == id);
            if (deletedTour != null)
            {
                await RefreshDestinationTourCountAsync(deletedTour.DestinationId);
            }
        }

        public async Task<List<ResultTourDto>> GetAllTourAsync()
        {
            var values = await _tourCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultTourDto>>(values);
        }

        public async Task<GetTourByIdDto> GetTourByIdAsync(string id)
        {
            var value = await _tourCollection.Find(x => x.TourId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetTourByIdDto>(value);
        }

        public async Task UpdateTourAsync(UpdateTourDto updateTourDto)
        {
            var currentTour = await _tourCollection.Find(x => x.TourId == updateTourDto.TourId).FirstOrDefaultAsync();
            var value = _mapper.Map<Tour>(updateTourDto);
            value.ImageUrls ??= new List<string>();
            value.WhatToExpect ??= new List<string>();
            value.Included ??= new List<string>();
            value.Excluded ??= new List<string>();
            value.Amenities ??= new List<string>();
            value.TourPlan ??= new List<TourPlanDay>();
            value.Pricings ??= new List<TourPricing>();

            await _tourCollection.FindOneAndReplaceAsync(x => x.TourId == updateTourDto.TourId, value);

            if (currentTour != null && currentTour.DestinationId != value.DestinationId)
            {
                await RefreshDestinationTourCountAsync(currentTour.DestinationId);
            }

            await RefreshDestinationTourCountAsync(value.DestinationId);
        }

        private async Task RefreshDestinationTourCountAsync(string destinationId)
        {
            if (string.IsNullOrWhiteSpace(destinationId))
            {
                return;
            }

            var tourCount = (int)await _tourCollection.CountDocumentsAsync(x => x.DestinationId == destinationId && x.IsStatus);
            var destination = await _destinationCollection.Find(x => x.DestinationId == destinationId).FirstOrDefaultAsync();
            if (destination == null)
            {
                return;
            }

            destination.DestinationTourCount = tourCount;
            await _destinationCollection.FindOneAndReplaceAsync(x => x.DestinationId == destinationId, destination);
        }
    }
}
