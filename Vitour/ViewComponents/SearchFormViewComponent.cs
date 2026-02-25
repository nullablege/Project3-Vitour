using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Vitour.Services.DestinationServices;
using Vitour.Services.SearchFormServices;
using Vitour.Services.TourServices;
using Vitour.ViewModels;

namespace Vitour.ViewComponents
{
    public class SearchFormViewComponent : ViewComponent
    {
        private readonly ISearchFormService _searchFormService;
        private readonly ITourService _tourService;
        private readonly IDestinationService _destinationService;
        private readonly IMapper _mapper;

        public SearchFormViewComponent(
            ISearchFormService searchFormService,
            ITourService tourService,
            IDestinationService destinationService,
            IMapper mapper)
        {
            _searchFormService = searchFormService;
            _tourService = tourService;
            _destinationService = destinationService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _searchFormService.GetAllSearchFormAsync();
            var value = values.FirstOrDefault(x => x.IsStatus) ?? values.FirstOrDefault();
            var tours = (await _tourService.GetAllTourAsync()).Where(x => x.IsStatus).ToList();
            var destinations = await _destinationService.GetAllDestinationAsync();

            var destinationLookup = destinations
                .Where(x => !string.IsNullOrWhiteSpace(x.DestinationId) && !string.IsNullOrWhiteSpace(x.DestinationName))
                .GroupBy(x => x.DestinationId, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First().DestinationName, StringComparer.OrdinalIgnoreCase);

            if (value == null)
            {
                var emptyViewModel = new SearchFormViewModel
                {
                    DestinationOptions = new List<string>(),
                    TypeOptions = new List<string>(),
                    DurationOptions = new List<string>(),
                    LanguageOptions = new List<string>(),
                    MonthOptions = new List<string>(),
                    StayDurationOptions = new List<string>(),
                    FacilityOptions = new List<string>()
                };

                emptyViewModel.DestinationOptions = tours
                    .Select(x => !string.IsNullOrWhiteSpace(x.DestinationId) && destinationLookup.TryGetValue(x.DestinationId, out var destinationName)
                        ? destinationName
                        : string.Empty)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(x => x)
                    .ToList();

                emptyViewModel.TypeOptions = tours
                    .Select(x => (x.Badge ?? string.Empty).Trim())
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(x => x)
                    .ToList();

                emptyViewModel.DurationOptions = tours
                    .Where(x => x.DayCount > 0)
                    .Select(x => $"{x.DayCount} days")
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(x => x)
                    .ToList();

                return View(emptyViewModel);
            }

            var viewModel = _mapper.Map<SearchFormViewModel>(value);
            viewModel.DestinationOptions ??= new List<string>();
            viewModel.TypeOptions ??= new List<string>();
            viewModel.DurationOptions ??= new List<string>();
            viewModel.LanguageOptions ??= new List<string>();
            viewModel.MonthOptions ??= new List<string>();
            viewModel.StayDurationOptions ??= new List<string>();
            viewModel.FacilityOptions ??= new List<string>();

            var destinationOptions = tours
                .Select(x => !string.IsNullOrWhiteSpace(x.DestinationId) && destinationLookup.TryGetValue(x.DestinationId, out var destinationName)
                    ? destinationName
                    : string.Empty)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(x => x)
                .ToList();

            if (destinationOptions.Count > 0)
            {
                viewModel.DestinationOptions = destinationOptions;
            }

            var typeOptions = tours
                .Select(x => (x.Badge ?? string.Empty).Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(x => x)
                .ToList();

            if (typeOptions.Count > 0)
            {
                viewModel.TypeOptions = typeOptions;
            }

            var durationOptions = tours
                .Where(x => x.DayCount > 0)
                .Select(x => $"{x.DayCount} days")
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(x => x)
                .ToList();

            if (durationOptions.Count > 0)
            {
                viewModel.DurationOptions = durationOptions;
            }

            return View(viewModel);
        }
    }
}
