using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Driver;
using Vitour.Extensions;
using Vitour.Services.GeminiServices;
using Vitour.Settings;

var builder = WebApplication.CreateBuilder(args);

var conventionPack = new ConventionPack
{
    new IgnoreExtraElementsConvention(true)
};
ConventionRegistry.Register("VitourIgnoreExtraElements", conventionPack, _ => true);

var geminiApiKey = builder.Configuration["Gemini:ApiKey"];
if (string.IsNullOrWhiteSpace(geminiApiKey))
{
    geminiApiKey = builder.Configuration["GEMINI_API_KEY"];
}

builder.Services.AddHttpClient<IGeminiServices, GeminiServices>(client =>
{
    client.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
    if (!string.IsNullOrWhiteSpace(geminiApiKey))
    {
        client.DefaultRequestHeaders.Add("x-goog-api-key", geminiApiKey);
    }
});

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddControllersWithViews().AddViewLocalization().AddDataAnnotationsLocalization();

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[]
    {
        new CultureInfo("en"),
        new CultureInfo("tr"),
    };

    options.DefaultRequestCulture = new RequestCulture("en");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
    options.RequestCultureProviders.Insert(0, new CookieRequestCultureProvider());
});

builder.Services.AddAutoMapper(typeof(Program).Assembly);

builder.Services.Configure<DatabaseSettings>(
    builder.Configuration.GetSection("DatabaseSettingKey"));

builder.Services.AddSingleton<IDatabaseSettings>(sp =>
    sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<DatabaseSettings>>().Value);

builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = sp.GetRequiredService<IDatabaseSettings>();
    return new MongoClient(settings.ConnectionString);
});

builder.Services.AddApplicationServices();

var app = builder.Build();

await Vitour.SeedData.SeedData.SeedAsync(app);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

var locOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value;
app.UseRequestLocalization(locOptions);

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "tours",
    pattern: "tours/{action=Archive}/{id?}",
    defaults: new { controller = "Tour" });

app.MapControllerRoute(
    name: "blogs",
    pattern: "blogs/{action=Index}/{id?}",
    defaults: new { controller = "Blog" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

