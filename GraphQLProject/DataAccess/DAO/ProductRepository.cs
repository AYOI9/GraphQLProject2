using GraphQLProject.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;

namespace GraphQLProject.DataAccess.DAO
{
    public class ProductRepository
    {
        private readonly SampleAppDbContext _context;
        public ProductRepository(SampleAppDbContext context)
        {
            _context = context;
        }

        public List<Product> GetProducts()
        {
            return _context.Product.ToList();
        }

        public Product GetProductById(int id)
        {
            var product = _context.Product.Include(p => p.Movements).Where(p => p.ProductId == id).FirstOrDefault();
            if (product != null) return product;
            return null!;
        }

        public List<Product> GetProductsWithMovements()
        {
            return _context.Product.Include(p => p.Movements).ToList();
        }

        public async Task<Product> CreateProduct(Product product)
        {
            await _context.Product.AddAsync(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<Product> EditProduct(Product product)
        {
            try
            {
                var toUpdate = GetProductById(product.ProductId);
                if (toUpdate == null) return null!;

                toUpdate.Name = product.Name;
                toUpdate.UnitPrice = product.UnitPrice;
                toUpdate.MinStock = product.MinStock;

                await _context.SaveChangesAsync();
                return toUpdate;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Product> DeleteProduct(int id)
        {
            var toDelete = await _context.Product.FindAsync(id);
            if (toDelete == null) return null!;

            _context.Product.Remove(toDelete);
            await _context.SaveChangesAsync();
            return toDelete;
        }
    }
}
