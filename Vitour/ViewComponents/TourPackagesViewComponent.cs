using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Vitour.Dtos.TourDtos;
using Vitour.Services.TourPackagesSectionServices;
using Vitour.Services.TourServices;
using Vitour.ViewModels;

namespace Vitour.ViewComponents
{
    public class TourPackagesViewComponent : ViewComponent
    {
        private readonly ITourPackagesSectionService _tourPackagesSectionService;
        private readonly ITourService _tourService;
        private readonly IMapper _mapper;

        public TourPackagesViewComponent(ITourPackagesSectionService tourPackagesSectionService, ITourService tourService, IMapper mapper)
        {
            _tourPackagesSectionService = tourPackagesSectionService;
            _tourService = tourService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var sections = await _tourPackagesSectionService.GetAllTourPackagesSectionAsync();
            var section = sections.FirstOrDefault(x => x.IsStatus) ?? sections.FirstOrDefault();

            if (section == null)
            {
                return View(new TourPackagesViewModel
                {
                    TabNames = new List<string>(),
                    TourIds = new List<string>(),
                    Tabs = new List<TourPackagesTabViewModel>()
                });
            }

            var viewModel = _mapper.Map<TourPackagesViewModel>(section);
            viewModel.TabNames ??= new List<string>();
            viewModel.TourIds ??= new List<string>();
            viewModel.Tabs = new List<TourPackagesTabViewModel>();

            var tours = new List<GetTourByIdDto>();

            if (viewModel.TourIds.Count > 0)
            {
                var validTourIds = viewModel.TourIds.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
                var tasks = validTourIds.Select(_tourService.GetTourByIdAsync);
                var tourDtos = await Task.WhenAll(tasks);
                tours = tourDtos.Where(x => x != null && x.IsStatus).ToList();
            }
            else
            {
                var resultTours = await _tourService.GetAllTourAsync();
                var activeTours = resultTours.Where(x => x.IsStatus).ToList();
                if (activeTours.Count > 0)
                {
                    var tasks = activeTours.Select(x => _tourService.GetTourByIdAsync(x.TourId));
                    var tourDtos = await Task.WhenAll(tasks);
                    tours = tourDtos.Where(x => x != null && x.IsStatus).ToList();
                }
            }

            var groupedTours = tours
                .GroupBy(x => string.IsNullOrWhiteSpace(x.LocationCity) ? "General" : x.LocationCity)
                .ToDictionary(x => x.Key, x => x.ToList());

            var tabNames = viewModel.TabNames.Count > 0
                ? viewModel.TabNames.Where(x => !string.IsNullOrWhiteSpace(x)).ToList()
                : groupedTours.Keys.ToList();

            var maxTourCountPerTab = viewModel.MaxTourCountPerTab <= 0 ? 8 : viewModel.MaxTourCountPerTab;

            foreach (var tabName in tabNames)
            {
                groupedTours.TryGetValue(tabName, out var tabTours);
                tabTours ??= new List<GetTourByIdDto>();

                var cards = tabTours
                    .Take(maxTourCountPerTab)
                    .Select(x =>
                    {
                        var card = _mapper.Map<TourCardViewModel>(x);
                        card.PhotoCount = x.ImageUrls?.Count ?? 0;
                        return card;
                    })
                    .ToList();

                viewModel.Tabs.Add(new TourPackagesTabViewModel
                {
                    TabName = tabName,
                    Tours = cards
                });
            }

            return View(viewModel);
        }
    }
}
