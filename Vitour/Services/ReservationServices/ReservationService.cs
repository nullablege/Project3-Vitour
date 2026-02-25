using AutoMapper;
using MongoDB.Driver;
using Vitour.Dtos.ReservationDtos;
using Vitour.Entities;
using Vitour.Settings;

namespace Vitour.Services.ReservationServices
{
    public class ReservationService : IReservationService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<Tour> _tourCollection;

        public ReservationService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _reservationCollection = database.GetCollection<Reservation>(databaseSettings.ReservationCollectionName);
            _tourCollection = database.GetCollection<Tour>(databaseSettings.TourCollectionName);
            _mapper = mapper;
        }

        public async Task<(bool IsSuccess, string Message)> CreateReservationAsync(CreateReservationDto createReservationDto)
        {
            var tour = await _tourCollection.Find(x => x.TourId == createReservationDto.TourId).FirstOrDefaultAsync();
            if (tour == null)
            {
                return (false, "Tour not found.");
            }

            var personCount = createReservationDto.AdultCount + createReservationDto.YouthCount + createReservationDto.ChildCount;
            if (personCount <= 0)
            {
                return (false, "Person count must be greater than zero.");
            }

            if (tour.Capacity < personCount)
            {
                return (false, "Tour capacity is not enough for this reservation.");
            }

            var reservation = _mapper.Map<Reservation>(createReservationDto);
            reservation.TourTitle = tour.Title;
            reservation.PersonCount = personCount;
            reservation.CreatedDate = DateTime.UtcNow;

            tour.Capacity -= personCount;

            await _tourCollection.FindOneAndReplaceAsync(x => x.TourId == tour.TourId, tour);
            await _reservationCollection.InsertOneAsync(reservation);

            return (true, "Reservation is completed.");
        }

        public async Task<List<ResultReservationDto>> GetAllReservationAsync()
        {
            var values = await _reservationCollection.Find(x => true).SortByDescending(x => x.CreatedDate).ToListAsync();
            return _mapper.Map<List<ResultReservationDto>>(values);
        }

        public async Task<List<ResultReservationDto>> GetReservationsByTourIdAsync(string tourId)
        {
            var values = await _reservationCollection.Find(x => x.TourId == tourId).SortByDescending(x => x.CreatedDate).ToListAsync();
            return _mapper.Map<List<ResultReservationDto>>(values);
        }
    }
}
