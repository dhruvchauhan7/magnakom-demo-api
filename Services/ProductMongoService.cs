using MagnakomDemoApi.Data;
using MagnakomDemoApi.Models;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MagnakomDemoApi.Services;

public class ProductMongoService : IProductService
{
    private readonly IMongoCollection<Product> _products;

    public ProductMongoService(IOptions<MongoDbSettings> options)
    {
        var settings = options.Value;

        var client = new MongoClient(settings.ConnectionString);
        var db = client.GetDatabase(settings.DatabaseName);
        _products = db.GetCollection<Product>(settings.ProductsCollectionName);
    }

    // ---------- Basic CRUD ----------

    public IEnumerable<Product> GetAll() =>
        _products.Find(Builders<Product>.Filter.Empty).ToList();

    public Product? GetById(string id) =>
        _products.Find(p => p.Id == id).FirstOrDefault();

    public Product Create(Product p)
    {
        // Let MongoDB generate the ObjectId when Id is null
        p.Id = null;
        _products.InsertOne(p);
        return p;
    }

    public bool Update(Product p)
    {
        if (string.IsNullOrWhiteSpace(p.Id)) return false;

        var result = _products.ReplaceOne(x => x.Id == p.Id, p);

        // Treat as success if a document matched (even if nothing actually changed)
        return result.IsAcknowledged && result.MatchedCount > 0;
    }

    public bool Delete(string id)
    {
        var result = _products.DeleteOne(p => p.Id == id);
        return result.IsAcknowledged && result.DeletedCount > 0;
    }

    // ---------- Search / Filter / Sort / Pagination ----------

    public PagedResult<Product> Search(
        string? category,
        double? minPrice,
        double? maxPrice,
        string? q,
        int page,
        int pageSize,
        string? sortBy,
        string? sortDir)
    {
        if (page <= 0) page = 1;
        if (pageSize <= 0 || pageSize > 100) pageSize = 10;

        var fb = Builders<Product>.Filter;
        var filters = new List<FilterDefinition<Product>>();

        if (!string.IsNullOrWhiteSpace(category))
            filters.Add(fb.Eq(p => p.Category, category));

        if (minPrice.HasValue)
            filters.Add(fb.Gte(p => p.Price, minPrice.Value));

        if (maxPrice.HasValue)
            filters.Add(fb.Lte(p => p.Price, maxPrice.Value));

        if (!string.IsNullOrWhiteSpace(q))
            // case-insensitive contains on Name
            filters.Add(fb.Regex(p => p.Name, new BsonRegularExpression(q, "i")));

        var filter = filters.Count > 0 ? fb.And(filters) : fb.Empty;

        // Sorting
        sortBy = (sortBy ?? "name").ToLowerInvariant();
        sortDir = (sortDir ?? "asc").ToLowerInvariant();

        SortDefinition<Product> sort = Builders<Product>.Sort.Ascending(p => p.Name);
        bool desc = sortDir == "desc";

        switch (sortBy)
        {
            case "price":
                sort = desc
                    ? Builders<Product>.Sort.Descending(p => p.Price)
                    : Builders<Product>.Sort.Ascending(p => p.Price);
                break;

            case "name":
            default:
                sort = desc
                    ? Builders<Product>.Sort.Descending(p => p.Name)
                    : Builders<Product>.Sort.Ascending(p => p.Name);
                break;
        }

        var total = _products.CountDocuments(filter);

        var items = _products.Find(filter)
            .Sort(sort)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToList();

        return new PagedResult<Product>
        {
            Page = page,
            PageSize = pageSize,
            Total = total,
            Items = items
        };
    }
}
