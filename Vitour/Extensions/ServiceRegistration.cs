using Vitour.Services.ActivityServices;
using Vitour.Services.AdventureServices;
using Vitour.Services.AboutUsServices;
using Vitour.Services.BannerContactServices;
using Vitour.Services.BlogPostServices;
using Vitour.Services.BrandServices;
using Vitour.Services.CategoryServices;
using Vitour.Services.CounterStatsServices;
using Vitour.Services.DestinationServices;
using Vitour.Services.HeroSliderServices;
using Vitour.Services.OfferPackageServices;
using Vitour.Services.SearchFormServices;
using Vitour.Services.ReviewServices;
using Vitour.Services.ReservationServices;
using Vitour.Services.SocialMediaServices;
using Vitour.Services.TestimonialServices;
using Vitour.Services.TourServices;
using Vitour.Services.TourPackagesSectionServices;

namespace Vitour.Extensions
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IActivityService, ActivityService>();
            services.AddScoped<IAdventureService, AdventureService>();
            services.AddScoped<IAboutUsService, AboutUsService>();
            services.AddScoped<IBannerContactService, BannerContactService>();
            services.AddScoped<IBlogPostService, BlogPostService>();
            services.AddScoped<IBrandService, BrandService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ICounterStatsService, CounterStatsService>();
            services.AddScoped<IDestinationService, DestinationService>();
            services.AddScoped<IHeroSliderService, HeroSliderService>();
            services.AddScoped<IOfferPackageService, OfferPackageService>();
            services.AddScoped<IReviewService, ReviewService>();
            services.AddScoped<IReservationService, ReservationService>();
            services.AddScoped<ISearchFormService, SearchFormService>();
            services.AddScoped<ISocialMediaService, SocialMediaService>();
            services.AddScoped<ITestimonialService, TestimonialService>();
            services.AddScoped<ITourService, TourService>();
            services.AddScoped<ITourPackagesSectionService, TourPackagesSectionService>();

            return services;
        }
    }
}
