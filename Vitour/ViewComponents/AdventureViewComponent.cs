using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Vitour.Dtos.TourDtos;
using Vitour.Services.AdventureServices;
using Vitour.Services.TourServices;
using Vitour.ViewModels;

namespace Vitour.ViewComponents
{
    public class AdventureViewComponent : ViewComponent
    {
        private readonly IAdventureService _adventureService;
        private readonly ITourService _tourService;
        private readonly IMapper _mapper;

        public AdventureViewComponent(IAdventureService adventureService, ITourService tourService, IMapper mapper)
        {
            _adventureService = adventureService;
            _tourService = tourService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _adventureService.GetAllAdventureAsync();
            var tours = await _tourService.GetAllTourAsync();
            var fixedSlots = new List<(string Type, string Location, string ImageUrl)>
            {
                ("Glacier Trekking", "Patagonia, Argentina", "/assets/images/page/adventure1.jpg"),
                ("Bungee Jumping", "Queenstown, New Zealand", "/assets/images/page/adventure2.jpg"),
                ("Wildlife Safari", "Serengeti, Tanzania", "/assets/images/page/adventure3.jpg"),
                ("Northern Lights", "Iceland", "/assets/images/page/adventure4.jpg")
            };

            var tourLookup = tours
                .Where(x => !string.IsNullOrWhiteSpace(x.TourId))
                .GroupBy(x => x.TourId, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);

            var fallbackTour = tours
                .Where(x => x.IsStatus)
                .OrderBy(x => x.Title)
                .FirstOrDefault()
                ?? tours.OrderBy(x => x.Title).FirstOrDefault();

            var viewModel = new List<AdventureElementViewModel>();

            foreach (var slot in fixedSlots)
            {
                var source = values.FirstOrDefault(x =>
                                 x.AdventureElementStatus && string.Equals(x.AdventureElementType, slot.Type, StringComparison.OrdinalIgnoreCase))
                             ?? values.FirstOrDefault(x =>
                                 string.Equals(x.AdventureElementType, slot.Type, StringComparison.OrdinalIgnoreCase));

                var item = source == null
                    ? new AdventureElementViewModel
                    {
                        AdventureElementType = slot.Type,
                        AdventureElementLocation = slot.Location,
                        AdventureElementTourCount = 1,
                        AdventureElementPrice = 0,
                        ImageUrl = slot.ImageUrl,
                        AdventureElementUrl = string.Empty,
                        TourId = fallbackTour?.TourId ?? string.Empty
                    }
                    : _mapper.Map<AdventureElementViewModel>(source);

                if (string.IsNullOrWhiteSpace(item.TourId) || !tourLookup.TryGetValue(item.TourId, out var selectedTour))
                {
                    selectedTour = fallbackTour;
                    if (selectedTour != null)
                    {
                        item.TourId = selectedTour.TourId;
                    }
                }

                item.AdventureElementType = slot.Type;
                item.AdventureElementTourCount = item.AdventureElementTourCount <= 0 ? 1 : item.AdventureElementTourCount;
                item.AdventureElementUrl = string.IsNullOrWhiteSpace(item.AdventureElementUrl) ? string.Empty : item.AdventureElementUrl;

                if (selectedTour != null)
                {
                    item.AdventureElementLocation = BuildAdventureLocation(selectedTour, slot.Location);
                    item.ImageUrl = string.IsNullOrWhiteSpace(selectedTour.CoverImageUrl) ? slot.ImageUrl : selectedTour.CoverImageUrl;
                    var price = selectedTour.DiscountedPrice > 0 ? selectedTour.DiscountedPrice : selectedTour.Price;
                    item.AdventureElementPrice = (int)price;
                }
                else
                {
                    item.AdventureElementLocation = string.IsNullOrWhiteSpace(item.AdventureElementLocation) ? slot.Location : item.AdventureElementLocation;
                    item.ImageUrl = string.IsNullOrWhiteSpace(item.ImageUrl) ? slot.ImageUrl : item.ImageUrl;
                    item.AdventureElementPrice = item.AdventureElementPrice <= 0 ? 0 : item.AdventureElementPrice;
                }

                viewModel.Add(item);
            }

            return View(viewModel);
        }

        private static string BuildAdventureLocation(ResultTourDto tour, string fallbackLocation)
        {
            var city = string.IsNullOrWhiteSpace(tour.LocationCity) ? string.Empty : tour.LocationCity.Trim();
            var country = string.IsNullOrWhiteSpace(tour.LocationCountry) ? string.Empty : tour.LocationCountry.Trim();

            if (!string.IsNullOrWhiteSpace(city) && !string.IsNullOrWhiteSpace(country))
            {
                return $"{city}, {country}";
            }

            if (!string.IsNullOrWhiteSpace(country))
            {
                return country;
            }

            if (!string.IsNullOrWhiteSpace(city))
            {
                return city;
            }

            if (!string.IsNullOrWhiteSpace(tour.Title))
            {
                return tour.Title;
            }

            return fallbackLocation;
        }
    }
}
