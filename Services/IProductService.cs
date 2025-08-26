using MagnakomDemoApi.Models;

namespace MagnakomDemoApi.Services;

public interface IProductService
{
    IEnumerable<Product> GetAll();
    Product? GetById(string id);
    Product Create(Product p);
    bool Update(Product p);
    bool Delete(string id);

    // New
    PagedResult<Product> Search(
        string? category, double? minPrice, double? maxPrice, string? q,
        int page, int pageSize, string? sortBy, string? sortDir);
}
