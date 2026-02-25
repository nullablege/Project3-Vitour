using AutoMapper;
using Vitour.Dtos.AboutUsDtos;
using Vitour.Dtos.ActivityDtos;
using Vitour.Dtos.AdventureDtos;
using Vitour.Dtos.BannerContactDtos;
using Vitour.Dtos.BlogPostDtos;
using Vitour.Dtos.BrandDtos;
using Vitour.Dtos.CategoryDtos;
using Vitour.Dtos.CounterStatsDtos;
using Vitour.Dtos.DestinationDtos;
using Vitour.Dtos.HeroSliderDtos;
using Vitour.Dtos.OfferPackageDtos;
using Vitour.Dtos.ReviewDtos;
using Vitour.Dtos.ReservationDtos;
using Vitour.Dtos.SearchFormDtos;
using Vitour.Dtos.SocialMediaDtos;
using Vitour.Dtos.TestimonialDtos;
using Vitour.Dtos.TourDtos;
using Vitour.Dtos.TourPackagesSectionDtos;
using Vitour.Entities;
using Vitour.ViewModels;

namespace Vitour.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            CreateMap<Tour, ResultTourDto>().ReverseMap();
            CreateMap<Tour, CreateTourDto>().ReverseMap();
            CreateMap<Tour, UpdateTourDto>().ReverseMap();
            CreateMap<Tour, GetTourByIdDto>().ReverseMap();
            CreateMap<GetTourByIdDto, TourCardViewModel>().ReverseMap();
            CreateMap<GetTourByIdDto, TourSingleViewModel>().ReverseMap();
            CreateMap<ResultTourDto, TourCardViewModel>().ReverseMap();

            CreateMap<Category, ResultCategoryDto>().ReverseMap();
            CreateMap<Category, CreateCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();
            CreateMap<Category, GetCategoryByIdDto>().ReverseMap();

            CreateMap<Review, ResultReviewDto>().ReverseMap();
            CreateMap<Review, CreateReviewDto>().ReverseMap();
            CreateMap<Review, UpdateReviewDto>().ReverseMap();
            CreateMap<Review, GetReviewByIdDto>().ReverseMap();
            CreateMap<GetReviewByIdDto, UpdateReviewDto>().ReverseMap();
            CreateMap<ResultReviewDto, ReviewViewModel>().ReverseMap();

            CreateMap<Brand, ResultBrandDto>().ReverseMap();
            CreateMap<Brand, CreateBrandDto>().ReverseMap();
            CreateMap<Brand, UpdateBrandDto>().ReverseMap();
            CreateMap<Brand, GetBrandByIdDto>().ReverseMap();
            CreateMap<ResultBrandDto, UpdateBrandDto>().ReverseMap();
            CreateMap<Brand, BrandViewModel>().ReverseMap();
            CreateMap<ResultBrandDto, BrandViewModel>().ReverseMap();

            CreateMap<Testimonial, ResultTestimonialDto>().ReverseMap();
            CreateMap<Testimonial, CreateTestimonialDto>().ReverseMap();
            CreateMap<Testimonial, UpdateTestimonialDto>().ReverseMap();
            CreateMap<ResultTestimonialDto, UpdateTestimonialDto>().ReverseMap();
            CreateMap<Testimonial, DeleteTestimonialDto>().ReverseMap();
            CreateMap<Testimonial, TestimonialViewModel>().ReverseMap();
            CreateMap<ResultTestimonialDto, TestimonialViewModel>().ReverseMap();

            CreateMap<Destination, ResultDestinationDto>().ReverseMap();
            CreateMap<Destination, CreateDestinationDto>().ReverseMap();
            CreateMap<Destination, UpdateDestinationDto>().ReverseMap();
            CreateMap<ResultDestinationDto, UpdateDestinationDto>().ReverseMap();
            CreateMap<Destination, DeleteDestinationDto>().ReverseMap();
            CreateMap<Destination, DestinationCardViewModel>().ReverseMap();
            CreateMap<ResultDestinationDto, DestinationCardViewModel>().ReverseMap();

            CreateMap<Activity, ResultActivityDto>().ReverseMap();
            CreateMap<Activity, CreateActivityDto>().ReverseMap();
            CreateMap<Activity, UpdateActivityDto>().ReverseMap();
            CreateMap<ResultActivityDto, UpdateActivityDto>().ReverseMap();
            CreateMap<Activity, DeleteActivityDto>().ReverseMap();
            CreateMap<Activity, ActivitiesViewModel>().ReverseMap();
            CreateMap<ResultActivityDto, ActivitiesViewModel>().ReverseMap();

            CreateMap<Adventure, ResultAdventureDto>().ReverseMap();
            CreateMap<Adventure, CreateAdventureDto>().ReverseMap();
            CreateMap<Adventure, UpdateAdventureDto>().ReverseMap();
            CreateMap<Adventure, DeleteAdventureDto>().ReverseMap();
            CreateMap<Adventure, AdventureElementViewModel>().ReverseMap();
            CreateMap<ResultAdventureDto, AdventureElementViewModel>().ReverseMap();

            CreateMap<BlogPost, ResultBlogPostDto>().ReverseMap();
            CreateMap<BlogPost, CreateBlogPostDto>().ReverseMap();
            CreateMap<BlogPost, UpdateBlogPostDto>().ReverseMap();
            CreateMap<BlogPost, DeleteBlogPostDto>().ReverseMap();
            CreateMap<BlogPost, BlogBannerViewModel>().ReverseMap();
            CreateMap<ResultBlogPostDto, BlogBannerViewModel>().ReverseMap();
            CreateMap<ResultBlogPostDto, BlogCardViewModel>().ReverseMap();

            CreateMap<SocialMedia, ResultSocialMediaDto>().ReverseMap();
            CreateMap<SocialMedia, CreateSocialMediaDto>().ReverseMap();
            CreateMap<SocialMedia, UpdateSocialMediaDto>().ReverseMap();
            CreateMap<ResultSocialMediaDto, UpdateSocialMediaDto>().ReverseMap();
            CreateMap<SocialMedia, DeleteSocialMediaDto>().ReverseMap();
            CreateMap<ResultSocialMediaDto, SocialMediaViewModel>().ReverseMap();
            CreateMap<ResultCategoryDto, CategoryListItemViewModel>().ReverseMap();

            CreateMap<HeroSlider, ResultHeroSliderDto>().ReverseMap();
            CreateMap<HeroSlider, CreateHeroSliderDto>().ReverseMap();
            CreateMap<HeroSlider, UpdateHeroSliderDto>().ReverseMap();
            CreateMap<HeroSlider, GetHeroSliderByIdDto>().ReverseMap();
            CreateMap<HeroSlider, HeroSliderModelViewModel>().ReverseMap();
            CreateMap<ResultHeroSliderDto, HeroSliderModelViewModel>().ReverseMap();
            CreateMap<HeroButton, HeroButtonViewModel>().ReverseMap();
            CreateMap<HeroButton, HeroButtonDto>().ReverseMap();
            CreateMap<HeroButtonDto, HeroButtonViewModel>().ReverseMap();

            CreateMap<CounterStats, ResultCounterStatsDto>().ReverseMap();
            CreateMap<CounterStats, CreateCounterStatsDto>().ReverseMap();
            CreateMap<CounterStats, UpdateCounterStatsDto>().ReverseMap();
            CreateMap<CounterStats, GetCounterStatsByIdDto>().ReverseMap();
            CreateMap<ResultCounterStatsDto, UpdateCounterStatsDto>().ReverseMap();
            CreateMap<CounterStats, CounterStatsViewModel>().ReverseMap();
            CreateMap<ResultCounterStatsDto, CounterStatsViewModel>().ReverseMap();

            CreateMap<BannerContact, ResultBannerContactDto>().ReverseMap();
            CreateMap<BannerContact, CreateBannerContactDto>().ReverseMap();
            CreateMap<BannerContact, UpdateBannerContactDto>().ReverseMap();
            CreateMap<BannerContact, GetBannerContactByIdDto>().ReverseMap();
            CreateMap<ResultBannerContactDto, UpdateBannerContactDto>().ReverseMap();
            CreateMap<BannerContact, BannerContactViewModel>().ReverseMap();
            CreateMap<ResultBannerContactDto, BannerContactViewModel>().ReverseMap();

            CreateMap<OfferPackage, ResultOfferPackageDto>().ReverseMap();
            CreateMap<OfferPackage, CreateOfferPackageDto>().ReverseMap();
            CreateMap<OfferPackage, UpdateOfferPackageDto>().ReverseMap();
            CreateMap<OfferPackage, GetOfferPackageByIdDto>().ReverseMap();
            CreateMap<OfferPackage, OfferPackageViewModel>().ReverseMap();
            CreateMap<ResultOfferPackageDto, OfferPackageViewModel>().ReverseMap();

            CreateMap<SearchForm, ResultSearchFormDto>().ReverseMap();
            CreateMap<SearchForm, CreateSearchFormDto>().ReverseMap();
            CreateMap<SearchForm, UpdateSearchFormDto>().ReverseMap();
            CreateMap<SearchForm, GetSearchFormByIdDto>().ReverseMap();
            CreateMap<SearchForm, SearchFormViewModel>().ReverseMap();
            CreateMap<ResultSearchFormDto, SearchFormViewModel>().ReverseMap();

            CreateMap<AboutUs, ResultAboutUsDto>().ReverseMap();
            CreateMap<AboutUs, CreateAboutUsDto>().ReverseMap();
            CreateMap<AboutUs, UpdateAboutUsDto>().ReverseMap();
            CreateMap<AboutUs, GetAboutUsByIdDto>().ReverseMap();
            CreateMap<AboutUs, AboutUsViewModel>().ReverseMap();
            CreateMap<ResultAboutUsDto, AboutUsViewModel>().ReverseMap();

            CreateMap<TourPackagesSection, ResultTourPackagesSectionDto>().ReverseMap();
            CreateMap<TourPackagesSection, CreateTourPackagesSectionDto>().ReverseMap();
            CreateMap<TourPackagesSection, UpdateTourPackagesSectionDto>().ReverseMap();
            CreateMap<TourPackagesSection, GetTourPackagesSectionByIdDto>().ReverseMap();
            CreateMap<TourPackagesSection, TourPackagesViewModel>().ReverseMap();
            CreateMap<ResultTourPackagesSectionDto, TourPackagesViewModel>().ReverseMap();
            CreateMap<TourPlanDay, TourPlanDayDto>().ReverseMap();
            CreateMap<TourPricing, TourPricingDto>().ReverseMap();
            CreateMap<TourPlanDayDto, TourPlanDayViewModel>().ReverseMap();
            CreateMap<TourPricingDto, TourPricingViewModel>().ReverseMap();

            CreateMap<Reservation, ResultReservationDto>().ReverseMap();
            CreateMap<Reservation, CreateReservationDto>().ReverseMap();
            CreateMap<CreateReviewInputViewModel, CreateReviewDto>().ReverseMap();
            CreateMap<CreateReservationInputViewModel, CreateReservationDto>().ReverseMap();
        }
    }
}
