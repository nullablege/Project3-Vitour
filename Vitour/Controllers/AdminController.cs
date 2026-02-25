using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Vitour.Dtos.ActivityDtos;
using Vitour.Dtos.AdventureDtos;
using Vitour.Dtos.BannerContactDtos;
using Vitour.Dtos.BlogPostDtos;
using Vitour.Dtos.BrandDtos;
using Vitour.Dtos.CounterStatsDtos;
using Vitour.Dtos.DestinationDtos;
using Vitour.Dtos.HeroSliderDtos;
using Vitour.Dtos.OfferPackageDtos;
using Vitour.Dtos.SocialMediaDtos;
using Vitour.Dtos.TestimonialDtos;
using Vitour.Dtos.TourDtos;
using Vitour.Enums;
using Vitour.Services.ActivityServices;
using Vitour.Services.AdventureServices;
using Vitour.Services.BannerContactServices;
using Vitour.Services.BlogPostServices;
using Vitour.Services.BrandServices;
using Vitour.Services.CategoryServices;
using Vitour.Services.CounterStatsServices;
using Vitour.Services.DestinationServices;
using Vitour.Services.HeroSliderServices;
using Vitour.Services.OfferPackageServices;
using Vitour.Services.ReservationServices;
using Vitour.Services.ReviewServices;
using Vitour.Services.SocialMediaServices;
using Vitour.Services.TestimonialServices;
using Vitour.Services.TourServices;
using Vitour.ViewModels;

namespace Vitour.Controllers
{
    public class AdminController : Controller
    {
        private readonly IActivityService _activityService;
        private readonly IAdventureService _adventureService;
        private readonly IBannerContactService _bannerContactService;
        private readonly IBlogPostService _blogPostService;
        private readonly IBrandService _brandService;
        private readonly ICategoryService _categoryService;
        private readonly ICounterStatsService _counterStatsService;
        private readonly IDestinationService _destinationService;
        private readonly IHeroSliderService _heroSliderService;
        private readonly IOfferPackageService _offerPackageService;
        private readonly IReservationService _reservationService;
        private readonly IReviewService _reviewService;
        private readonly ISocialMediaService _socialMediaService;
        private readonly ITestimonialService _testimonialService;
        private readonly ITourService _tourService;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private static readonly List<(string Subject, string Title, string Section1, string Section2, string ImageUrl)> FixedActivitySlots = new()
        {
            ("Outdoor", "Mountain Hiking", "Add outdoor activity details.", "Add outdoor activity extra details.", "/assets/images/page/activities1.jpg"),
            ("Water Sports", "Scuba Diving", "Add water sports details.", "Add water sports extra details.", "/assets/images/page/activities2.jpg"),
            ("Aerial", "Hot Air Ballooning", "Add aerial activity details.", "Add aerial activity extra details.", "/assets/images/page/activities3.jpg"),
            ("Cultural", "Local Cooking Class", "Add cultural activity details.", "Add cultural activity extra details.", "/assets/images/page/activities4.jpg"),
            ("Adventure", "Desert Safari", "Add adventure activity details.", "Add adventure activity extra details.", "/assets/images/page/activities5.jpg"),
            ("Nature", "Wildlife Safari", "Add nature activity details.", "Add nature activity extra details.", "/assets/images/page/activities6.jpg")
        };
        private static readonly List<(string Type, string Location, string ImageUrl)> FixedAdventureSlots = new()
        {
            ("Glacier Trekking", "Patagonia, Argentina", "/assets/images/page/adventure1.jpg"),
            ("Bungee Jumping", "Queenstown, New Zealand", "/assets/images/page/adventure2.jpg"),
            ("Wildlife Safari", "Serengeti, Tanzania", "/assets/images/page/adventure3.jpg"),
            ("Northern Lights", "Iceland", "/assets/images/page/adventure4.jpg")
        };
        private const string StaticOfferPackageSubtitle = "Explore the world";
        private const string StaticOfferPackageTitle = "Amazing Featured Tour Package the world";
        private const string StaticOfferPackageDescription = "Welcome to our Print 128 website! We are a professional company that offers a wide range of printing";
        private const string StaticOfferPackageButtonText = "Explore More";
        private const string StaticBannerContactSubtitle = "Explore the world";
        private const string StaticBannerContactTitle = "Ready to travel with real adventure & enjoy natural";

        public AdminController(
            IActivityService activityService,
            IAdventureService adventureService,
            IBannerContactService bannerContactService,
            IBlogPostService blogPostService,
            IBrandService brandService,
            ICategoryService categoryService,
            ICounterStatsService counterStatsService,
            IDestinationService destinationService,
            IHeroSliderService heroSliderService,
            IOfferPackageService offerPackageService,
            IReservationService reservationService,
            IReviewService reviewService,
            ISocialMediaService socialMediaService,
            ITestimonialService testimonialService,
            ITourService tourService,
            IMapper mapper,
            IStringLocalizer<SharedResource> localizer)
        {
            _activityService = activityService;
            _adventureService = adventureService;
            _bannerContactService = bannerContactService;
            _blogPostService = blogPostService;
            _brandService = brandService;
            _categoryService = categoryService;
            _counterStatsService = counterStatsService;
            _destinationService = destinationService;
            _heroSliderService = heroSliderService;
            _offerPackageService = offerPackageService;
            _reservationService = reservationService;
            _reviewService = reviewService;
            _socialMediaService = socialMediaService;
            _testimonialService = testimonialService;
            _tourService = tourService;
            _mapper = mapper;
            _localizer = localizer;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var tours = await _tourService.GetAllTourAsync();
            var blogs = await _blogPostService.GetAllBlogPostAsync();
            var reservations = await _reservationService.GetAllReservationAsync();
            var reviews = await _reviewService.GetAllReviewAsync();
            var brands = await _brandService.GetAllBrandAsync();
            var destinations = await _destinationService.GetAllDestinationAsync();

            var model = new AdminDashboardViewModel
            {
                TotalTourCount = tours.Count,
                TotalBlogCount = blogs.Count,
                TotalReservationCount = reservations.Count,
                PendingReviewCount = reviews.Count(x => x.ReviewState == ReviewState.Pending),
                TotalBrandCount = brands.Count,
                TotalDestinationCount = destinations.Count
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Activities()
        {
            var activities = await EnsureActivitySlotsAsync();
            return View(activities);
        }

        [HttpGet]
        public async Task<IActionResult> ActivityEdit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return RedirectToAction(nameof(Activities));
            }

            var activity = await _activityService.GetActivityById(id);
            if (activity == null)
            {
                return RedirectToAction(nameof(Activities));
            }

            if (!FixedActivitySlots.Any(x => string.Equals(x.Subject, activity.ActivitiesSubject, StringComparison.OrdinalIgnoreCase)))
            {
                return RedirectToAction(nameof(Activities));
            }

            var model = new UpdateActivityDto
            {
                ActivityId = activity.ActivityId,
                ActivitiesSubject = activity.ActivitiesSubject,
                ActivitiesTitle = activity.ActivitiesTitle,
                ActivitiesSection1 = activity.ActivitiesSection1,
                ActivitiesSection2 = activity.ActivitiesSection2,
                ActivitiesImageUrl = activity.ActivitiesImageUrl,
                ActivitiesStatus = activity.ActivitiesStatus
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActivityEdit(UpdateActivityDto model)
        {
            if (string.IsNullOrWhiteSpace(model.ActivityId))
            {
                return RedirectToAction(nameof(Activities));
            }

            var currentActivity = await _activityService.GetActivityById(model.ActivityId);
            if (currentActivity == null)
            {
                return RedirectToAction(nameof(Activities));
            }

            if (!FixedActivitySlots.Any(x => string.Equals(x.Subject, currentActivity.ActivitiesSubject, StringComparison.OrdinalIgnoreCase)))
            {
                return RedirectToAction(nameof(Activities));
            }

            model.ActivitiesSubject = currentActivity.ActivitiesSubject;
            model.ActivitiesTitle = string.IsNullOrWhiteSpace(model.ActivitiesTitle)
                ? currentActivity.ActivitiesTitle
                : model.ActivitiesTitle;
            model.ActivitiesSection1 ??= string.Empty;
            model.ActivitiesSection2 ??= string.Empty;
            model.ActivitiesImageUrl = string.IsNullOrWhiteSpace(model.ActivitiesImageUrl)
                ? currentActivity.ActivitiesImageUrl
                : model.ActivitiesImageUrl;

            await _activityService.UpdateActivityAsync(model);
            return RedirectToAction(nameof(Activities));
        }

        [HttpGet]
        public async Task<IActionResult> Adventures()
        {
            var adventures = await EnsureAdventureSlotsAsync();
            var model = await BuildAdventureListItemsAsync(adventures);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> AdventureCreate()
        {
            var model = new AdminAdventureFormViewModel
            {
                AdventureElementType = FixedAdventureSlots.First().Type,
                AdventureElementLocation = FixedAdventureSlots.First().Location,
                ImageUrl = FixedAdventureSlots.First().ImageUrl,
                AdventureElementUrl = string.Empty,
                AdventureElementTourCount = 1,
                AdventureElementPrice = 0,
                AdventureElementStatus = true,
                TourOptions = await BuildTourOptionsAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdventureCreate(AdminAdventureFormViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.TourId))
            {
                ModelState.AddModelError(nameof(model.TourId), "Tour selection is required.");
            }

            var selectedTour = string.IsNullOrWhiteSpace(model.TourId) ? null : await _tourService.GetTourByIdAsync(model.TourId);
            if (!string.IsNullOrWhiteSpace(model.TourId) && selectedTour == null)
            {
                ModelState.AddModelError(nameof(model.TourId), "Selected tour could not be found.");
            }

            var fixedSlot = FixedAdventureSlots.FirstOrDefault(x =>
                string.Equals(x.Type, model.AdventureElementType, StringComparison.OrdinalIgnoreCase));
            if (string.IsNullOrWhiteSpace(fixedSlot.Type))
            {
                ModelState.AddModelError(nameof(model.AdventureElementType), "Selected adventure type is invalid.");
            }

            if (!ModelState.IsValid)
            {
                model.TourOptions = await BuildTourOptionsAsync();
                return View(model);
            }

            var existingAdventure = (await _adventureService.GetAllAdventureAsync())
                .FirstOrDefault(x => string.Equals(x.AdventureElementType, fixedSlot.Type, StringComparison.OrdinalIgnoreCase));

            if (existingAdventure != null && !string.IsNullOrWhiteSpace(existingAdventure.AdventureElementId))
            {
                var updateDto = new UpdateAdventureDto
                {
                    AdventureElementId = existingAdventure.AdventureElementId,
                    AdventureElementLocation = string.IsNullOrWhiteSpace(model.AdventureElementLocation)
                        ? fixedSlot.Location
                        : model.AdventureElementLocation,
                    AdventureElementTourCount = model.AdventureElementTourCount <= 0 ? 1 : model.AdventureElementTourCount,
                    AdventureElementPrice = model.AdventureElementPrice,
                    ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? fixedSlot.ImageUrl : model.ImageUrl,
                    AdventureElementUrl = model.AdventureElementUrl ?? string.Empty,
                    AdventureElementType = fixedSlot.Type,
                    TourId = model.TourId,
                    AdventureElementStatus = model.AdventureElementStatus
                };

                await FillAdventureTourDataAsync(updateDto);
                await _adventureService.UpdateAdventureAsync(updateDto);
            }
            else
            {
                var createDto = new CreateAdventureDto
                {
                    AdventureElementLocation = string.IsNullOrWhiteSpace(model.AdventureElementLocation)
                        ? fixedSlot.Location
                        : model.AdventureElementLocation,
                    AdventureElementTourCount = model.AdventureElementTourCount <= 0 ? 1 : model.AdventureElementTourCount,
                    AdventureElementPrice = model.AdventureElementPrice,
                    ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? fixedSlot.ImageUrl : model.ImageUrl,
                    AdventureElementUrl = model.AdventureElementUrl ?? string.Empty,
                    AdventureElementType = fixedSlot.Type,
                    TourId = model.TourId,
                    AdventureElementStatus = model.AdventureElementStatus
                };

                await FillAdventureTourDataAsync(createDto);
                await _adventureService.CreateAdventureAsync(createDto);
            }

            return RedirectToAction(nameof(Adventures));
        }

        [HttpGet]
        public async Task<IActionResult> AdventureEdit(string id)
        {
            var adventure = await _adventureService.GetAdventureByIdAsync(id);
            if (adventure == null)
            {
                return RedirectToAction(nameof(Adventures));
            }

            if (!FixedAdventureSlots.Any(x => string.Equals(x.Type, adventure.AdventureElementType, StringComparison.OrdinalIgnoreCase)))
            {
                return RedirectToAction(nameof(Adventures));
            }

            var model = new AdminAdventureFormViewModel
            {
                AdventureElementId = adventure.AdventureElementId,
                AdventureElementLocation = adventure.AdventureElementLocation,
                AdventureElementTourCount = adventure.AdventureElementTourCount,
                AdventureElementPrice = adventure.AdventureElementPrice,
                ImageUrl = adventure.ImageUrl,
                AdventureElementUrl = adventure.AdventureElementUrl,
                AdventureElementType = adventure.AdventureElementType,
                TourId = adventure.TourId,
                AdventureElementStatus = adventure.AdventureElementStatus,
                TourOptions = await BuildTourOptionsAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdventureEdit(AdminAdventureFormViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.TourId))
            {
                ModelState.AddModelError(nameof(model.TourId), "Tour selection is required.");
            }

            var selectedTour = string.IsNullOrWhiteSpace(model.TourId) ? null : await _tourService.GetTourByIdAsync(model.TourId);
            if (!string.IsNullOrWhiteSpace(model.TourId) && selectedTour == null)
            {
                ModelState.AddModelError(nameof(model.TourId), "Selected tour could not be found.");
            }

            if (!ModelState.IsValid)
            {
                model.TourOptions = await BuildTourOptionsAsync();
                return View(model);
            }

            var currentAdventure = await _adventureService.GetAdventureByIdAsync(model.AdventureElementId);
            if (currentAdventure == null)
            {
                return RedirectToAction(nameof(Adventures));
            }

            if (!FixedAdventureSlots.Any(x => string.Equals(x.Type, currentAdventure.AdventureElementType, StringComparison.OrdinalIgnoreCase)))
            {
                return RedirectToAction(nameof(Adventures));
            }

            var updateDto = new UpdateAdventureDto
            {
                AdventureElementId = currentAdventure.AdventureElementId,
                AdventureElementLocation = model.AdventureElementLocation,
                AdventureElementTourCount = model.AdventureElementTourCount <= 0 ? 1 : model.AdventureElementTourCount,
                AdventureElementPrice = model.AdventureElementPrice,
                ImageUrl = model.ImageUrl,
                AdventureElementUrl = model.AdventureElementUrl,
                AdventureElementType = currentAdventure.AdventureElementType,
                TourId = model.TourId,
                AdventureElementStatus = model.AdventureElementStatus
            };

            await FillAdventureTourDataAsync(updateDto);
            await _adventureService.UpdateAdventureAsync(updateDto);
            return RedirectToAction(nameof(Adventures));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdventureDelete(string id)
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                await _adventureService.DeleteAdventureAsync(id);
            }

            return RedirectToAction(nameof(Adventures));
        }

        [HttpGet]
        public async Task<IActionResult> BannerContact()
        {
            var bannerContacts = await _bannerContactService.GetAllBannerContactAsync();
            var banner = bannerContacts.FirstOrDefault(x => x.IsStatus) ?? bannerContacts.FirstOrDefault();

            if (banner == null)
            {
                await _bannerContactService.CreateBannerContactAsync(new CreateBannerContactDto
                {
                    Subtitle = StaticBannerContactSubtitle,
                    Title = StaticBannerContactTitle,
                    VideoUrl = "https://www.youtube.com/watch?v=n9LgeoJE4EI",
                    ContactEmail = "info@vitour.com",
                    ImageUrl = "/vitour/assets/images/page/ewewe1.png",
                    MaskImageUrl = "/vitour/assets/images/page/vector2.png",
                    IsStatus = true
                });
                bannerContacts = await _bannerContactService.GetAllBannerContactAsync();
                banner = bannerContacts.FirstOrDefault();
            }

            var model = _mapper.Map<UpdateBannerContactDto>(banner);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BannerContact(UpdateBannerContactDto model)
        {
            model.Subtitle = StaticBannerContactSubtitle;
            model.Title = StaticBannerContactTitle;
            await _bannerContactService.UpdateBannerContactAsync(model);
            return RedirectToAction(nameof(BannerContact));
        }

        [HttpGet]
        public async Task<IActionResult> Blogs()
        {
            var blogs = await _blogPostService.GetAllBlogPostAsync();
            return View(blogs.OrderByDescending(x => x.BlogDate).ToList());
        }

        [HttpGet]
        public async Task<IActionResult> BlogCreate()
        {
            var model = new AdminBlogFormViewModel
            {
                BlogDate = DateTime.Today,
                BlogStatus = true,
                ReadMinute = 3,
                Categories = await BuildCategoryOptionsAsync()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BlogCreate(AdminBlogFormViewModel model)
        {
            var blogCategory = await GetCategoryNameAsync(model.CategoryId);
            var blogUrl = string.IsNullOrWhiteSpace(model.BlogUrl)
                ? "/" + BuildSlug(model.BlogTitle)
                : model.BlogUrl;

            var dto = new CreateBlogPostDto
            {
                CategoryId = model.CategoryId,
                BlogCategory = blogCategory,
                BlogUrl = blogUrl,
                BlogTitle = model.BlogTitle,
                BlogShortDescription = model.BlogShortDescription,
                BlogContent = model.BlogContent,
                BlogTags = SplitCommaOrLine(model.BlogTagsText),
                ReadMinute = model.ReadMinute,
                BlogDate = model.BlogDate == default ? DateTime.UtcNow : model.BlogDate,
                BlogCommentCount = model.BlogCommentCount,
                BlogImageUrl = model.BlogImageUrl,
                BlogStatus = model.BlogStatus
            };

            await _blogPostService.CreateBlogPostAsync(dto);
            return RedirectToAction(nameof(Blogs));
        }

        [HttpGet]
        public async Task<IActionResult> BlogEdit(string id)
        {
            var blog = await _blogPostService.GetBlogPostByIdAsync(id);
            if (blog == null)
            {
                return RedirectToAction(nameof(Blogs));
            }

            var model = new AdminBlogFormViewModel
            {
                BlogId = blog.BlogId,
                CategoryId = blog.CategoryId,
                BlogCategory = blog.BlogCategory,
                BlogUrl = blog.BlogUrl,
                BlogTitle = blog.BlogTitle,
                BlogShortDescription = blog.BlogShortDescription,
                BlogContent = blog.BlogContent,
                BlogTagsText = string.Join(", ", blog.BlogTags ?? new List<string>()),
                ReadMinute = blog.ReadMinute,
                BlogDate = blog.BlogDate,
                BlogCommentCount = blog.BlogCommentCount,
                BlogImageUrl = blog.BlogImageUrl,
                BlogStatus = blog.BlogStatus,
                Categories = await BuildCategoryOptionsAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BlogEdit(AdminBlogFormViewModel model)
        {
            var blogCategory = await GetCategoryNameAsync(model.CategoryId);
            var blogUrl = string.IsNullOrWhiteSpace(model.BlogUrl)
                ? "/" + BuildSlug(model.BlogTitle)
                : model.BlogUrl;

            var dto = new UpdateBlogPostDto
            {
                BlogId = model.BlogId,
                CategoryId = model.CategoryId,
                BlogCategory = blogCategory,
                BlogUrl = blogUrl,
                BlogTitle = model.BlogTitle,
                BlogShortDescription = model.BlogShortDescription,
                BlogContent = model.BlogContent,
                BlogTags = SplitCommaOrLine(model.BlogTagsText),
                ReadMinute = model.ReadMinute,
                BlogDate = model.BlogDate == default ? DateTime.UtcNow : model.BlogDate,
                BlogCommentCount = model.BlogCommentCount,
                BlogImageUrl = model.BlogImageUrl,
                BlogStatus = model.BlogStatus
            };

            await _blogPostService.UpdateBlogPostAsync(dto);
            return RedirectToAction(nameof(Blogs));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BlogDelete(string id)
        {
            await _blogPostService.DeleteBlogPostAsync(id);
            return RedirectToAction(nameof(Blogs));
        }

        [HttpGet]
        public async Task<IActionResult> Brands()
        {
            var brands = await _brandService.GetAllBrandAsync();
            return View(brands);
        }

        [HttpGet]
        public IActionResult BrandCreate()
        {
            return View(new CreateBrandDto { BrandStatus = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BrandCreate(CreateBrandDto model)
        {
            await _brandService.CreateBrandAsync(model);
            return RedirectToAction(nameof(Brands));
        }

        [HttpGet]
        public async Task<IActionResult> BrandEdit(string id)
        {
            var brand = await _brandService.GetBrandByIdAsync(id);
            if (brand == null)
            {
                return RedirectToAction(nameof(Brands));
            }

            var model = _mapper.Map<UpdateBrandDto>(brand);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BrandEdit(UpdateBrandDto model)
        {
            await _brandService.UpdateBrandAsync(model);
            return RedirectToAction(nameof(Brands));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BrandDelete(string id)
        {
            await _brandService.DeleteBrandAsync(id);
            return RedirectToAction(nameof(Brands));
        }

        [HttpGet]
        public async Task<IActionResult> Destinations()
        {
            var destinations = await _destinationService.GetAllDestinationAsync();
            return View(destinations);
        }

        [HttpGet]
        public IActionResult DestinationCreate()
        {
            return View(new CreateDestinationDto { DestinationStatus = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DestinationCreate(CreateDestinationDto model)
        {
            model.DestinationTourCount = 0;
            await _destinationService.CreateDestinationAsync(model);
            return RedirectToAction(nameof(Destinations));
        }

        [HttpGet]
        public async Task<IActionResult> DestinationEdit(string id)
        {
            var destination = await _destinationService.GetDestinationByIdAsync(id);
            if (destination == null)
            {
                return RedirectToAction(nameof(Destinations));
            }

            var model = _mapper.Map<UpdateDestinationDto>(destination);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DestinationEdit(UpdateDestinationDto model)
        {
            var existingDestination = await _destinationService.GetDestinationByIdAsync(model.DestinationId);
            model.DestinationTourCount = existingDestination?.DestinationTourCount ?? 0;
            await _destinationService.UpdateDestinationAsync(model);
            return RedirectToAction(nameof(Destinations));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DestinationDelete(string id)
        {
            await _destinationService.DeleteDestinationAsync(id);
            return RedirectToAction(nameof(Destinations));
        }

        [HttpGet]
        public async Task<IActionResult> CounterStats()
        {
            var counterStatsValues = await _counterStatsService.GetAllCounterStatsAsync();
            var counterStats = counterStatsValues.FirstOrDefault(x => x.IsStatus) ?? counterStatsValues.FirstOrDefault();

            if (counterStats == null)
            {
                await _counterStatsService.CreateCounterStatsAsync(new CreateCounterStatsDto
                {
                    HappyTraveller = 0,
                    TotalPositiveReviews = 100,
                    TourCompleted = 0,
                    AwardsWinning = 0,
                    IsStatus = true
                });
                counterStatsValues = await _counterStatsService.GetAllCounterStatsAsync();
                counterStats = counterStatsValues.FirstOrDefault();
            }

            var model = _mapper.Map<UpdateCounterStatsDto>(counterStats);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CounterStats(UpdateCounterStatsDto model)
        {
            await _counterStatsService.UpdateCounterStatsAsync(model);
            return RedirectToAction(nameof(CounterStats));
        }

        [HttpGet]
        public async Task<IActionResult> HeroSliders()
        {
            var sliders = await _heroSliderService.GetAllHeroSliderAsync();
            return View(sliders);
        }

        [HttpGet]
        public IActionResult HeroSliderCreate()
        {
            var model = new AdminHeroSliderFormViewModel { IsStatus = true };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HeroSliderCreate(AdminHeroSliderFormViewModel model)
        {
            var dto = new CreateHeroSliderDto
            {
                BackgroundImageUrl = model.BackgroundImageUrl,
                MaskImageUrl = model.MaskImageUrl,
                MaskFlyImageUrl = model.MaskFlyImageUrl,
                Subtitle = model.Subtitle,
                Title = model.Title,
                Description = model.Description,
                AnimatedWords = SplitLines(model.AnimatedWordsText),
                Buttons = ParseHeroButtons(model.ButtonsText),
                IsStatus = model.IsStatus
            };

            await _heroSliderService.CreateHeroSliderAsync(dto);
            return RedirectToAction(nameof(HeroSliders));
        }

        [HttpGet]
        public async Task<IActionResult> HeroSliderEdit(string id)
        {
            var slider = await _heroSliderService.GetHeroSliderByIdAsync(id);
            if (slider == null)
            {
                return RedirectToAction(nameof(HeroSliders));
            }

            var model = new AdminHeroSliderFormViewModel
            {
                HeroSliderId = slider.HeroSliderId,
                BackgroundImageUrl = slider.BackgroundImageUrl,
                MaskImageUrl = slider.MaskImageUrl,
                MaskFlyImageUrl = slider.MaskFlyImageUrl,
                Subtitle = slider.Subtitle,
                Title = slider.Title,
                Description = slider.Description,
                AnimatedWordsText = string.Join(Environment.NewLine, slider.AnimatedWords ?? new List<string>()),
                ButtonsText = SerializeHeroButtons(slider.Buttons),
                IsStatus = slider.IsStatus
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HeroSliderEdit(AdminHeroSliderFormViewModel model)
        {
            var dto = new UpdateHeroSliderDto
            {
                HeroSliderId = model.HeroSliderId,
                BackgroundImageUrl = model.BackgroundImageUrl,
                MaskImageUrl = model.MaskImageUrl,
                MaskFlyImageUrl = model.MaskFlyImageUrl,
                Subtitle = model.Subtitle,
                Title = model.Title,
                Description = model.Description,
                AnimatedWords = SplitLines(model.AnimatedWordsText),
                Buttons = ParseHeroButtons(model.ButtonsText),
                IsStatus = model.IsStatus
            };

            await _heroSliderService.UpdateHeroSliderAsync(dto);
            return RedirectToAction(nameof(HeroSliders));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HeroSliderDelete(string id)
        {
            await _heroSliderService.DeleteHeroSliderAsync(id);
            return RedirectToAction(nameof(HeroSliders));
        }

        [HttpGet]
        public async Task<IActionResult> OfferPackages()
        {
            var offerPackages = await _offerPackageService.GetAllOfferPackageAsync();
            return View(offerPackages);
        }

        [HttpGet]
        public async Task<IActionResult> OfferPackageCreate()
        {
            var model = new AdminOfferPackageFormViewModel
            {
                IsStatus = true,
                CountdownSeconds = 21000000,
                Subtitle = StaticOfferPackageSubtitle,
                Title = StaticOfferPackageTitle,
                Description = StaticOfferPackageDescription,
                CtaButtonText = StaticOfferPackageButtonText,
                CtaButtonUrl = "/tours",
                TourIds = new List<string>(),
                TourOptions = await BuildTourOptionsAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OfferPackageCreate(AdminOfferPackageFormViewModel model)
        {
            var dto = new CreateOfferPackageDto
            {
                Subtitle = StaticOfferPackageSubtitle,
                Title = StaticOfferPackageTitle,
                Description = StaticOfferPackageDescription,
                DiscountPercent = model.DiscountPercent,
                CtaButtonText = StaticOfferPackageButtonText,
                CtaButtonUrl = model.CtaButtonUrl,
                CountdownSeconds = model.CountdownSeconds,
                FeatureImageUrl = model.FeatureImageUrl,
                TourIds = (model.TourIds ?? new List<string>())
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList(),
                IsStatus = model.IsStatus
            };

            await _offerPackageService.CreateOfferPackageAsync(dto);
            return RedirectToAction(nameof(OfferPackages));
        }

        [HttpGet]
        public async Task<IActionResult> OfferPackageEdit(string id)
        {
            var offerPackage = await _offerPackageService.GetOfferPackageByIdAsync(id);
            if (offerPackage == null)
            {
                return RedirectToAction(nameof(OfferPackages));
            }

            var model = new AdminOfferPackageFormViewModel
            {
                OfferPackageId = offerPackage.OfferPackageId,
                Subtitle = StaticOfferPackageSubtitle,
                Title = StaticOfferPackageTitle,
                Description = StaticOfferPackageDescription,
                DiscountPercent = offerPackage.DiscountPercent,
                CtaButtonText = StaticOfferPackageButtonText,
                CtaButtonUrl = offerPackage.CtaButtonUrl,
                CountdownSeconds = offerPackage.CountdownSeconds,
                FeatureImageUrl = offerPackage.FeatureImageUrl,
                IsStatus = offerPackage.IsStatus,
                TourIds = offerPackage.TourIds ?? new List<string>(),
                TourOptions = await BuildTourOptionsAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OfferPackageEdit(AdminOfferPackageFormViewModel model)
        {
            var dto = new UpdateOfferPackageDto
            {
                OfferPackageId = model.OfferPackageId,
                Subtitle = StaticOfferPackageSubtitle,
                Title = StaticOfferPackageTitle,
                Description = StaticOfferPackageDescription,
                DiscountPercent = model.DiscountPercent,
                CtaButtonText = StaticOfferPackageButtonText,
                CtaButtonUrl = model.CtaButtonUrl,
                CountdownSeconds = model.CountdownSeconds,
                FeatureImageUrl = model.FeatureImageUrl,
                TourIds = (model.TourIds ?? new List<string>())
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList(),
                IsStatus = model.IsStatus
            };

            await _offerPackageService.UpdateOfferPackageAsync(dto);
            return RedirectToAction(nameof(OfferPackages));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OfferPackageDelete(string id)
        {
            await _offerPackageService.DeleteOfferPackageAsync(id);
            return RedirectToAction(nameof(OfferPackages));
        }

        [HttpGet]
        public async Task<IActionResult> Reviews()
        {
            var reviews = await _reviewService.GetAllReviewAsync();
            var model = await BuildReviewListItemsAsync(reviews);
            return View(model.OrderBy(x => x.Score).ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReviewStateChange(string id, ReviewState reviewState)
        {
            var review = await _reviewService.GetReviewByIdAsync(id);
            if (review != null)
            {
                var updateDto = _mapper.Map<Vitour.Dtos.ReviewDtos.UpdateReviewDto>(review);
                updateDto.ReviewState = reviewState;
                await _reviewService.UpdateReviewAsync(updateDto);
            }

            return RedirectToAction(nameof(Reviews));
        }

        [HttpGet]
        public async Task<IActionResult> SocialMedias()
        {
            var socialMedias = await _socialMediaService.GetAllSocialMediaAsync();
            return View(socialMedias);
        }

        [HttpGet]
        public IActionResult SocialMediaCreate()
        {
            return View(new CreateSocialMediaDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SocialMediaCreate(CreateSocialMediaDto model)
        {
            await _socialMediaService.CreateSocialMediaAsync(model);
            return RedirectToAction(nameof(SocialMedias));
        }

        [HttpGet]
        public async Task<IActionResult> SocialMediaEdit(string id)
        {
            var socialMedia = await _socialMediaService.GetSocialMediaByIdAsync(id);
            if (socialMedia == null)
            {
                return RedirectToAction(nameof(SocialMedias));
            }

            var model = _mapper.Map<UpdateSocialMediaDto>(socialMedia);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SocialMediaEdit(UpdateSocialMediaDto model)
        {
            await _socialMediaService.UpdateSocialMediaAsync(model);
            return RedirectToAction(nameof(SocialMedias));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SocialMediaDelete(string id)
        {
            await _socialMediaService.DeleteSocialMediaAsync(id);
            return RedirectToAction(nameof(SocialMedias));
        }

        [HttpGet]
        public async Task<IActionResult> Testimonials()
        {
            var testimonials = await _testimonialService.GetAllTestimonialAsync();
            return View(testimonials);
        }

        [HttpGet]
        public IActionResult TestimonialCreate()
        {
            return View(new CreateTestimonialDto { TestimonialStatus = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TestimonialCreate(CreateTestimonialDto model)
        {
            await _testimonialService.CreateTestimonialAsync(model);
            return RedirectToAction(nameof(Testimonials));
        }

        [HttpGet]
        public async Task<IActionResult> TestimonialEdit(string id)
        {
            var testimonial = await _testimonialService.GetTestimonialByIdAsync(id);
            if (testimonial == null)
            {
                return RedirectToAction(nameof(Testimonials));
            }

            var model = _mapper.Map<UpdateTestimonialDto>(testimonial);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TestimonialEdit(UpdateTestimonialDto model)
        {
            await _testimonialService.UpdateTestimonialAsync(model);
            return RedirectToAction(nameof(Testimonials));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TestimonialDelete(string id)
        {
            await _testimonialService.DeleteTestimonialAsync(id);
            return RedirectToAction(nameof(Testimonials));
        }

        [HttpGet]
        public async Task<IActionResult> Tours()
        {
            var tours = await _tourService.GetAllTourAsync();
            return View(tours);
        }

        [HttpGet]
        public async Task<IActionResult> TourCreate()
        {
            var model = new AdminTourFormViewModel
            {
                IsStatus = true,
                IsFeatured = false,
                StarCount = 5,
                Categories = await BuildCategoryOptionsAsync(),
                Destinations = await BuildDestinationOptionsAsync()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TourCreate(AdminTourFormViewModel model)
        {
            var dto = BuildCreateTourDto(model);
            await _tourService.CreateTourAsync(dto);
            return RedirectToAction(nameof(Tours));
        }

        [HttpGet]
        public async Task<IActionResult> TourEdit(string id)
        {
            var tour = await _tourService.GetTourByIdAsync(id);
            if (tour == null)
            {
                return RedirectToAction(nameof(Tours));
            }

            var model = BuildTourFormViewModel(tour);
            model.Categories = await BuildCategoryOptionsAsync();
            model.Destinations = await BuildDestinationOptionsAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TourEdit(AdminTourFormViewModel model)
        {
            var dto = BuildUpdateTourDto(model);
            await _tourService.UpdateTourAsync(dto);
            return RedirectToAction(nameof(Tours));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TourDelete(string id)
        {
            await _tourService.DeleteTourAsync(id);
            return RedirectToAction(nameof(Tours));
        }

        [HttpGet]
        public async Task<IActionResult> Reservations()
        {
            var reservations = await _reservationService.GetAllReservationAsync();
            return View(reservations);
        }

        [HttpGet]
        public async Task<IActionResult> ReservationsExportPdf()
        {
            var reservations = await _reservationService.GetAllReservationAsync();

            QuestPDF.Settings.License = LicenseType.Community;

            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);

                    page.Header().Text(_localizer["Admin.Reservations.PdfTitle"].Value)
                        .FontSize(20).Bold().AlignCenter();

                    page.Content().PaddingVertical(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(2);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5)
                                .Text(_localizer["Admin.Reservations.ColumnTour"].Value).Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5)
                                .Text(_localizer["Admin.Reservations.ColumnName"].Value).Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5)
                                .Text(_localizer["Admin.Reservations.ColumnEmail"].Value).Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5)
                                .Text(_localizer["Admin.Reservations.ColumnDate"].Value).Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5)
                                .Text(_localizer["Admin.Reservations.ColumnTime"].Value).Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5)
                                .Text(_localizer["Admin.Reservations.ColumnPeople"].Value).Bold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5)
                                .Text(_localizer["Admin.Reservations.ColumnCreated"].Value).Bold();
                        });

                        foreach (var r in reservations)
                        {
                            table.Cell().Padding(5).Text(r.TourTitle);
                            table.Cell().Padding(5).Text(r.NameSurname);
                            table.Cell().Padding(5).Text(r.Email);
                            table.Cell().Padding(5).Text(r.ReservationDate.ToString("dd.MM.yyyy"));
                            table.Cell().Padding(5).Text(r.ReservationTime);
                            table.Cell().Padding(5).Text(r.PersonCount.ToString());
                            table.Cell().Padding(5).Text(r.CreatedDate.ToString("dd.MM.yyyy HH:mm"));
                        }
                    });
                });
            }).GeneratePdf();

            return File(pdfBytes, "application/pdf", "reservations.pdf");
        }

        [HttpGet]
        public IActionResult SearchForm()
        {
            return RedirectToAction(nameof(Tours));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SearchForm(AdminSearchFormEditViewModel model)
        {
            return RedirectToAction(nameof(Tours));
        }

        private async Task<List<ResultActivityDto>> EnsureActivitySlotsAsync()
        {
            var activities = await _activityService.GetAllActivity();
            var hasAnyNewSlot = false;

            foreach (var slot in FixedActivitySlots)
            {
                if (activities.Any(x => string.Equals(x.ActivitiesSubject, slot.Subject, StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                await _activityService.CreateActivityAsync(new CreateActivityDto
                {
                    ActivitiesSubject = slot.Subject,
                    ActivitiesTitle = slot.Title,
                    ActivitiesSection1 = slot.Section1,
                    ActivitiesSection2 = slot.Section2,
                    ActivitiesImageUrl = slot.ImageUrl,
                    ActivitiesStatus = true
                });

                hasAnyNewSlot = true;
            }

            if (hasAnyNewSlot)
            {
                activities = await _activityService.GetAllActivity();
            }

            return FixedActivitySlots
                .Select(slot => activities.FirstOrDefault(x =>
                        string.Equals(x.ActivitiesSubject, slot.Subject, StringComparison.OrdinalIgnoreCase))
                    ?? new ResultActivityDto
                    {
                        ActivitiesSubject = slot.Subject,
                        ActivitiesTitle = slot.Title,
                        ActivitiesSection1 = slot.Section1,
                        ActivitiesSection2 = slot.Section2,
                        ActivitiesImageUrl = slot.ImageUrl,
                        ActivitiesStatus = true
                    })
                .ToList();
        }

        private async Task<List<ResultAdventureDto>> EnsureAdventureSlotsAsync()
        {
            var adventures = await _adventureService.GetAllAdventureAsync();
            var tours = await _tourService.GetAllTourAsync();
            var fallbackTour = tours
                .Where(x => x.IsStatus)
                .OrderBy(x => x.Title)
                .FirstOrDefault()
                ?? tours.OrderBy(x => x.Title).FirstOrDefault();

            var tourLookup = tours
                .Where(x => !string.IsNullOrWhiteSpace(x.TourId))
                .GroupBy(x => x.TourId, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);

            var hasAnyNewSlot = false;

            if (fallbackTour != null)
            {
                foreach (var slot in FixedAdventureSlots)
                {
                    if (adventures.Any(x => string.Equals(x.AdventureElementType, slot.Type, StringComparison.OrdinalIgnoreCase)))
                    {
                        continue;
                    }

                    await _adventureService.CreateAdventureAsync(new CreateAdventureDto
                    {
                        AdventureElementType = slot.Type,
                        AdventureElementLocation = BuildAdventureLocation(fallbackTour.Title, fallbackTour.LocationCity, fallbackTour.LocationCountry, slot.Location),
                        AdventureElementTourCount = 1,
                        AdventureElementPrice = (int)(fallbackTour.DiscountedPrice > 0 ? fallbackTour.DiscountedPrice : fallbackTour.Price),
                        ImageUrl = string.IsNullOrWhiteSpace(fallbackTour.CoverImageUrl) ? slot.ImageUrl : fallbackTour.CoverImageUrl,
                        AdventureElementUrl = string.Empty,
                        TourId = fallbackTour.TourId,
                        AdventureElementStatus = true
                    });

                    hasAnyNewSlot = true;
                }
            }

            if (hasAnyNewSlot)
            {
                adventures = await _adventureService.GetAllAdventureAsync();
            }

            var normalizedAdventures = new List<ResultAdventureDto>();

            foreach (var slot in FixedAdventureSlots)
            {
                var adventure = adventures.FirstOrDefault(x =>
                        string.Equals(x.AdventureElementType, slot.Type, StringComparison.OrdinalIgnoreCase))
                    ?? new ResultAdventureDto
                    {
                        AdventureElementType = slot.Type,
                        AdventureElementLocation = slot.Location,
                        AdventureElementTourCount = 1,
                        AdventureElementPrice = 0,
                        ImageUrl = slot.ImageUrl,
                        AdventureElementUrl = string.Empty,
                        TourId = fallbackTour?.TourId ?? string.Empty,
                        AdventureElementStatus = true
                    };

                ResultTourDto? selectedTour = null;
                var hasTour = !string.IsNullOrWhiteSpace(adventure.TourId) && tourLookup.TryGetValue(adventure.TourId, out selectedTour);
                var shouldPersist = false;
                if (!hasTour)
                {
                    selectedTour = fallbackTour;
                    if (selectedTour != null)
                    {
                        shouldPersist |= !string.Equals(adventure.TourId, selectedTour.TourId, StringComparison.OrdinalIgnoreCase);
                        adventure.TourId = selectedTour.TourId;
                    }
                }

                if (!string.Equals(adventure.AdventureElementType, slot.Type, StringComparison.OrdinalIgnoreCase))
                {
                    adventure.AdventureElementType = slot.Type;
                    shouldPersist = true;
                }

                if (selectedTour != null)
                {
                    var mappedLocation = BuildAdventureLocation(selectedTour.Title, selectedTour.LocationCity, selectedTour.LocationCountry, slot.Location);
                    if (!string.Equals(adventure.AdventureElementLocation, mappedLocation, StringComparison.OrdinalIgnoreCase))
                    {
                        adventure.AdventureElementLocation = mappedLocation;
                        shouldPersist = true;
                    }

                    var mappedImage = string.IsNullOrWhiteSpace(selectedTour.CoverImageUrl) ? slot.ImageUrl : selectedTour.CoverImageUrl;
                    if (!string.Equals(adventure.ImageUrl, mappedImage, StringComparison.OrdinalIgnoreCase))
                    {
                        adventure.ImageUrl = mappedImage;
                        shouldPersist = true;
                    }

                    var mappedPrice = (int)(selectedTour.DiscountedPrice > 0 ? selectedTour.DiscountedPrice : selectedTour.Price);
                    if (adventure.AdventureElementPrice != mappedPrice)
                    {
                        adventure.AdventureElementPrice = mappedPrice;
                        shouldPersist = true;
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(adventure.AdventureElementLocation))
                    {
                        adventure.AdventureElementLocation = slot.Location;
                        shouldPersist = true;
                    }

                    if (string.IsNullOrWhiteSpace(adventure.ImageUrl))
                    {
                        adventure.ImageUrl = slot.ImageUrl;
                        shouldPersist = true;
                    }

                    if (adventure.AdventureElementPrice < 0)
                    {
                        adventure.AdventureElementPrice = 0;
                        shouldPersist = true;
                    }
                }

                if (adventure.AdventureElementTourCount <= 0)
                {
                    adventure.AdventureElementTourCount = 1;
                    shouldPersist = true;
                }

                if (adventure.AdventureElementUrl == null)
                {
                    adventure.AdventureElementUrl = string.Empty;
                    shouldPersist = true;
                }

                if (!string.IsNullOrWhiteSpace(adventure.AdventureElementId) && shouldPersist)
                {
                    await _adventureService.UpdateAdventureAsync(new UpdateAdventureDto
                    {
                        AdventureElementId = adventure.AdventureElementId,
                        AdventureElementLocation = adventure.AdventureElementLocation,
                        AdventureElementTourCount = adventure.AdventureElementTourCount,
                        AdventureElementPrice = adventure.AdventureElementPrice,
                        ImageUrl = adventure.ImageUrl,
                        AdventureElementUrl = adventure.AdventureElementUrl,
                        AdventureElementType = adventure.AdventureElementType,
                        TourId = adventure.TourId,
                        AdventureElementStatus = adventure.AdventureElementStatus
                    });
                }

                normalizedAdventures.Add(adventure);
            }

            return normalizedAdventures;
        }

        private async Task FillAdventureTourDataAsync(CreateAdventureDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.TourId))
            {
                return;
            }

            var tour = await _tourService.GetTourByIdAsync(dto.TourId);
            if (tour == null)
            {
                return;
            }

            dto.AdventureElementLocation = BuildAdventureLocation(tour.Title, tour.LocationCity, tour.LocationCountry, dto.AdventureElementLocation);
            dto.ImageUrl = string.IsNullOrWhiteSpace(tour.CoverImageUrl) ? dto.ImageUrl : tour.CoverImageUrl;
            dto.AdventureElementPrice = (int)(tour.DiscountedPrice > 0 ? tour.DiscountedPrice : tour.Price);
        }

        private async Task FillAdventureTourDataAsync(UpdateAdventureDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.TourId))
            {
                return;
            }

            var tour = await _tourService.GetTourByIdAsync(dto.TourId);
            if (tour == null)
            {
                return;
            }

            dto.AdventureElementLocation = BuildAdventureLocation(tour.Title, tour.LocationCity, tour.LocationCountry, dto.AdventureElementLocation);
            dto.ImageUrl = string.IsNullOrWhiteSpace(tour.CoverImageUrl) ? dto.ImageUrl : tour.CoverImageUrl;
            dto.AdventureElementPrice = (int)(tour.DiscountedPrice > 0 ? tour.DiscountedPrice : tour.Price);
        }

        private static string BuildAdventureLocation(string title, string cityValue, string countryValue, string fallbackLocation)
        {
            var city = string.IsNullOrWhiteSpace(cityValue) ? string.Empty : cityValue.Trim();
            var country = string.IsNullOrWhiteSpace(countryValue) ? string.Empty : countryValue.Trim();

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

            if (!string.IsNullOrWhiteSpace(title))
            {
                return title;
            }

            return fallbackLocation;
        }

        private async Task<List<AdminSelectOptionViewModel>> BuildTourOptionsAsync()
        {
            var tours = await _tourService.GetAllTourAsync();
            return tours
                .OrderBy(x => x.Title)
                .Select(x => new AdminSelectOptionViewModel { Value = x.TourId, Text = x.Title })
                .ToList();
        }

        private async Task<List<AdminReviewListItemViewModel>> BuildReviewListItemsAsync(List<Vitour.Dtos.ReviewDtos.ResultReviewDto> reviews)
        {
            var tours = await _tourService.GetAllTourAsync();
            var tourLookup = tours
                .Where(x => !string.IsNullOrWhiteSpace(x.TourId))
                .GroupBy(x => x.TourId, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First().Title, StringComparer.OrdinalIgnoreCase);

            return reviews.Select(x => new AdminReviewListItemViewModel
            {
                ReviewId = x.ReviewId,
                TourId = x.TourId,
                TourTitle = string.IsNullOrWhiteSpace(x.TourId)
                    ? "-"
                    : (tourLookup.TryGetValue(x.TourId, out var tourTitle) ? tourTitle : x.TourId),
                NameSurname = x.NameSurname,
                Score = x.Score,
                ReviewState = x.ReviewState,
                Detail = x.Detail
            }).ToList();
        }

        private async Task<List<AdminAdventureListItemViewModel>> BuildAdventureListItemsAsync(List<ResultAdventureDto> adventures)
        {
            var tours = await _tourService.GetAllTourAsync();
            var tourLookup = tours
                .Where(x => !string.IsNullOrWhiteSpace(x.TourId))
                .GroupBy(x => x.TourId, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First().Title, StringComparer.OrdinalIgnoreCase);

            return adventures.Select(x => new AdminAdventureListItemViewModel
            {
                AdventureElementId = x.AdventureElementId,
                AdventureElementType = x.AdventureElementType,
                TourId = x.TourId,
                TourTitle = string.IsNullOrWhiteSpace(x.TourId)
                    ? "-"
                    : (tourLookup.TryGetValue(x.TourId, out var tourTitle) ? tourTitle : x.TourId),
                AdventureElementLocation = x.AdventureElementLocation,
                AdventureElementPrice = x.AdventureElementPrice,
                AdventureElementStatus = x.AdventureElementStatus
            }).ToList();
        }

        private async Task<List<AdminSelectOptionViewModel>> BuildCategoryOptionsAsync()
        {
            var categories = await _categoryService.GetAllACategoryAsync();
            return categories
                .Where(x => x.CategoryStatus)
                .OrderBy(x => x.CategoryName)
                .Select(x => new AdminSelectOptionViewModel { Value = x.CategoryId, Text = x.CategoryName })
                .ToList();
        }

        private async Task<List<AdminSelectOptionViewModel>> BuildDestinationOptionsAsync()
        {
            var destinations = await _destinationService.GetAllDestinationAsync();
            return destinations
                .Where(x => x.DestinationStatus)
                .OrderBy(x => x.DestinationName)
                .Select(x => new AdminSelectOptionViewModel { Value = x.DestinationId, Text = x.DestinationName })
                .ToList();
        }

        private async Task<string> GetCategoryNameAsync(string categoryId)
        {
            if (string.IsNullOrWhiteSpace(categoryId))
            {
                return string.Empty;
            }

            var category = await _categoryService.GetCategoryByIdAsync(categoryId);
            return category?.CategoryName ?? string.Empty;
        }

        private static string BuildSlug(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "blog";
            }

            var slug = new string(value
                .Trim()
                .ToLowerInvariant()
                .Select(x => char.IsLetterOrDigit(x) ? x : '-')
                .ToArray());

            while (slug.Contains("--"))
            {
                slug = slug.Replace("--", "-");
            }

            return slug.Trim('-');
        }

        private static List<string> SplitLines(string value)
        {
            return value?
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList() ?? new List<string>();
        }

        private static List<string> SplitCommaOrLine(string value)
        {
            return value?
                .Split(new[] { ",", "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList() ?? new List<string>();
        }

        private static List<HeroButtonDto> ParseHeroButtons(string value)
        {
            var lines = SplitLines(value);
            var buttons = new List<HeroButtonDto>();

            foreach (var line in lines)
            {
                var parts = line.Split('|', StringSplitOptions.None);
                if (parts.Length < 4)
                {
                    continue;
                }

                buttons.Add(new HeroButtonDto
                {
                    Text = parts[0].Trim(),
                    Url = parts[1].Trim(),
                    IconClass = parts[2].Trim(),
                    IsPrimary = bool.TryParse(parts[3].Trim(), out var isPrimary) && isPrimary
                });
            }

            return buttons;
        }

        private static string SerializeHeroButtons(List<HeroButtonDto> buttons)
        {
            if (buttons == null || buttons.Count == 0)
            {
                return string.Empty;
            }

            return string.Join(Environment.NewLine, buttons.Select(x => $"{x.Text}|{x.Url}|{x.IconClass}|{x.IsPrimary}"));
        }

        private static List<TourPlanDayDto> ParseTourPlan(string value)
        {
            var lines = SplitLines(value);
            var plan = new List<TourPlanDayDto>();

            foreach (var line in lines)
            {
                var parts = line.Split('|', StringSplitOptions.None);
                if (parts.Length < 4)
                {
                    continue;
                }

                plan.Add(new TourPlanDayDto
                {
                    DayNumber = int.TryParse(parts[0], out var dayNumber) ? dayNumber : 1,
                    Title = parts[1].Trim(),
                    Description = parts[2].Trim(),
                    Highlights = parts[3].Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList()
                });
            }

            return plan;
        }

        private static string SerializeTourPlan(List<TourPlanDayDto> plan)
        {
            if (plan == null || plan.Count == 0)
            {
                return string.Empty;
            }

            return string.Join(Environment.NewLine, plan.Select(x =>
                $"{x.DayNumber}|{x.Title}|{x.Description}|{string.Join(",", x.Highlights ?? new List<string>())}"));
        }

        private static List<TourPricingDto> ParsePricings(string value)
        {
            var lines = SplitLines(value);
            var pricings = new List<TourPricingDto>();

            foreach (var line in lines)
            {
                var parts = line.Split('|', StringSplitOptions.None);
                if (parts.Length < 3)
                {
                    continue;
                }

                pricings.Add(new TourPricingDto
                {
                    Label = parts[0].Trim(),
                    Price = decimal.TryParse(parts[1], out var price) ? price : 0,
                    ExtraServicePrice = decimal.TryParse(parts[2], out var extraServicePrice) ? extraServicePrice : 0
                });
            }

            return pricings;
        }

        private static string SerializePricings(List<TourPricingDto> pricings)
        {
            if (pricings == null || pricings.Count == 0)
            {
                return string.Empty;
            }

            return string.Join(Environment.NewLine, pricings.Select(x => $"{x.Label}|{x.Price}|{x.ExtraServicePrice}"));
        }

        private static CreateTourDto BuildCreateTourDto(AdminTourFormViewModel model)
        {
            return new CreateTourDto
            {
                Title = model.Title,
                Description = model.Description,
                CoverImageUrl = model.CoverImageUrl,
                Badge = model.Badge,
                DayCount = model.DayCount,
                PersonalCount = model.PersonalCount,
                Capacity = model.Capacity,
                Price = model.Price,
                DiscountedPrice = model.DiscountedPrice,
                StarCount = model.StarCount,
                IsFeatured = model.IsFeatured,
                LocationCountry = model.LocationCountry,
                LocationCity = model.LocationCity,
                LocationAddress = model.LocationAddress,
                Latitude = model.Latitude,
                Longitude = model.Longitude,
                DepartureLocation = model.DepartureLocation,
                DepartureTime = model.DepartureTime,
                ReturnTime = model.ReturnTime,
                CategoryId = model.CategoryId,
                DestinationId = model.DestinationId,
                AdvanceFacilitiesDescription = model.AdvanceFacilitiesDescription,
                IsStatus = model.IsStatus,
                ImageUrls = SplitLines(model.ImageUrlsText),
                WhatToExpect = SplitLines(model.WhatToExpectText),
                Included = SplitLines(model.IncludedText),
                Excluded = SplitLines(model.ExcludedText),
                Amenities = SplitLines(model.AmenitiesText),
                TourPlan = ParseTourPlan(model.TourPlanText),
                Pricings = ParsePricings(model.PricingsText)
            };
        }

        private static UpdateTourDto BuildUpdateTourDto(AdminTourFormViewModel model)
        {
            return new UpdateTourDto
            {
                TourId = model.TourId,
                Title = model.Title,
                Description = model.Description,
                CoverImageUrl = model.CoverImageUrl,
                Badge = model.Badge,
                DayCount = model.DayCount,
                PersonalCount = model.PersonalCount,
                Capacity = model.Capacity,
                Price = model.Price,
                DiscountedPrice = model.DiscountedPrice,
                StarCount = model.StarCount,
                IsFeatured = model.IsFeatured,
                LocationCountry = model.LocationCountry,
                LocationCity = model.LocationCity,
                LocationAddress = model.LocationAddress,
                Latitude = model.Latitude,
                Longitude = model.Longitude,
                DepartureLocation = model.DepartureLocation,
                DepartureTime = model.DepartureTime,
                ReturnTime = model.ReturnTime,
                CategoryId = model.CategoryId,
                DestinationId = model.DestinationId,
                AdvanceFacilitiesDescription = model.AdvanceFacilitiesDescription,
                IsStatus = model.IsStatus,
                ImageUrls = SplitLines(model.ImageUrlsText),
                WhatToExpect = SplitLines(model.WhatToExpectText),
                Included = SplitLines(model.IncludedText),
                Excluded = SplitLines(model.ExcludedText),
                Amenities = SplitLines(model.AmenitiesText),
                TourPlan = ParseTourPlan(model.TourPlanText),
                Pricings = ParsePricings(model.PricingsText)
            };
        }

        private static AdminTourFormViewModel BuildTourFormViewModel(GetTourByIdDto tour)
        {
            return new AdminTourFormViewModel
            {
                TourId = tour.TourId,
                Title = tour.Title,
                Description = tour.Description,
                CoverImageUrl = tour.CoverImageUrl,
                Badge = tour.Badge,
                DayCount = tour.DayCount,
                PersonalCount = tour.PersonalCount,
                Capacity = tour.Capacity,
                Price = tour.Price,
                DiscountedPrice = tour.DiscountedPrice,
                StarCount = tour.StarCount,
                IsFeatured = tour.IsFeatured,
                LocationCountry = tour.LocationCountry,
                LocationCity = tour.LocationCity,
                LocationAddress = tour.LocationAddress,
                Latitude = tour.Latitude,
                Longitude = tour.Longitude,
                DepartureLocation = tour.DepartureLocation,
                DepartureTime = tour.DepartureTime,
                ReturnTime = tour.ReturnTime,
                CategoryId = tour.CategoryId,
                DestinationId = tour.DestinationId,
                AdvanceFacilitiesDescription = tour.AdvanceFacilitiesDescription,
                IsStatus = tour.IsStatus,
                ImageUrlsText = string.Join(Environment.NewLine, tour.ImageUrls ?? new List<string>()),
                WhatToExpectText = string.Join(Environment.NewLine, tour.WhatToExpect ?? new List<string>()),
                IncludedText = string.Join(Environment.NewLine, tour.Included ?? new List<string>()),
                ExcludedText = string.Join(Environment.NewLine, tour.Excluded ?? new List<string>()),
                AmenitiesText = string.Join(Environment.NewLine, tour.Amenities ?? new List<string>()),
                TourPlanText = SerializeTourPlan(tour.TourPlan),
                PricingsText = SerializePricings(tour.Pricings)
            };
        }
    }
}
