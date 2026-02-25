using MongoDB.Driver;
using MongoDB.Bson;
using Vitour.Entities;
using Vitour.Enums;
using Vitour.Settings;

namespace Vitour.SeedData
{
    public static class SeedData
    {
        public static async Task SeedAsync(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var settings = scope.ServiceProvider.GetRequiredService<IDatabaseSettings>();
            var client = scope.ServiceProvider.GetRequiredService<IMongoClient>();
            var database = client.GetDatabase(settings.DatabaseName);

            await SeedCategoriesAsync(database, settings.CategoryCollectionName);
            await SeedDestinationsAsync(database, settings.DestinationCollectionName);
            await SeedToursAsync(database, settings.TourCollectionName, settings.CategoryCollectionName, settings.DestinationCollectionName);
            await SeedSearchFormAsync(database, settings.SearchFormCollectionName);
            await SeedAboutUsAsync(database, settings.AboutUsCollectionName);
            await SeedTourPackagesSectionAsync(database, settings.TourPackagesSectionCollectionName, settings.TourCollectionName);
            await SeedActivitiesAsync(database, settings.ActivityCollectionName);
            await SeedAdventuresAsync(database, settings.AdventureCollectionName, settings.TourCollectionName);
            await SeedReviewsAsync(database, settings.ReviewCollectionName);
            await SeedTestimonialsAsync(database, settings.TestimonialCollectionName);
            await SeedBrandsAsync(database, settings.BrandCollectionName);
            await SeedBlogPostsAsync(database, settings.BlogPostCollectionName, settings.CategoryCollectionName);
            await SeedSocialMediasAsync(database, settings.SocialMediaCollectionName);
            await SeedHeroSlidersAsync(database, settings.HeroSliderCollectionName);
            await SeedCounterStatsAsync(database, settings.CounterStatsCollectionName);
            await SeedBannerContactAsync(database, settings.BannerContactCollectionName);
            await SeedOfferPackagesAsync(database, settings.OfferPackageCollectionName, settings.TourCollectionName);
            await NormalizeLegacyDocumentsAsync(database, settings);
        }

        private static async Task NormalizeLegacyDocumentsAsync(IMongoDatabase db, IDatabaseSettings settings)
        {
            var counterStatsCollection = db.GetCollection<BsonDocument>(settings.CounterStatsCollectionName);
            var counterStatsLegacyUnset = Builders<BsonDocument>.Update
                .Unset("CtaTitle")
                .Unset("CtaDescription")
                .Unset("CtaButtonText")
                .Unset("CtaButtonUrl")
                .Unset("CtaImageUrl");
            await counterStatsCollection.UpdateManyAsync(FilterDefinition<BsonDocument>.Empty, counterStatsLegacyUnset);

            var destinationCollection = db.GetCollection<BsonDocument>(settings.DestinationCollectionName);
            var destinationLegacyUnset = Builders<BsonDocument>.Update
                .Unset("DestinationTourPrice");
            await destinationCollection.UpdateManyAsync(FilterDefinition<BsonDocument>.Empty, destinationLegacyUnset);
        }

        private static async Task SeedCategoriesAsync(IMongoDatabase db, string collectionName)
        {
            var collection = db.GetCollection<Category>(collectionName);
            var categories = new List<Category>
            {
                new Category { CategoryName = "Adventure Tour", CategoryStatus = true },
                new Category { CategoryName = "Cultural Tour", CategoryStatus = true },
                new Category { CategoryName = "Wildlife Safari", CategoryStatus = true },
                new Category { CategoryName = "Beach & Island", CategoryStatus = true },
                new Category { CategoryName = "City Explorer", CategoryStatus = true },
                new Category { CategoryName = "Mountain Trekking", CategoryStatus = true }
            };

            var categoryCount = await collection.CountDocumentsAsync(FilterDefinition<Category>.Empty);
            if (categoryCount == 0)
            {
                await collection.InsertManyAsync(categories);
                return;
            }

            var activeCategoryCount = await collection.CountDocumentsAsync(x => x.CategoryStatus);
            if (activeCategoryCount == 0)
            {
                var activateAll = Builders<Category>.Update.Set(x => x.CategoryStatus, true);
                await collection.UpdateManyAsync(FilterDefinition<Category>.Empty, activateAll);
            }
        }

        private static async Task SeedDestinationsAsync(IMongoDatabase db, string collectionName)
        {
            var collection = db.GetCollection<Destination>(collectionName);
            if (await collection.CountDocumentsAsync(FilterDefinition<Destination>.Empty) > 0) return;

            var destinations = new List<Destination>
            {
                new Destination
                {
                    DestinationName = "Cappadocia",
                    DestinationTourCount = 8,
                    DestinationTourImageUrl = "/assets/images/page/destination1.jpg",
                    DestinationStatus = true
                },
                new Destination
                {
                    DestinationName = "Bali",
                    DestinationTourCount = 12,
                    DestinationTourImageUrl = "/assets/images/page/destination2.jpg",
                    DestinationStatus = true
                },
                new Destination
                {
                    DestinationName = "Santorini",
                    DestinationTourCount = 6,
                    DestinationTourImageUrl = "/assets/images/page/destination3.jpg",
                    DestinationStatus = true
                },
                new Destination
                {
                    DestinationName = "Machu Picchu",
                    DestinationTourCount = 4,
                    DestinationTourImageUrl = "/assets/images/page/destination4.jpg",
                    DestinationStatus = true
                },
                new Destination
                {
                    DestinationName = "Dubai",
                    DestinationTourCount = 10,
                    DestinationTourImageUrl = "/assets/images/page/destination5.jpg",
                    DestinationStatus = true
                },
                new Destination
                {
                    DestinationName = "Swiss Alps",
                    DestinationTourCount = 5,
                    DestinationTourImageUrl = "/assets/images/page/destination6.jpg",
                    DestinationStatus = true
                }
            };

            await collection.InsertManyAsync(destinations);
        }

        private static async Task SeedToursAsync(IMongoDatabase db, string collectionName, string categoryCollectionName, string destinationCollectionName)
        {
            var collection = db.GetCollection<Tour>(collectionName);
            if (await collection.CountDocumentsAsync(FilterDefinition<Tour>.Empty) > 0) return;

            var tours = new List<Tour>
            {
                new Tour
                {
                    Title = "Cappadocia Hot Air Balloon & Cave Tour",
                    Description = "Experience the magic of Cappadocia with a sunrise hot air balloon ride over fairy chimneys, followed by guided tours of underground cities and ancient cave churches.",
                    CoverImageUrl = "/assets/images/page/tour1.jpg",
                    Badge = "Best Seller",
                    DayCount = 4,
                    PersonalCount = 12,
                    Capacity = 20,
                    Price = 850,
                    DiscountedPrice = 699,
                    IsStatus = true,
                    StarCount = 4.8m,
                    IsFeatured = true,
                    LocationCountry = "Turkey",
                    LocationCity = "Nevşehir",
                    LocationAddress = "Göreme Open Air Museum, Göreme",
                    Latitude = 38.6431,
                    Longitude = 34.8287,
                    DepartureLocation = "Istanbul Airport",
                    DepartureTime = "06:00 AM",
                    ReturnTime = "08:00 PM",
                    ImageUrls = new List<string>
                    {
                        "/assets/images/page/tour1-1.jpg",
                        "/assets/images/page/tour1-2.jpg",
                        "/assets/images/page/tour1-3.jpg"
                    },
                    AdvanceFacilitiesDescription = "Private transfers, 4-star cave hotel accommodation, professional English-speaking guide, all entrance fees included.",
                    WhatToExpect = new List<string>
                    {
                        "Sunrise hot air balloon ride over fairy chimneys",
                        "Guided tour of Göreme Open Air Museum",
                        "Underground city exploration in Derinkuyu",
                        "Pottery workshop in Avanos"
                    },
                    Included = new List<string>
                    {
                        "Hot air balloon ride",
                        "4-star cave hotel (3 nights)",
                        "Daily breakfast & dinner",
                        "Airport transfers",
                        "Professional guide"
                    },
                    Excluded = new List<string>
                    {
                        "International flights",
                        "Travel insurance",
                        "Personal expenses",
                        "Lunch meals"
                    },
                    Amenities = new List<string>
                    {
                        "Free Wi-Fi",
                        "Air Conditioning",
                        "Swimming Pool",
                        "Spa & Wellness"
                    },
                    TourPlan = new List<TourPlanDay>
                    {
                        new TourPlanDay
                        {
                            DayNumber = 1,
                            Title = "Arrival & Göreme Sunset",
                            Description = "Arrive in Cappadocia, transfer to cave hotel, evening sunset viewing at Rose Valley.",
                            Highlights = new List<string> { "Airport pickup", "Cave hotel check-in", "Rose Valley sunset" }
                        },
                        new TourPlanDay
                        {
                            DayNumber = 2,
                            Title = "Hot Air Balloon & North Tour",
                            Description = "Early morning balloon ride followed by visits to Göreme Open Air Museum, Avanos pottery town, and Paşabağ.",
                            Highlights = new List<string> { "Balloon ride at sunrise", "Göreme museum", "Pottery workshop" }
                        },
                        new TourPlanDay
                        {
                            DayNumber = 3,
                            Title = "Underground Cities & Valleys",
                            Description = "Explore Derinkuyu underground city, hike through Ihlara Valley, visit Selime Monastery.",
                            Highlights = new List<string> { "Derinkuyu underground city", "Ihlara Valley hike", "Selime Monastery" }
                        },
                        new TourPlanDay
                        {
                            DayNumber = 4,
                            Title = "Departure",
                            Description = "Free morning for shopping at local markets, then transfer to airport.",
                            Highlights = new List<string> { "Local market visit", "Airport transfer" }
                        }
                    },
                    Pricings = new List<TourPricing>
                    {
                        new TourPricing { Label = "Adult (12+)", Price = 699, ExtraServicePrice = 50 },
                        new TourPricing { Label = "Child (2-11)", Price = 399, ExtraServicePrice = 30 },
                        new TourPricing { Label = "Infant (0-2)", Price = 0, ExtraServicePrice = 0 }
                    }
                },
                new Tour
                {
                    Title = "Bali Sacred Temple & Rice Terrace Retreat",
                    Description = "A spiritual and cultural journey through Bali's most iconic temples, emerald rice terraces, and traditional Balinese villages.",
                    CoverImageUrl = "/assets/images/page/tour2.jpg",
                    Badge = "Popular",
                    DayCount = 5,
                    PersonalCount = 8,
                    Capacity = 15,
                    Price = 1200,
                    DiscountedPrice = 980,
                    IsStatus = true,
                    StarCount = 4.6m,
                    IsFeatured = true,
                    LocationCountry = "Indonesia",
                    LocationCity = "Bali",
                    LocationAddress = "Ubud, Bali",
                    Latitude = -8.5069,
                    Longitude = 115.2625,
                    DepartureLocation = "Ngurah Rai International Airport",
                    DepartureTime = "09:00 AM",
                    ReturnTime = "06:00 PM",
                    ImageUrls = new List<string>
                    {
                        "/assets/images/page/tour2-1.jpg",
                        "/assets/images/page/tour2-2.jpg"
                    },
                    AdvanceFacilitiesDescription = "Luxury eco-resort accommodation, traditional Balinese spa treatments, private driver throughout the trip.",
                    WhatToExpect = new List<string>
                    {
                        "Visit Tanah Lot and Uluwatu temples at sunset",
                        "Walk through Tegallalang rice terraces",
                        "Traditional Balinese cooking class",
                        "Kecak fire dance performance"
                    },
                    Included = new List<string>
                    {
                        "Eco-resort (4 nights)",
                        "Daily breakfast",
                        "Private driver & guide",
                        "Entrance fees",
                        "Cooking class"
                    },
                    Excluded = new List<string>
                    {
                        "International flights",
                        "Visa fees",
                        "Travel insurance"
                    },
                    Amenities = new List<string>
                    {
                        "Infinity Pool",
                        "Spa & Massage",
                        "Free Wi-Fi",
                        "Yoga Sessions"
                    },
                    TourPlan = new List<TourPlanDay>
                    {
                        new TourPlanDay { DayNumber = 1, Title = "Arrival in Ubud", Description = "Airport pickup and transfer to eco-resort, welcome dinner.", Highlights = new List<string> { "Airport transfer", "Welcome dinner" } },
                        new TourPlanDay { DayNumber = 2, Title = "Temples & Rice Terraces", Description = "Morning visit to Tegallalang rice terraces, afternoon Tirta Empul water temple.", Highlights = new List<string> { "Rice terraces", "Water temple purification" } },
                        new TourPlanDay { DayNumber = 3, Title = "Cooking Class & Monkey Forest", Description = "Balinese cooking class in the morning, Sacred Monkey Forest in the afternoon.", Highlights = new List<string> { "Cooking class", "Monkey Forest" } },
                        new TourPlanDay { DayNumber = 4, Title = "Beach & Sunset", Description = "Day trip to Uluwatu, cliff-top temple visit, Kecak fire dance at sunset.", Highlights = new List<string> { "Uluwatu Temple", "Kecak dance" } },
                        new TourPlanDay { DayNumber = 5, Title = "Departure", Description = "Free morning, airport transfer.", Highlights = new List<string> { "Souvenir shopping", "Airport transfer" } }
                    },
                    Pricings = new List<TourPricing>
                    {
                        new TourPricing { Label = "Adult (12+)", Price = 980, ExtraServicePrice = 75 },
                        new TourPricing { Label = "Child (2-11)", Price = 550, ExtraServicePrice = 40 }
                    }
                },
                new Tour
                {
                    Title = "Santorini Island Hopping & Wine Tasting",
                    Description = "Sail through the crystal-clear Aegean Sea, explore volcanic beaches, and taste world-class wines on the most romantic Greek island.",
                    CoverImageUrl = "/assets/images/page/tour3.jpg",
                    Badge = "Romantic",
                    DayCount = 3,
                    PersonalCount = 6,
                    Capacity = 10,
                    Price = 750,
                    DiscountedPrice = 650,
                    IsStatus = true,
                    StarCount = 4.9m,
                    IsFeatured = true,
                    LocationCountry = "Greece",
                    LocationCity = "Santorini",
                    LocationAddress = "Oia, Santorini",
                    Latitude = 36.4618,
                    Longitude = 25.3753,
                    DepartureLocation = "Athens Airport",
                    DepartureTime = "07:30 AM",
                    ReturnTime = "09:00 PM",
                    ImageUrls = new List<string>
                    {
                        "/assets/images/page/tour3-1.jpg",
                        "/assets/images/page/tour3-2.jpg"
                    },
                    AdvanceFacilitiesDescription = "Boutique hotel in Oia with caldera view, private catamaran cruise, sommelier-led wine tasting.",
                    WhatToExpect = new List<string>
                    {
                        "Private catamaran cruise to volcanic hot springs",
                        "Wine tasting at Santo Wines",
                        "Sunset dinner in Oia",
                        "Red Beach & Akrotiri archaeological site"
                    },
                    Included = new List<string>
                    {
                        "Boutique hotel (2 nights)",
                        "Daily breakfast",
                        "Catamaran cruise",
                        "Wine tasting",
                        "Airport transfers"
                    },
                    Excluded = new List<string>
                    {
                        "International flights",
                        "Travel insurance",
                        "Lunch & dinner (except day 1)"
                    },
                    Amenities = new List<string>
                    {
                        "Caldera View",
                        "Free Wi-Fi",
                        "Rooftop Terrace",
                        "Concierge Service"
                    },
                    TourPlan = new List<TourPlanDay>
                    {
                        new TourPlanDay { DayNumber = 1, Title = "Arrival & Oia Exploration", Description = "Arrive in Santorini, explore the blue-domed churches of Oia, sunset welcome dinner.", Highlights = new List<string> { "Blue dome walk", "Sunset dinner" } },
                        new TourPlanDay { DayNumber = 2, Title = "Catamaran Cruise & Wine", Description = "Full-day catamaran cruise with swim stops, afternoon wine tasting at Santo Wines.", Highlights = new List<string> { "Catamaran cruise", "Volcanic hot springs", "Wine tasting" } },
                        new TourPlanDay { DayNumber = 3, Title = "Red Beach & Departure", Description = "Morning visit to Red Beach and Akrotiri ruins, airport transfer.", Highlights = new List<string> { "Red Beach", "Akrotiri ruins" } }
                    },
                    Pricings = new List<TourPricing>
                    {
                        new TourPricing { Label = "Adult (12+)", Price = 650, ExtraServicePrice = 60 },
                        new TourPricing { Label = "Child (2-11)", Price = 350, ExtraServicePrice = 30 }
                    }
                },
                new Tour
                {
                    Title = "Dubai Desert Safari & City Highlights",
                    Description = "From towering skyscrapers to golden sand dunes — experience the best of modern luxury and ancient Arabian culture in Dubai.",
                    CoverImageUrl = "/assets/images/page/tour4.jpg",
                    Badge = "Luxury",
                    DayCount = 4,
                    PersonalCount = 10,
                    Capacity = 20,
                    Price = 1500,
                    DiscountedPrice = 1299,
                    IsStatus = true,
                    StarCount = 4.7m,
                    IsFeatured = false,
                    LocationCountry = "UAE",
                    LocationCity = "Dubai",
                    LocationAddress = "Downtown Dubai",
                    Latitude = 25.1972,
                    Longitude = 55.2744,
                    DepartureLocation = "Dubai International Airport",
                    DepartureTime = "10:00 AM",
                    ReturnTime = "07:00 PM",
                    ImageUrls = new List<string>
                    {
                        "/assets/images/page/tour4-1.jpg",
                        "/assets/images/page/tour4-2.jpg"
                    },
                    AdvanceFacilitiesDescription = "5-star hotel accommodation, luxury 4x4 desert safari, VIP Burj Khalifa access, private yacht dinner cruise.",
                    WhatToExpect = new List<string>
                    {
                        "Burj Khalifa At The Top experience",
                        "Desert safari with BBQ dinner",
                        "Dubai Marina yacht dinner cruise",
                        "Gold & Spice Souk walking tour"
                    },
                    Included = new List<string>
                    {
                        "5-star hotel (3 nights)",
                        "Daily breakfast & 2 dinners",
                        "Desert safari with BBQ",
                        "Burj Khalifa ticket",
                        "Yacht cruise"
                    },
                    Excluded = new List<string>
                    {
                        "International flights",
                        "Visa fees",
                        "Shopping expenses"
                    },
                    Amenities = new List<string>
                    {
                        "Luxury Transport",
                        "Free Wi-Fi",
                        "Private Pool",
                        "Butler Service"
                    },
                    TourPlan = new List<TourPlanDay>
                    {
                        new TourPlanDay { DayNumber = 1, Title = "Arrival & City Tour", Description = "Airport pickup, Burj Khalifa visit, Dubai Mall exploration.", Highlights = new List<string> { "Burj Khalifa", "Dubai Fountain show" } },
                        new TourPlanDay { DayNumber = 2, Title = "Desert Safari", Description = "Morning at leisure, afternoon desert safari with dune bashing, camel ride, BBQ dinner.", Highlights = new List<string> { "Dune bashing", "Camel ride", "BBQ dinner under stars" } },
                        new TourPlanDay { DayNumber = 3, Title = "Old Dubai & Marina", Description = "Gold Souk & Spice Souk tour, afternoon at Dubai Marina, evening yacht dinner cruise.", Highlights = new List<string> { "Gold Souk", "Yacht cruise dinner" } },
                        new TourPlanDay { DayNumber = 4, Title = "Departure", Description = "Free morning for shopping at Mall of the Emirates, airport transfer.", Highlights = new List<string> { "Shopping", "Airport transfer" } }
                    },
                    Pricings = new List<TourPricing>
                    {
                        new TourPricing { Label = "Adult (12+)", Price = 1299, ExtraServicePrice = 100 },
                        new TourPricing { Label = "Child (2-11)", Price = 699, ExtraServicePrice = 50 }
                    }
                },
                new Tour
                {
                    Title = "Machu Picchu Inca Trail Expedition",
                    Description = "Trek the legendary Inca Trail through cloud forests and mountain passes to reach the iconic Lost City of the Incas.",
                    CoverImageUrl = "/assets/images/page/tour5.jpg",
                    Badge = "Adventure",
                    DayCount = 6,
                    PersonalCount = 8,
                    Capacity = 12,
                    Price = 1800,
                    DiscountedPrice = 1599,
                    IsStatus = true,
                    StarCount = 4.9m,
                    IsFeatured = true,
                    LocationCountry = "Peru",
                    LocationCity = "Cusco",
                    LocationAddress = "Machu Picchu, Cusco Region",
                    Latitude = -13.1631,
                    Longitude = -72.5450,
                    DepartureLocation = "Cusco Airport",
                    DepartureTime = "05:00 AM",
                    ReturnTime = "06:00 PM",
                    ImageUrls = new List<string>
                    {
                        "/assets/images/page/tour5-1.jpg",
                        "/assets/images/page/tour5-2.jpg"
                    },
                    AdvanceFacilitiesDescription = "Experienced trekking guides, camping equipment, porters for luggage, acclimatization support in Cusco.",
                    WhatToExpect = new List<string>
                    {
                        "4-day Inca Trail trek to Machu Picchu",
                        "Sunrise at Sun Gate (Inti Punku)",
                        "Cusco city tour with Sacsayhuamán",
                        "Sacred Valley market visit"
                    },
                    Included = new List<string>
                    {
                        "Hotel in Cusco (2 nights)",
                        "Camping equipment (3 nights)",
                        "All meals during trek",
                        "Inca Trail permit",
                        "Professional trekking guide"
                    },
                    Excluded = new List<string>
                    {
                        "International flights",
                        "Sleeping bag rental",
                        "Travel insurance",
                        "Tips for guides & porters"
                    },
                    Amenities = new List<string>
                    {
                        "Trekking Poles",
                        "First Aid Kit",
                        "Oxygen Supply",
                        "Porter Service"
                    },
                    TourPlan = new List<TourPlanDay>
                    {
                        new TourPlanDay { DayNumber = 1, Title = "Arrival in Cusco", Description = "Arrive in Cusco, acclimatization day, evening city walking tour.", Highlights = new List<string> { "Plaza de Armas", "Acclimatization" } },
                        new TourPlanDay { DayNumber = 2, Title = "Sacred Valley", Description = "Full day Sacred Valley tour visiting Pisac ruins and Ollantaytambo.", Highlights = new List<string> { "Pisac market", "Ollantaytambo fortress" } },
                        new TourPlanDay { DayNumber = 3, Title = "Inca Trail Day 1", Description = "Begin the Inca Trail trek, hike to Wayllabamba campsite.", Highlights = new List<string> { "Trail start at KM 82", "Cloud forest walk" } },
                        new TourPlanDay { DayNumber = 4, Title = "Inca Trail Day 2 - Dead Woman's Pass", Description = "The most challenging day — cross Dead Woman's Pass at 4,215m elevation.", Highlights = new List<string> { "Dead Woman's Pass", "Panoramic mountain views" } },
                        new TourPlanDay { DayNumber = 5, Title = "Inca Trail Day 3 - Sun Gate", Description = "Early morning hike to Sun Gate for the first view of Machu Picchu at sunrise.", Highlights = new List<string> { "Sun Gate sunrise", "Machu Picchu guided tour" } },
                        new TourPlanDay { DayNumber = 6, Title = "Departure", Description = "Train back to Cusco, free time, airport transfer.", Highlights = new List<string> { "Vistadome train", "Cusco shopping" } }
                    },
                    Pricings = new List<TourPricing>
                    {
                        new TourPricing { Label = "Adult (12+)", Price = 1599, ExtraServicePrice = 120 },
                        new TourPricing { Label = "Youth (16-25)", Price = 1350, ExtraServicePrice = 90 }
                    }
                },
                new Tour
                {
                    Title = "Swiss Alps Scenic Train & Lake Cruise",
                    Description = "Ride the world-famous Glacier Express, cruise on Lake Lucerne, and discover charming Alpine villages surrounded by snow-capped peaks.",
                    CoverImageUrl = "/assets/images/page/tour6.jpg",
                    Badge = "Scenic",
                    DayCount = 5,
                    PersonalCount = 10,
                    Capacity = 16,
                    Price = 2200,
                    DiscountedPrice = 1899,
                    IsStatus = true,
                    StarCount = 4.8m,
                    IsFeatured = false,
                    LocationCountry = "Switzerland",
                    LocationCity = "Lucerne",
                    LocationAddress = "Lucerne City Center",
                    Latitude = 47.0502,
                    Longitude = 8.3093,
                    DepartureLocation = "Zurich Airport",
                    DepartureTime = "08:00 AM",
                    ReturnTime = "05:00 PM",
                    ImageUrls = new List<string>
                    {
                        "/assets/images/page/tour6-1.jpg",
                        "/assets/images/page/tour6-2.jpg"
                    },
                    AdvanceFacilitiesDescription = "First-class Glacier Express tickets, lakeside boutique hotels, Swiss Travel Pass included.",
                    WhatToExpect = new List<string>
                    {
                        "Glacier Express panoramic train ride",
                        "Lake Lucerne steamboat cruise",
                        "Mount Pilatus cable car experience",
                        "Chocolate & cheese tasting workshops"
                    },
                    Included = new List<string>
                    {
                        "Boutique hotels (4 nights)",
                        "Daily breakfast",
                        "Swiss Travel Pass",
                        "Glacier Express 1st class",
                        "Guided excursions"
                    },
                    Excluded = new List<string>
                    {
                        "International flights",
                        "Lunch & dinner",
                        "Travel insurance"
                    },
                    Amenities = new List<string>
                    {
                        "Panoramic Views",
                        "Free Wi-Fi",
                        "Mountain Gear Rental",
                        "Welcome Package"
                    },
                    TourPlan = new List<TourPlanDay>
                    {
                        new TourPlanDay { DayNumber = 1, Title = "Arrival in Lucerne", Description = "Arrive in Zurich, transfer to Lucerne, afternoon walking tour of Old Town.", Highlights = new List<string> { "Chapel Bridge", "Old Town walk" } },
                        new TourPlanDay { DayNumber = 2, Title = "Mount Pilatus", Description = "Cable car ride to Mount Pilatus summit, panoramic Alpine views, toboggan run.", Highlights = new List<string> { "Pilatus summit", "Alpine coaster" } },
                        new TourPlanDay { DayNumber = 3, Title = "Glacier Express", Description = "Full day on the Glacier Express from Lucerne to Zermatt through 91 tunnels and 291 bridges.", Highlights = new List<string> { "Glacier Express", "Oberalp Pass" } },
                        new TourPlanDay { DayNumber = 4, Title = "Zermatt & Matterhorn", Description = "Visit Zermatt village, Gornergrat railway for Matterhorn views, chocolate workshop.", Highlights = new List<string> { "Matterhorn view", "Chocolate tasting" } },
                        new TourPlanDay { DayNumber = 5, Title = "Lake Cruise & Departure", Description = "Morning steamboat cruise on Lake Lucerne, transfer to Zurich airport.", Highlights = new List<string> { "Lake cruise", "Swiss souvenir shopping" } }
                    },
                    Pricings = new List<TourPricing>
                    {
                        new TourPricing { Label = "Adult (12+)", Price = 1899, ExtraServicePrice = 150 },
                        new TourPricing { Label = "Child (2-11)", Price = 999, ExtraServicePrice = 80 },
                        new TourPricing { Label = "Senior (65+)", Price = 1699, ExtraServicePrice = 100 }
                    }
                }
            };

            var categoryCollection = db.GetCollection<Category>(categoryCollectionName);
            var destinationCollection = db.GetCollection<Destination>(destinationCollectionName);
            var categories = await categoryCollection.Find(FilterDefinition<Category>.Empty).ToListAsync();
            var destinations = await destinationCollection.Find(FilterDefinition<Destination>.Empty).ToListAsync();

            string FindCategoryId(string categoryName)
            {
                return categories.FirstOrDefault(x => string.Equals(x.CategoryName, categoryName, StringComparison.OrdinalIgnoreCase))?.CategoryId
                    ?? categories.FirstOrDefault()?.CategoryId
                    ?? string.Empty;
            }

            string FindDestinationId(string destinationName)
            {
                return destinations.FirstOrDefault(x => string.Equals(x.DestinationName, destinationName, StringComparison.OrdinalIgnoreCase))?.DestinationId
                    ?? destinations.FirstOrDefault()?.DestinationId
                    ?? string.Empty;
            }

            foreach (var tour in tours)
            {
                if (tour.Title.Contains("Cappadocia", StringComparison.OrdinalIgnoreCase))
                {
                    tour.CategoryId = FindCategoryId("Adventure Tour");
                    tour.DestinationId = FindDestinationId("Cappadocia");
                }
                else if (tour.Title.Contains("Bali", StringComparison.OrdinalIgnoreCase))
                {
                    tour.CategoryId = FindCategoryId("Cultural Tour");
                    tour.DestinationId = FindDestinationId("Bali");
                }
                else if (tour.Title.Contains("Santorini", StringComparison.OrdinalIgnoreCase))
                {
                    tour.CategoryId = FindCategoryId("Beach & Island");
                    tour.DestinationId = FindDestinationId("Santorini");
                }
                else if (tour.Title.Contains("Dubai", StringComparison.OrdinalIgnoreCase))
                {
                    tour.CategoryId = FindCategoryId("City Explorer");
                    tour.DestinationId = FindDestinationId("Dubai");
                }
                else if (tour.Title.Contains("Machu Picchu", StringComparison.OrdinalIgnoreCase))
                {
                    tour.CategoryId = FindCategoryId("Mountain Trekking");
                    tour.DestinationId = FindDestinationId("Machu Picchu");
                }
                else
                {
                    tour.CategoryId = FindCategoryId("Wildlife Safari");
                    tour.DestinationId = FindDestinationId("Swiss Alps");
                }
            }

            await collection.InsertManyAsync(tours);

            foreach (var destination in destinations)
            {
                var destinationTourCount = tours.Count(x => x.DestinationId == destination.DestinationId && x.IsStatus);
                var destinationUpdate = Builders<Destination>.Update.Set(x => x.DestinationTourCount, destinationTourCount);
                await destinationCollection.UpdateOneAsync(x => x.DestinationId == destination.DestinationId, destinationUpdate);
            }
        }

        private static async Task SeedSearchFormAsync(IMongoDatabase db, string collectionName)
        {
            var collection = db.GetCollection<SearchForm>(collectionName);
            if (await collection.CountDocumentsAsync(FilterDefinition<SearchForm>.Empty) > 0) return;

            var searchForm = new SearchForm
            {
                DestinationLabel = "Destination",
                DestinationDefaultValue = "Melborn ,Australia",
                DestinationOptions = new List<string>
                {
                    "Melborn ,Australia",
                    "HaNoi ,Vietnam",
                    "Tokyo , Janpan",
                    "Seoul , Korea"
                },
                TypeLabel = "Type",
                TypeDefaultValue = "Booking Type",
                TypeOptions = new List<string>
                {
                    "Booking Type",
                    "Adventure Tour",
                    "City Break",
                    "Family Tour"
                },
                DurationLabel = "Duration",
                DurationDefaultValue = "2-4 days tour",
                DurationOptions = new List<string>
                {
                    "2-4 days tour",
                    "3-6 days tour",
                    "4-8 days tour",
                    "5-10 days tour"
                },
                GuestsLabel = "Guests",
                GuestsDefaultValue = 0,
                SearchButtonText = "Search",
                PriceFilterLabel = "Filter By Price",
                LanguageLabel = "Language",
                LanguageDefaultValue = "English",
                LanguageOptions = new List<string>
                {
                    "English",
                    "Japan",
                    "Vietnames",
                    "Korea"
                },
                MonthLabel = "Any",
                MonthDefaultValue = "Month",
                MonthOptions = new List<string>
                {
                    "Month",
                    "1 Month",
                    "2 Month",
                    "3 Month"
                },
                StayDurationLabel = "Any",
                StayDurationDefaultValue = "Duration",
                StayDurationOptions = new List<string>
                {
                    "Duration",
                    "10-15 day",
                    "15-30 day",
                    "20-30 day"
                },
                FacilityOptions = new List<string>
                {
                    "Accepts Credit Cards",
                    "Car Parking",
                    "Free Coupons",
                    "Laundry Service",
                    "Outdoor Seating",
                    "Reservations",
                    "Restaurant",
                    "Smoking Allowed"
                },
                IsStatus = true
            };

            await collection.InsertOneAsync(searchForm);
        }

        private static async Task SeedAboutUsAsync(IMongoDatabase db, string collectionName)
        {
            var collection = db.GetCollection<AboutUs>(collectionName);
            if (await collection.CountDocumentsAsync(FilterDefinition<AboutUs>.Empty) > 0) return;

            var aboutUs = new AboutUs
            {
                TopImageUrls = new List<string>
                {
                    "/vitour/assets/images/avata/6.jpg",
                    "/vitour/assets/images/avata/5.jpg",
                    "/vitour/assets/images/avata/4.jpg",
                    "/vitour/assets/images/avata/3.jpg",
                    "/vitour/assets/images/avata/1.jpg",
                    "/vitour/assets/images/avata/2.jpg"
                },
                ClientText = "2,500 people booked Tommorow land Event in last 24 hours",
                VideoImageUrl = "/vitour/assets/images/about-us/image-video.png",
                VideoUrl = "https://www.youtube.com/watch?v=n9LgeoJE4EI",
                VideoMaskImageUrl = "/vitour/assets/images/about-us/vali.png",
                VideoEnjoyImageUrl = "/vitour/assets/images/page/enjoy.png",
                Subtitle = "Explore the world",
                Title = "Great opportunity for adventure & travels",
                Description = "Welcome to our Print 128 website! We are a professional and reliable printing company that offers a wide range of printing services.",
                FeatureTitle1 = "Trusted travel guide",
                FeatureDescription1 = "Welcome to our Print 128 wesit! company that offers a wide r",
                FeatureTitle2 = "Pesonalized Trips",
                FeatureDescription2 = "Welcome to our Print 128 wesit! company that offers a wide r",
                ButtonText = "More about us",
                ButtonUrl = "/about",
                ProfileImageUrl = "/vitour/assets/images/avata/10.jpg",
                ProfileNameImageUrl = "/vitour/assets/images/page/name.png",
                ProfileRoleText = "Ceo & Founder",
                MapCheckText = "Checkout Beautiful Places Arround the World.",
                IsStatus = true
            };

            await collection.InsertOneAsync(aboutUs);
        }

        private static async Task SeedTourPackagesSectionAsync(IMongoDatabase db, string collectionName, string tourCollectionName)
        {
            var collection = db.GetCollection<TourPackagesSection>(collectionName);
            if (await collection.CountDocumentsAsync(FilterDefinition<TourPackagesSection>.Empty) > 0) return;

            var tourCollection = db.GetCollection<Tour>(tourCollectionName);
            var tours = await tourCollection.Find(FilterDefinition<Tour>.Empty).ToListAsync();
            var tourIds = tours.Take(12).Select(x => x.TourId).ToList();
            var tabNames = tours
                .Select(x => x.LocationCity)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .Take(5)
                .ToList();

            var section = new TourPackagesSection
            {
                Subtitle = "Explore the world",
                Title = "Amazing Featured Tour Package the world",
                ViewAllButtonText = "View all tour",
                ViewAllButtonUrl = "/tours",
                MaxTourCountPerTab = 8,
                TabNames = tabNames,
                TourIds = tourIds,
                IsStatus = true
            };

            await collection.InsertOneAsync(section);
        }

        private static async Task SeedActivitiesAsync(IMongoDatabase db, string collectionName)
        {
            var collection = db.GetCollection<Activity>(collectionName);
            if (await collection.CountDocumentsAsync(FilterDefinition<Activity>.Empty) > 0) return;

            var activities = new List<Activity>
            {
                new Activity
                {
                    ActivitiesSubject = "Outdoor",
                    ActivitiesTitle = "Mountain Hiking",
                    ActivitiesSection1 = "Trek through breathtaking trails with experienced guides across the world's most stunning mountain ranges.",
                    ActivitiesSection2 = "All skill levels welcome — from gentle nature walks to challenging summit attempts.",
                    ActivitiesImageUrl = "/assets/images/page/activities1.jpg",
                    ActivitiesStatus = true
                },
                new Activity
                {
                    ActivitiesSubject = "Water Sports",
                    ActivitiesTitle = "Scuba Diving",
                    ActivitiesSection1 = "Explore vibrant coral reefs and encounter exotic marine life in crystal-clear tropical waters.",
                    ActivitiesSection2 = "PADI-certified instructors available for beginners and advanced divers alike.",
                    ActivitiesImageUrl = "/assets/images/page/activities2.jpg",
                    ActivitiesStatus = true
                },
                new Activity
                {
                    ActivitiesSubject = "Aerial",
                    ActivitiesTitle = "Hot Air Ballooning",
                    ActivitiesSection1 = "Float above stunning landscapes at sunrise and capture once-in-a-lifetime aerial photographs.",
                    ActivitiesSection2 = "Available in Cappadocia, Serengeti, and Napa Valley.",
                    ActivitiesImageUrl = "/assets/images/page/activities3.jpg",
                    ActivitiesStatus = true
                },
                new Activity
                {
                    ActivitiesSubject = "Cultural",
                    ActivitiesTitle = "Local Cooking Class",
                    ActivitiesSection1 = "Learn to prepare authentic regional dishes with local chefs using fresh market ingredients.",
                    ActivitiesSection2 = "Available in Bali, Tuscany, Bangkok, and Marrakech.",
                    ActivitiesImageUrl = "/assets/images/page/activities4.jpg",
                    ActivitiesStatus = true
                },
                new Activity
                {
                    ActivitiesSubject = "Adventure",
                    ActivitiesTitle = "Desert Safari",
                    ActivitiesSection1 = "Experience thrilling dune bashing, camel rides, and traditional Bedouin camp dinners under the stars.",
                    ActivitiesSection2 = "Sunset and overnight safari options available in Dubai, Morocco, and Rajasthan.",
                    ActivitiesImageUrl = "/assets/images/page/activities5.jpg",
                    ActivitiesStatus = true
                },
                new Activity
                {
                    ActivitiesSubject = "Nature",
                    ActivitiesTitle = "Wildlife Safari",
                    ActivitiesSection1 = "Get up close with majestic wildlife in their natural habitats — lions, elephants, and more.",
                    ActivitiesSection2 = "Expert naturalist guides ensure an unforgettable and responsible wildlife experience.",
                    ActivitiesImageUrl = "/assets/images/page/activities6.jpg",
                    ActivitiesStatus = true
                }
            };

            await collection.InsertManyAsync(activities);
        }

        private static async Task SeedAdventuresAsync(IMongoDatabase db, string collectionName, string tourCollectionName)
        {
            var collection = db.GetCollection<Adventure>(collectionName);
            if (await collection.CountDocumentsAsync(FilterDefinition<Adventure>.Empty) > 0) return;
            var tourCollection = db.GetCollection<Tour>(tourCollectionName);
            var tours = await tourCollection.Find(FilterDefinition<Tour>.Empty).ToListAsync();

            string FindTourId(string keyword)
            {
                return tours.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.Title) && x.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase))?.TourId
                    ?? tours.FirstOrDefault()?.TourId
                    ?? string.Empty;
            }

            var adventures = new List<Adventure>
            {
                new Adventure
                {
                    AdventureElementLocation = "Patagonia, Argentina",
                    ImageUrl = "/assets/images/page/adventure1.jpg",
                    AdventureElementUrl = string.Empty,
                    AdventureElementType = "Glacier Trekking",
                    AdventureElementTourCount = 3,
                    AdventureElementPrice = 1200,
                    TourId = FindTourId("Swiss Alps"),
                    AdventureElementStatus = true
                },
                new Adventure
                {
                    AdventureElementLocation = "Queenstown, New Zealand",
                    ImageUrl = "/assets/images/page/adventure2.jpg",
                    AdventureElementUrl = string.Empty,
                    AdventureElementType = "Bungee Jumping",
                    AdventureElementTourCount = 5,
                    AdventureElementPrice = 450,
                    TourId = FindTourId("Dubai"),
                    AdventureElementStatus = true
                },
                new Adventure
                {
                    AdventureElementLocation = "Serengeti, Tanzania",
                    ImageUrl = "/assets/images/page/adventure3.jpg",
                    AdventureElementUrl = string.Empty,
                    AdventureElementType = "Wildlife Safari",
                    AdventureElementTourCount = 7,
                    AdventureElementPrice = 2500,
                    TourId = FindTourId("Machu Picchu"),
                    AdventureElementStatus = true
                },
                new Adventure
                {
                    AdventureElementLocation = "Iceland",
                    ImageUrl = "/assets/images/page/adventure4.jpg",
                    AdventureElementUrl = string.Empty,
                    AdventureElementType = "Northern Lights",
                    AdventureElementTourCount = 4,
                    AdventureElementPrice = 1800,
                    TourId = FindTourId("Cappadocia"),
                    AdventureElementStatus = true
                }
            };

            await collection.InsertManyAsync(adventures);
        }

        private static async Task SeedReviewsAsync(IMongoDatabase db, string collectionName)
        {
            var collection = db.GetCollection<Review>(collectionName);
            if (await collection.CountDocumentsAsync(FilterDefinition<Review>.Empty) > 0) return;

            var reviews = new List<Review>
            {
                new Review
                {
                    NameSurname = "Emily Johnson",
                    Detail = "The Cappadocia tour was an absolute dream! The hot air balloon ride at sunrise was the highlight of my life. Our guide was incredibly knowledgeable and the cave hotel was magical.",
                    Score = 5,
                    ReviewState = ReviewState.Approved,
                    ReviewDate = DateTime.Now.AddDays(-15),
                    Toxicity = 0
                },
                new Review
                {
                    NameSurname = "Marco Rossi",
                    Detail = "Santorini exceeded all expectations. The catamaran cruise and wine tasting were perfectly organized. The sunset dinner in Oia was unforgettable.",
                    Score = 5,
                    ReviewState = ReviewState.Approved,
                    ReviewDate = DateTime.Now.AddDays(-12),
                    Toxicity = 0
                },
                new Review
                {
                    NameSurname = "Ayşe Yılmaz",
                    Detail = "Bali trip was well organized. The rice terraces were stunning and the cooking class was a wonderful experience. Highly recommend!",
                    Score = 4,
                    ReviewState = ReviewState.Approved,
                    ReviewDate = DateTime.Now.AddDays(-8),
                    Toxicity = 0
                },
                new Review
                {
                    NameSurname = "James Wilson",
                    Detail = "Dubai desert safari was thrilling! The dune bashing was amazing and the BBQ dinner under the stars was a fantastic experience.",
                    Score = 5,
                    ReviewState = ReviewState.Approved,
                    ReviewDate = DateTime.Now.AddDays(-5),
                    Toxicity = 0
                },
                new Review
                {
                    NameSurname = "Sophie Martin",
                    Detail = "Just submitted my review — waiting for approval. The Swiss Alps train journey was spectacular, looking forward to sharing more details!",
                    Score = 4,
                    ReviewState = ReviewState.Pending,
                    ReviewDate = DateTime.Now.AddDays(-2),
                    Toxicity = 0
                },
                new Review
                {
                    NameSurname = "Test User",
                    Detail = "This is a spam review with no real content about any tour.",
                    Score = 1,
                    ReviewState = ReviewState.Rejected,
                    ReviewDate = DateTime.Now.AddDays(-20),
                    Toxicity = 85
                }
            };

            await collection.InsertManyAsync(reviews);
        }

        private static async Task SeedTestimonialsAsync(IMongoDatabase db, string collectionName)
        {
            var collection = db.GetCollection<Testimonial>(collectionName);
            if (await collection.CountDocumentsAsync(FilterDefinition<Testimonial>.Empty) > 0) return;

            var testimonials = new List<Testimonial>
            {
                new Testimonial
                {
                    TestimonialName = "Laura Henderson",
                    TestimonialTitle = "Perfect Honeymoon Experience",
                    TestimonialComment = "Vitour made planning our honeymoon effortless. From the moment we booked to the day we returned, everything was handled with care and professionalism. The Santorini package was pure perfection.",
                    TestimonialImageUrl = "/assets/images/avata/7.jpg",
                    TestimonialStatus = true
                },
                new Testimonial
                {
                    TestimonialName = "Ahmed Al-Rashid",
                    TestimonialTitle = "Truly Personalized Luxury",
                    TestimonialComment = "I've traveled with many agencies, but Vitour stands out for their attention to detail. The Dubai luxury tour felt truly personalized — from the private yacht to the desert camp, every moment was exceptional.",
                    TestimonialImageUrl = "/assets/images/avata/8.jpg",
                    TestimonialStatus = true
                },
                new Testimonial
                {
                    TestimonialName = "Yuki Tanaka",
                    TestimonialTitle = "Life-Changing Trek",
                    TestimonialComment = "The Machu Picchu trek was life-changing. The guides were incredible, the camping arrangement was comfortable, and reaching the Sun Gate at sunrise brought tears to my eyes. Thank you Vitour!",
                    TestimonialImageUrl = "/assets/images/avata/9.jpg",
                    TestimonialStatus = true
                },
                new Testimonial
                {
                    TestimonialName = "Clara Müller",
                    TestimonialTitle = "Unforgettable Anniversary",
                    TestimonialComment = "We booked the Swiss Alps scenic train tour for our anniversary. The Glacier Express views were breathtaking and the lakeside hotel was charming. Vitour exceeded our expectations at every turn.",
                    TestimonialImageUrl = "/assets/images/avata/10.jpg",
                    TestimonialStatus = true
                }
            };

            await collection.InsertManyAsync(testimonials);
        }

        private static async Task SeedBrandsAsync(IMongoDatabase db, string collectionName)
        {
            var collection = db.GetCollection<Brand>(collectionName);
            if (await collection.CountDocumentsAsync(FilterDefinition<Brand>.Empty) > 0) return;

            var brands = new List<Brand>
            {
                new Brand { BrandName = "Turkish Airlines", BrandImageUrl = "/assets/images/brands/brand1.png", BrandStatus = true },
                new Brand { BrandName = "Emirates", BrandImageUrl = "/assets/images/brands/brand2.png", BrandStatus = true },
                new Brand { BrandName = "Booking.com", BrandImageUrl = "/assets/images/brands/brand3.png", BrandStatus = true },
                new Brand { BrandName = "TripAdvisor", BrandImageUrl = "/assets/images/brands/brand4.png", BrandStatus = true },
                new Brand { BrandName = "Airbnb", BrandImageUrl = "/assets/images/brands/brand5.png", BrandStatus = true }
            };

            await collection.InsertManyAsync(brands);
        }

        private static async Task SeedBlogPostsAsync(IMongoDatabase db, string collectionName, string categoryCollectionName)
        {
            var collection = db.GetCollection<BlogPost>(collectionName);
            if (await collection.CountDocumentsAsync(FilterDefinition<BlogPost>.Empty) > 0) return;
            var categoryCollection = db.GetCollection<Category>(categoryCollectionName);
            var categories = await categoryCollection.Find(FilterDefinition<Category>.Empty).ToListAsync();

            string FindCategoryId(string categoryName)
            {
                return categories.FirstOrDefault(x => string.Equals(x.CategoryName, categoryName, StringComparison.OrdinalIgnoreCase))?.CategoryId
                    ?? categories.FirstOrDefault()?.CategoryId
                    ?? string.Empty;
            }

            var blogPosts = new List<BlogPost>
            {
                new BlogPost
                {
                    CategoryId = FindCategoryId("Adventure Tour"),
                    BlogCategory = "Adventure Tour",
                    BlogDate = DateTime.Now.AddDays(-30),
                    BlogTitle = "10 Essential Packing Tips for Your First International Trip",
                    BlogShortDescription = "Packing smart can make or break your travel experience. From rolling your clothes to choosing versatile layers, here are our top 10 tips that seasoned travelers swear by.",
                    BlogContent = "<p>Packing smart can make or break your travel experience. Choose versatile clothing, use packing cubes, and keep your travel documents in one secure organizer.</p><p>Always carry a compact medical kit and leave enough space for return souvenirs. Prioritize lightweight items and keep important electronics in your cabin bag.</p>",
                    BlogTags = new List<string> { "packing", "travel", "tips" },
                    ReadMinute = 4,
                    BlogUrl = "/blog/packing-tips",
                    BlogCommentCount = 12,
                    BlogImageUrl = "/assets/images/blog/blog1.jpg",
                    BlogStatus = true
                },
                new BlogPost
                {
                    CategoryId = FindCategoryId("Cultural Tour"),
                    BlogCategory = "Cultural Tour",
                    BlogDate = DateTime.Now.AddDays(-20),
                    BlogTitle = "Why Cappadocia Should Be on Your 2025 Bucket List",
                    BlogShortDescription = "From sunrise hot air balloon rides over fairy chimneys to exploring ancient underground cities, Cappadocia offers an experience unlike any other destination on Earth.",
                    BlogContent = "<p>Cappadocia offers an unforgettable blend of landscape and history. Early morning balloon rides reveal a panorama of fairy chimneys and valleys unlike anywhere else.</p><p>Beyond the iconic photos, underground cities and open-air museums provide a deep cultural journey for travelers looking for more than sightseeing.</p>",
                    BlogTags = new List<string> { "cappadocia", "culture", "destination" },
                    ReadMinute = 5,
                    BlogUrl = "/blog/cappadocia-bucket-list",
                    BlogCommentCount = 24,
                    BlogImageUrl = "/assets/images/blog/blog2.jpg",
                    BlogStatus = true
                },
                new BlogPost
                {
                    CategoryId = FindCategoryId("Mountain Trekking"),
                    BlogCategory = "Mountain Trekking",
                    BlogDate = DateTime.Now.AddDays(-10),
                    BlogTitle = "Beginner's Guide to the Inca Trail: Everything You Need to Know",
                    BlogShortDescription = "Planning to hike the Inca Trail to Machu Picchu? This comprehensive guide covers permits, fitness preparation, what to pack, and altitude sickness prevention.",
                    BlogContent = "<p>The Inca Trail is one of the world’s classic trekking routes. Start your preparation early with cardio training and altitude awareness to ensure a safe journey.</p><p>Reserve permits in advance, choose reliable trekking operators, and prepare for varying weather conditions with layered clothing and waterproof gear.</p>",
                    BlogTags = new List<string> { "inca trail", "trekking", "machu picchu" },
                    ReadMinute = 6,
                    BlogUrl = "/blog/inca-trail-guide",
                    BlogCommentCount = 18,
                    BlogImageUrl = "/assets/images/blog/blog3.jpg",
                    BlogStatus = true
                },
                new BlogPost
                {
                    CategoryId = FindCategoryId("Cultural Tour"),
                    BlogCategory = "Cultural Tour",
                    BlogDate = DateTime.Now.AddDays(-3),
                    BlogTitle = "A Food Lover's Guide to Bali: Beyond Nasi Goreng",
                    BlogShortDescription = "Bali's culinary scene goes far beyond the famous nasi goreng. Explore the island's incredible food culture and the best spots to taste authentic Balinese cuisine.",
                    BlogContent = "<p>Bali’s food scene blends local recipes with modern dining. From night markets to beachside restaurants, every region has signature flavors worth discovering.</p><p>Try traditional warungs for authentic dishes, and include a local cooking class in your itinerary to understand Balinese ingredients and techniques.</p>",
                    BlogTags = new List<string> { "bali", "food", "culture" },
                    ReadMinute = 4,
                    BlogUrl = "/blog/bali-food-guide",
                    BlogCommentCount = 8,
                    BlogImageUrl = "/assets/images/blog/blog4.jpg",
                    BlogStatus = true
                }
            };

            await collection.InsertManyAsync(blogPosts);
        }

        private static async Task SeedSocialMediasAsync(IMongoDatabase db, string collectionName)
        {
            var collection = db.GetCollection<SocialMedia>(collectionName);
            if (await collection.CountDocumentsAsync(FilterDefinition<SocialMedia>.Empty) > 0) return;

            var socialMedias = new List<SocialMedia>
            {
                new SocialMedia
                {
                    SocialMediaName = "Facebook",
                    SocialMediaUrl = "https://www.facebook.com/vitour",
                    SocialMediaIcon = "icon-icon-2"
                },
                new SocialMedia
                {
                    SocialMediaName = "Instagram",
                    SocialMediaUrl = "https://www.instagram.com/vitour",
                    SocialMediaIcon = "icon-icon_03"
                },
                new SocialMedia
                {
                    SocialMediaName = "X (Twitter)",
                    SocialMediaUrl = "https://www.x.com/vitour",
                    SocialMediaIcon = "icon-x"
                },
                new SocialMedia
                {
                    SocialMediaName = "YouTube",
                    SocialMediaUrl = "https://www.youtube.com/vitour",
                    SocialMediaIcon = "icon-icon"
                }
            };

            await collection.InsertManyAsync(socialMedias);
        }

        private static async Task SeedHeroSlidersAsync(IMongoDatabase db, string collectionName)
        {
            var collection = db.GetCollection<HeroSlider>(collectionName);
            if (await collection.CountDocumentsAsync(FilterDefinition<HeroSlider>.Empty) > 0) return;

            var heroSliders = new List<HeroSlider>
            {
                new HeroSlider
                {
                    BackgroundImageUrl = "/vitour/assets/images/slide/slide1.jpg",
                    MaskImageUrl = "/vitour/assets/images/slide/mask-slide.png",
                    MaskFlyImageUrl = "/vitour/assets/images/slide/mask-fly.png",
                    Subtitle = "Explore the world",
                    Title = "Tour Travel & adventure",
                    Description = "Welcome to Vitour! We are a professional and reliable travel company that offers a wide range of tour packages to destinations around the world.",
                    AnimatedWords = new List<string> { "Camping", "Hiking", "Surfing" },
                    Buttons = new List<HeroButton>
                    {
                        new HeroButton { Text = "Let's get started", Url = "/tours", IconClass = "icon-arrow-right", IsPrimary = true },
                        new HeroButton { Text = "Who we are", Url = "/about", IconClass = "icon-Group-13", IsPrimary = false }
                    },
                    IsStatus = true
                },
                new HeroSlider
                {
                    BackgroundImageUrl = "/vitour/assets/images/slide/slide2.jpg",
                    MaskImageUrl = "/vitour/assets/images/slide/mask-slide.png",
                    MaskFlyImageUrl = "/vitour/assets/images/slide/mask-fly.png",
                    Subtitle = "Discover paradise",
                    Title = "Unforgettable beach & island",
                    Description = "Escape to the most stunning coastal destinations with crystal-clear waters, white sandy beaches, and breathtaking sunset views.",
                    AnimatedWords = new List<string> { "Relaxation", "Diving", "Sailing" },
                    Buttons = new List<HeroButton>
                    {
                        new HeroButton { Text = "Explore beaches", Url = "/tours", IconClass = "icon-arrow-right", IsPrimary = true },
                        new HeroButton { Text = "View gallery", Url = "/gallery", IconClass = "icon-Group-13", IsPrimary = false }
                    },
                    IsStatus = true
                },
                new HeroSlider
                {
                    BackgroundImageUrl = "/vitour/assets/images/slide/slide3.jpg",
                    MaskImageUrl = "/vitour/assets/images/slide/mask-slide.png",
                    MaskFlyImageUrl = "/vitour/assets/images/slide/mask-fly.png",
                    Subtitle = "Feel the thrill",
                    Title = "Mountain trekking & safari",
                    Description = "Challenge yourself with exhilarating mountain trails and encounter majestic wildlife in their natural habitat across Africa and Asia.",
                    AnimatedWords = new List<string> { "Trekking", "Safari", "Exploring" },
                    Buttons = new List<HeroButton>
                    {
                        new HeroButton { Text = "Book adventure", Url = "/tours", IconClass = "icon-arrow-right", IsPrimary = true },
                        new HeroButton { Text = "Learn more", Url = "/about", IconClass = "icon-Group-13", IsPrimary = false }
                    },
                    IsStatus = true
                },
                new HeroSlider
                {
                    BackgroundImageUrl = "/vitour/assets/images/slide/slide4.jpg",
                    MaskImageUrl = "/vitour/assets/images/slide/mask-slide.png",
                    MaskFlyImageUrl = "/vitour/assets/images/slide/mask-fly.png",
                    Subtitle = "Taste the culture",
                    Title = "Heritage & culinary tours",
                    Description = "Immerse yourself in ancient civilizations, savor authentic local cuisine, and explore the world's most iconic cultural landmarks.",
                    AnimatedWords = new List<string> { "Culture", "Food", "History" },
                    Buttons = new List<HeroButton>
                    {
                        new HeroButton { Text = "Discover culture", Url = "/tours", IconClass = "icon-arrow-right", IsPrimary = true },
                        new HeroButton { Text = "Our story", Url = "/about", IconClass = "icon-Group-13", IsPrimary = false }
                    },
                    IsStatus = true
                },
                new HeroSlider
                {
                    BackgroundImageUrl = "/vitour/assets/images/slide/slide5.jpg",
                    MaskImageUrl = "/vitour/assets/images/slide/mask-slide.png",
                    MaskFlyImageUrl = "/vitour/assets/images/slide/mask-fly.png",
                    Subtitle = "Live the moment",
                    Title = "City breaks & nightlife",
                    Description = "Experience the vibrant energy of the world's greatest cities — from iconic skylines and world-class dining to electrifying nightlife and shopping.",
                    AnimatedWords = new List<string> { "Nightlife", "Shopping", "Dining" },
                    Buttons = new List<HeroButton>
                    {
                        new HeroButton { Text = "Plan your trip", Url = "/tours", IconClass = "icon-arrow-right", IsPrimary = true },
                        new HeroButton { Text = "Contact us", Url = "/contact", IconClass = "icon-Group-13", IsPrimary = false }
                    },
                    IsStatus = true
                }
            };

            await collection.InsertManyAsync(heroSliders);
        }

        private static async Task SeedCounterStatsAsync(IMongoDatabase db, string collectionName)
        {
            var collection = db.GetCollection<CounterStats>(collectionName);
            if (await collection.CountDocumentsAsync(FilterDefinition<CounterStats>.Empty) > 0) return;

            var stats = new CounterStats
            {
                HappyTraveller = 5489,
                TotalPositiveReviews = 99.9m,
                TourCompleted = 190,
                AwardsWinning = 5489,
                IsStatus = true
            };

            await collection.InsertOneAsync(stats);
        }

        private static async Task SeedBannerContactAsync(IMongoDatabase db, string collectionName)
        {
            var collection = db.GetCollection<BannerContact>(collectionName);
            if (await collection.CountDocumentsAsync(FilterDefinition<BannerContact>.Empty) > 0) return;

            var banner = new BannerContact
            {
                Subtitle = "Explore the world",
                Title = "Ready to travel with real adventure & enjoy natural",
                VideoUrl = "https://www.youtube.com/watch?v=n9LgeoJE4EI",
                ContactEmail = "Hooktheme.co",
                ImageUrl = "/vitour/assets/images/page/ewewe1.png",
                MaskImageUrl = "/vitour/assets/images/page/vector2.png",
                IsStatus = true
            };

            await collection.InsertOneAsync(banner);
        }

        private static async Task SeedOfferPackagesAsync(IMongoDatabase db, string collectionName, string tourCollectionName)
        {
            var collection = db.GetCollection<OfferPackage>(collectionName);
            if (await collection.CountDocumentsAsync(FilterDefinition<OfferPackage>.Empty) > 0) return;

            var tourCollection = db.GetCollection<Tour>(tourCollectionName);
            var tours = await tourCollection.Find(FilterDefinition<Tour>.Empty).Limit(5).ToListAsync();
            var tourIds = tours.Select(t => t.TourId).ToList();

            var offer = new OfferPackage
            {
                Subtitle = "Explore the world",
                Title = "Amazing Featured Tour Package the world",
                Description = "Welcome to our Print 128 website! We are a professional company that offers a wide range of printing",
                DiscountPercent = 25,
                CtaButtonText = "Explore More",
                CtaButtonUrl = "/tours",
                CountdownSeconds = 21000000,
                FeatureImageUrl = "/vitour/assets/images/page/feature.jpg",
                TourIds = tourIds,
                IsStatus = true
            };

            await collection.InsertOneAsync(offer);
        }
    }
}

