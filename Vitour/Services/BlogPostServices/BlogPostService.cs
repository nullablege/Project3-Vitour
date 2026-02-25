using AutoMapper;
using MongoDB.Driver;
using Vitour.Dtos.BlogPostDtos;
using Vitour.Entities;
using Vitour.Settings;

namespace Vitour.Services.BlogPostServices
{
    public class BlogPostService : IBlogPostService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<BlogPost> _blogPostCollection;

        public BlogPostService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _blogPostCollection = database.GetCollection<BlogPost>(databaseSettings.BlogPostCollectionName);
            _mapper = mapper;
        }

        public async Task CreateBlogPostAsync(CreateBlogPostDto createBlogPostDto)
        {
            var value = _mapper.Map<BlogPost>(createBlogPostDto);
            await _blogPostCollection.InsertOneAsync(value);
        }

        public async Task DeleteBlogPostAsync(string id)
        {
            await _blogPostCollection.DeleteOneAsync(x => x.BlogId == id);
        }

        public async Task<List<ResultBlogPostDto>> GetAllBlogPostAsync()
        {
            var values = await _blogPostCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultBlogPostDto>>(values);
        }

        public async Task<List<ResultBlogPostDto>> GetFilteredBlogPostsAsync(string categoryId, string tag)
        {
            var filter = Builders<BlogPost>.Filter.Empty;

            if (!string.IsNullOrWhiteSpace(categoryId))
            {
                filter &= Builders<BlogPost>.Filter.Eq(x => x.CategoryId, categoryId);
            }

            if (!string.IsNullOrWhiteSpace(tag))
            {
                filter &= Builders<BlogPost>.Filter.AnyEq(x => x.BlogTags, tag);
            }

            var values = await _blogPostCollection.Find(filter).SortByDescending(x => x.BlogDate).ToListAsync();
            return _mapper.Map<List<ResultBlogPostDto>>(values);
        }

        public async Task<ResultBlogPostDto> GetBlogPostByIdAsync(string id)
        {
            var value = await _blogPostCollection.Find(x => x.BlogId == id).FirstOrDefaultAsync();
            return _mapper.Map<ResultBlogPostDto>(value);
        }

        public async Task<ResultBlogPostDto> GetBlogPostByUrlAsync(string blogUrl)
        {
            var value = await _blogPostCollection.Find(x => x.BlogUrl == blogUrl).FirstOrDefaultAsync();
            return _mapper.Map<ResultBlogPostDto>(value);
        }

        public async Task UpdateBlogPostAsync(UpdateBlogPostDto updateBlogPostDto)
        {
            var value = _mapper.Map<BlogPost>(updateBlogPostDto);
            await _blogPostCollection.FindOneAndReplaceAsync(x => x.BlogId == updateBlogPostDto.BlogId, value);
        }
    }
}
