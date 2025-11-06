using AutoMapper;
using AutoMapper.QueryableExtensions;
using EcommerceTEX_APIv01.Data;
using EcommerceTEX_APIv01.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceTEX_APIv01.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public ProductRepository(
            ApplicationDbContext context,
            IMapper mapper,
            IWebHostEnvironment hostingEnvironment)
        {
            _context = context;
            _mapper = mapper;
            _hostingEnvironment = hostingEnvironment;
        }

        private async Task<string> SaveImage(IFormFile image, string folder)
        {
            if (image == null || image.Length == 0) return null;

            // Validar parámetros
            if (string.IsNullOrEmpty(folder))
                throw new ArgumentException("Folder path cannot be null or empty");

            if (_hostingEnvironment.WebRootPath == null)
                throw new InvalidOperationException("WebRootPath is not configured");

            var uploadsPath = Path.Combine(_hostingEnvironment.WebRootPath, folder);

            // Crear directorio si no existe
            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
            var filePath = Path.Combine(uploadsPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            return $"/{folder}/{fileName}";
        }

        public async Task<ProductReadDTO> GetByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);

            return _mapper.Map<ProductReadDTO>(product);
        }

        public async Task<PaginatedResult<ProductReadDTO>> GetAllAsync(ProductQuery query)
        {
            var baseQuery = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .AsQueryable();

            // Filtros
            if (!string.IsNullOrEmpty(query.SearchTerm))
            {
                baseQuery = baseQuery.Where(p =>
                    p.Name.Contains(query.SearchTerm) ||
                    p.Description.Contains(query.SearchTerm));
            }

            if (query.CategoryId.HasValue)
                baseQuery = baseQuery.Where(p => p.CategoryId == query.CategoryId);

            if (query.MinPrice.HasValue)
                baseQuery = baseQuery.Where(p => p.Price >= query.MinPrice);

            if (query.MaxPrice.HasValue)
                baseQuery = baseQuery.Where(p => p.Price <= query.MaxPrice);

            if (query.IsFeatured.HasValue)
                baseQuery = baseQuery.Where(p => p.IsFeatured == query.IsFeatured);

            // Ordenamiento
            baseQuery = query.SortBy.ToLower() switch
            {
                "price" => query.SortDescending
                    ? baseQuery.OrderByDescending(p => p.Price)
                    : baseQuery.OrderBy(p => p.Price),
                "created" => query.SortDescending
                    ? baseQuery.OrderByDescending(p => p.CreatedAt)
                    : baseQuery.OrderBy(p => p.CreatedAt),
                _ => query.SortDescending
                    ? baseQuery.OrderByDescending(p => p.Name)
                    : baseQuery.OrderBy(p => p.Name)
            };

            // Paginación
            var totalCount = await baseQuery.CountAsync();
            var items = await baseQuery
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ProjectTo<ProductReadDTO>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return new PaginatedResult<ProductReadDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            };
        }

        public async Task<int> CreateAsync(ProductCreateDTO productDto)
        {
            // Validar que la categoría exista
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == productDto.CategoryId);
            if (!categoryExists)
            {
                throw new ArgumentException("La categoría especificada no existe");
            }

            var product = _mapper.Map<Product>(productDto);
            product.CreatedAt = DateTime.UtcNow;
            product.UpdatedAt = DateTime.UtcNow;

            // Guardar imágenes
            if (productDto.MainImage != null)
            {
                product.MainImageUrl = await SaveImage(productDto.MainImage, "images/products");
            }

            foreach (var image in productDto.AdditionalImages)
            {
                var imageUrl = await SaveImage(image, "images/products/additional");
                product.Images.Add(new ProductImage { ImageUrl = imageUrl });
            }

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();

            return product.Id;
        }


        public async Task<bool> UpdateAsync(int id, ProductUpdateDTO productDto)
        {
            var product = await _context.Products
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return false;

            _mapper.Map(productDto, product);
            product.UpdatedAt = DateTime.UtcNow;

            // Manejar imágenes
            if (productDto.RemoveMainImage)
            {
                product.MainImageUrl = null;
            }
            else if (productDto.MainImage != null)
            {
                product.MainImageUrl = await SaveImage(productDto.MainImage, "images/products");
            }

            // Eliminar imágenes seleccionadas
            var imagesToRemove = product.Images
                .Where(img => productDto.ImagesToRemove.Contains(img.Id))
                .ToList();

            foreach (var img in imagesToRemove)
            {
                _context.ProductImages.Remove(img);
            }

            // Agregar nuevas imágenes
            foreach (var image in productDto.AdditionalImages)
            {   
                var imageUrl = await SaveImage(image, "images/products/additional");
                product.Images.Add(new ProductImage { ImageUrl = imageUrl });
            }

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            product.IsPublished = false;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ToggleFeaturedAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            product.IsFeatured = !product.IsFeatured;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _context.Products
                .AnyAsync(p => p.Name.ToLower() == name.ToLower());
        }
    }
}