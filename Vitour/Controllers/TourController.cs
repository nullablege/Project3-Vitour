using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vitour.Dtos.ReservationDtos;
using Vitour.Enums;
using Vitour.Services.CategoryServices;
using Vitour.Services.DestinationServices;
using Vitour.Services.ReservationServices;
using Vitour.Services.ReviewServices;
using Vitour.Services.SearchFormServices;
using Vitour.Services.TourServices;
using Vitour.ViewModels;

namespace Vitour.Controllers
{
    public class TourController : Controller
    {
        private const int PageSize = 6;

        private readonly ITourService _tourService;
        private readonly ICategoryService _categoryService;
        private readonly IDestinationService _destinationService;
        private readonly IReviewService _reviewService;
        private readonly IReservationService _reservationService;
        private readonly ISearchFormService _searchFormService;
        private readonly IStringLocalizer<Vitour.SharedResource> _localizer;
        private readonly IMapper _mapper;

        public TourController(
            ITourService tourService,
            ICategoryService categoryService,
            IDestinationService destinationService,
            IReviewService reviewService,
            IReservationService reservationService,
            ISearchFormService searchFormService,
            IStringLocalizer<Vitour.SharedResource> localizer,
            IMapper mapper)
        {
            _tourService = tourService;
            _categoryService = categoryService;
            _destinationService = destinationService;
            _reviewService = reviewService;
            _reservationService = reservationService;
            _searchFormService = searchFormService;
            _localizer = localizer;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Archive(
            string destinationId,
            string destination,
            string categoryId,
            string type,
            string duration,
            int? guests,
            decimal? minPrice,
            decimal? maxPrice,
            int page = 1)
        {
            var tourDtos = await _tourService.GetAllTourAsync();
            var tours = tourDtos.Where(x => x.IsStatus).ToList();
            var destinations = await _destinationService.GetAllDestinationAsync();
            var categories = await _categoryService.GetAllACategoryAsync();
            var allReviews = await _reviewService.GetAllReviewAsync();
            var searchForms = await _searchFormService.GetAllSearchFormAsync();
            var searchForm = searchForms.FirstOrDefault(x => x.IsStatus) ?? searchForms.FirstOrDefault();
            var destinationDefault = _localizer["SearchForm.DestinationDefault"].Value;
            var typeDefault = _localizer["SearchForm.TypeDefault"].Value;
            var durationDefault = _localizer["SearchForm.DurationDefault"].Value;

            destination = NormalizeOptionalFilter(destination, "Destination", destinationDefault, searchForm?.DestinationDefaultValue, searchForm?.DestinationLabel);
            type = NormalizeOptionalFilter(type, "Booking Type", typeDefault, searchForm?.TypeDefaultValue, searchForm?.TypeLabel);
            duration = NormalizeOptionalFilter(duration, "2-4 days tour", durationDefault, searchForm?.DurationDefaultValue, searchForm?.DurationLabel);
            guests = guests.HasValue && guests.Value > 0 ? guests : null;
            minPrice = minPrice.HasValue && minPrice.Value > 0 ? minPrice : null;
            maxPrice = maxPrice.HasValue && maxPrice.Value > 0 ? maxPrice : null;

            if (!string.IsNullOrWhiteSpace(destinationId))
            {
                tours = tours.Where(x => x.DestinationId == destinationId).ToList();
            }
            else if (!string.IsNullOrWhiteSpace(destination))
            {
                var matchedDestination = destinations.FirstOrDefault(x =>
                    string.Equals(x.DestinationName, destination, StringComparison.OrdinalIgnoreCase));

                if (matchedDestination != null)
                {
                    destinationId = matchedDestination.DestinationId;
                    tours = tours.Where(x => x.DestinationId == matchedDestination.DestinationId).ToList();
                }
                else
                {
                    tours = tours.Where(x =>
                        (!string.IsNullOrWhiteSpace(x.LocationCity) && x.LocationCity.Contains(destination, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrWhiteSpace(x.LocationCountry) && x.LocationCountry.Contains(destination, StringComparison.OrdinalIgnoreCase)))
                        .ToList();
                }
            }

            if (!string.IsNullOrWhiteSpace(categoryId))
            {
                tours = tours.Where(x => x.CategoryId == categoryId).ToList();
            }

            if (!string.IsNullOrWhiteSpace(type))
            {
                tours = tours.Where(x =>
                    (!string.IsNullOrWhiteSpace(x.Badge) && x.Badge.Contains(type, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrWhiteSpace(x.Title) && x.Title.Contains(type, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrWhiteSpace(x.Description) && x.Description.Contains(type, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(duration))
            {
                var numbers = duration.Split(new[] { '-', ' ', '+' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => int.TryParse(x, out var parsed) ? parsed : 0)
                    .Where(x => x > 0)
                    .ToList();

                if (numbers.Count == 1)
                {
                    tours = tours.Where(x => x.DayCount >= numbers[0]).ToList();
                }

                if (numbers.Count >= 2)
                {
                    tours = tours.Where(x => x.DayCount >= numbers[0] && x.DayCount <= numbers[1]).ToList();
                }
            }

            if (guests.HasValue && guests > 0)
            {
                tours = tours.Where(x => x.Capacity >= guests).ToList();
            }

            if (minPrice.HasValue)
            {
                tours = tours.Where(x =>
                    (x.DiscountedPrice > 0 ? x.DiscountedPrice : x.Price) >= minPrice.Value).ToList();
            }

            if (maxPrice.HasValue && maxPrice > 0)
            {
                tours = tours.Where(x =>
                    (x.DiscountedPrice > 0 ? x.DiscountedPrice : x.Price) <= maxPrice.Value).ToList();
            }

            var cards = tours.Select(x =>
            {
                var card = _mapper.Map<TourCardViewModel>(x);
                var reviewCount = allReviews.Count(y => y.TourId == x.TourId);
                card.ReviewCount = reviewCount;
                card.PhotoCount = x.ImageUrls?.Count ?? 0;
                return card;
            }).ToList();

            if (page < 1) page = 1;
            var totalCount = cards.Count;
            var totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
            if (totalPages > 0 && page > totalPages) page = totalPages;
            var pagedCards = cards.Skip((page - 1) * PageSize).Take(PageSize).ToList();

            var model = new TourArchivePageViewModel
            {
                DestinationId = destinationId,
                Destination = destination,
                CategoryId = categoryId,
                Type = type,
                Duration = duration,
                Guests = guests,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Tours = pagedCards,
                Destinations = _mapper.Map<List<DestinationCardViewModel>>(destinations.Where(x => x.DestinationStatus).ToList()),
                Categories = _mapper.Map<List<CategoryListItemViewModel>>(categories.Where(x => x.CategoryStatus).ToList()),
                CurrentPage = page,
                PageSize = PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasPreviousPage = page > 1,
                HasNextPage = page < totalPages
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(string id)
        {
            var tourDto = await _tourService.GetTourByIdAsync(id);
            if (tourDto == null || !tourDto.IsStatus)
            {
                return NotFound();
            }

            var reviews = await _reviewService.GetReviewsByTourIdAsync(id);
            var approvedReviews = reviews
                .Where(x => x.ReviewState == ReviewState.Approved)
                .OrderBy(x => x.Score)
                .ToList();
            var allReviews = await _reviewService.GetAllReviewAsync();

            var tourViewModel = _mapper.Map<TourSingleViewModel>(tourDto);
            tourViewModel.Reviews = _mapper.Map<List<ReviewViewModel>>(approvedReviews);
            tourViewModel.ReviewCount = approvedReviews.Count;

            var allTours = await _tourService.GetAllTourAsync();
            var recentTours = allTours
                .Where(x => x.IsStatus && x.TourId != id)
                .OrderByDescending(x => x.IsFeatured)
                .ThenByDescending(x => x.StarCount)
                .Take(3)
                .Select(x =>
                {
                    var card = _mapper.Map<TourCardViewModel>(x);
                    card.ReviewCount = allReviews.Count(y => y.TourId == x.TourId && y.ReviewState == ReviewState.Approved);
                    card.PhotoCount = x.ImageUrls?.Count ?? 0;
                    return card;
                })
                .ToList();

            var model = new TourDetailPageViewModel
            {
                Tour = tourViewModel,
                ReviewForm = new CreateReviewInputViewModel
                {
                    TourId = id,
                    Score = 1
                },
                ReservationForm = new CreateReservationInputViewModel
                {
                    TourId = id,
                    ReservationDate = DateTime.Today,
                    ReservationTime = "14:00",
                    AdultCount = 1
                },
                RecentTours = recentTours
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(CreateReviewInputViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.TourId))
            {
                return RedirectToAction(nameof(Archive));
            }

            if (string.IsNullOrWhiteSpace(model.NameSurname) || string.IsNullOrWhiteSpace(model.Detail))
            {
                TempData["ReviewMessage"] = _localizer["Tour.Detail.TempDataFillReview"].Value;
                return RedirectToAction(nameof(Detail), new { id = model.TourId });
            }

            var createReviewDto = _mapper.Map<Dtos.ReviewDtos.CreateReviewDto>(model);
            createReviewDto.Score = Math.Clamp(model.Score, 1, 5);
            createReviewDto.ReviewState = ReviewState.Pending;
            await _reviewService.CreateReviewAsync(createReviewDto);

            TempData["ReviewMessage"] = _localizer["Tour.Detail.TempDataReviewSubmitted"].Value;
            return RedirectToAction(nameof(Detail), new { id = model.TourId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reserve(CreateReservationInputViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.TourId))
            {
                return RedirectToAction(nameof(Archive));
            }

            if (string.IsNullOrWhiteSpace(model.NameSurname) || string.IsNullOrWhiteSpace(model.Email))
            {
                TempData["ReservationMessage"] = _localizer["Tour.Detail.TempDataFillReservation"].Value;
                return RedirectToAction(nameof(Detail), new { id = model.TourId });
            }

            var createReservationDto = _mapper.Map<CreateReservationDto>(model);
            var result = await _reservationService.CreateReservationAsync(createReservationDto);

            TempData["ReservationMessage"] = result.Message;
            return RedirectToAction(nameof(Detail), new { id = model.TourId });
        }

        private static string NormalizeOptionalFilter(string value, params string?[] defaults)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var normalizedValue = value.Trim();
            foreach (var defaultValue in defaults)
            {
                if (!string.IsNullOrWhiteSpace(defaultValue) &&
                    string.Equals(normalizedValue, defaultValue.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return string.Empty;
                }
            }

            return normalizedValue;
        }
    }
}
