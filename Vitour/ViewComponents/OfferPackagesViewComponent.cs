using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Vitour.Services.OfferPackageServices;
using Vitour.Services.TourServices;
using Vitour.ViewModels;

namespace Vitour.ViewComponents
{
    public class OfferPackagesViewComponent : ViewComponent
    {
        private readonly IOfferPackageService _offerPackageService;
        private readonly ITourService _tourService;
        private readonly IMapper _mapper;

        public OfferPackagesViewComponent(IOfferPackageService offerPackageService, ITourService tourService, IMapper mapper)
        {
            _offerPackageService = offerPackageService;
            _tourService = tourService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var offerPackages = await _offerPackageService.GetAllOfferPackageAsync();
            var offerPackage = offerPackages.FirstOrDefault(x => x.IsStatus) ?? offerPackages.FirstOrDefault();

            if (offerPackage == null)
            {
                return View(new OfferPackageViewModel());
            }

            var viewModel = _mapper.Map<OfferPackageViewModel>(offerPackage);
            viewModel.Tours = new List<TourCardViewModel>();

            if (offerPackage.TourIds == null || offerPackage.TourIds.Count == 0)
            {
                return View(viewModel);
            }

            var validTourIds = offerPackage.TourIds.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
            if (validTourIds.Count == 0)
            {
                return View(viewModel);
            }

            var tourTasks = validTourIds.Select(_tourService.GetTourByIdAsync);
            var tourDtos = await Task.WhenAll(tourTasks);

            foreach (var tourDto in tourDtos.Where(x => x != null))
            {
                var tourViewModel = _mapper.Map<TourCardViewModel>(tourDto);
                tourViewModel.PhotoCount = tourDto.ImageUrls?.Count ?? 0;
                viewModel.Tours.Add(tourViewModel);
            }

            return View(viewModel);
        }
    }
}
