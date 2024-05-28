using Microsoft.EntityFrameworkCore;

namespace DatenbankAnbindung.Data
{
    public class ProductService
    {

        private readonly ApplicationDbContext context;

        public ProductService(ApplicationDbContext dbContext)
        {
            this.context = dbContext;
        }


        // CRUD-Methoden

        public List<Product> GetProducts()
        {
            return context.Products.ToList();
        }

        // asynchrone Methode zum holen aller Daten der Produkt-Tabelle
        public async Task<List<Product>> GetProductsAsync()
        {
            return await context.Products.ToListAsync();
        }

        public async Task<Product> GetProduct(int id)
        {
            return await context.Products.SingleOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> InsertProduct(Product product)
        {
            await context.Products.AddAsync(product);
            await context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateProduct(Product product)
        {
            context.Products.Update(product);
            await context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteProduct(Product product)
        {
            context.Products.Remove(product);
            await context.SaveChangesAsync();

            return true;
        }
    }
}
