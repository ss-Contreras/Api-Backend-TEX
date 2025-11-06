using EcommerceTEX_APIv01.Models;

namespace EcommerceTEX_APIv01.Repositories
{
    public interface IProductRepository
    {
        Task<ProductReadDTO> GetByIdAsync(int id);
        Task<PaginatedResult<ProductReadDTO>> GetAllAsync(ProductQuery query);
        Task<int> CreateAsync(ProductCreateDTO productDto);
        Task<bool> UpdateAsync(int id, ProductUpdateDTO productDto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ToggleFeaturedAsync(int id);
        Task<bool> ExistsByNameAsync(string name);
    }

    public class ProductQuery
    {
        public string SearchTerm { get; set; }
        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool? IsFeatured { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "name";
        public bool SortDescending { get; set; } = false;
    }

    public class PaginatedResult<T>
    {
        public List<T> Items { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}