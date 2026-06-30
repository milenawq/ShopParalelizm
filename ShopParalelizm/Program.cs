using Microsoft.EntityFrameworkCore;

namespace ShopParalelizm
{
    public class Program
    {
        public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }

            public byte[] RowVersion { get; set; }
        }

        public class ApplicationContext : DbContext
        {
            public DbSet<Product> Products { get; set; }

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=OnlineShopDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<Product>()
                    .Property(p => p.RowVersion)
                    .IsRowVersion();
            }
        }

        public class ProductService
        {
            public void AddProduct(Product product)
            {
                using ApplicationContext db = new ApplicationContext();

                db.Products.Add(product);
                db.SaveChanges();

                Console.WriteLine("Товар додано.");
            }

            public void DeleteProduct(int id)
            {
                using ApplicationContext db = new ApplicationContext();

                Product product = db.Products.FirstOrDefault(p => p.Id == id);

                if (product == null)
                {
                    Console.WriteLine("Товар не знайдено.");
                    return;
                }

                db.Products.Remove(product);
                db.SaveChanges();

                Console.WriteLine("Товар видалено.");
            }

            public void EditProduct(int id, string newName, string newDescription, decimal newPrice, int newQuantity)
            {
                using ApplicationContext db = new ApplicationContext();

                Product product = db.Products.FirstOrDefault(p => p.Id == id);

                if (product == null)
                {
                    Console.WriteLine("Товар не знайдено.");
                    return;
                }

                product.Name = newName;
                product.Description = newDescription;
                product.Price = newPrice;
                product.Quantity = newQuantity;

                try
                {
                    db.SaveChanges();
                    Console.WriteLine("Товар оновлено.");
                }
                catch (DbUpdateConcurrencyException)
                {
                    Console.WriteLine("Конфлікт паралельного редагування.");
                    Console.WriteLine("Цей товар вже був змінений іншим адміністратором.");
                }
            }

            public void ShowProducts()
            {
                using ApplicationContext db = new ApplicationContext();

                var products = db.Products.ToList();

                foreach (var product in products)
                {
                    Console.WriteLine($"{product.Id}. {product.Name}, {product.Description}, {product.Price}, {product.Quantity}");
                }
            }

            public void BuyProduct(int productId, int quantity)
            {
                using ApplicationContext db = new ApplicationContext();

                Product product = db.Products.FirstOrDefault(p => p.Id == productId);

                if (product == null)
                {
                    Console.WriteLine("Товар не знайдено.");
                    return;
                }

                if (product.Quantity < quantity)
                {
                    Console.WriteLine("Недостатньо товару.");
                    return;
                }

                product.Quantity -= quantity;
                db.SaveChanges();

                Console.WriteLine("Товар куплено.");
            }
        }

        static void Main(string[] args)
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();
            }

            ProductService service = new ProductService();

            service.AddProduct(new Product
            {
                Name = "Laptop",
                Description = "Powerful laptop",
                Price = 1200,
                Quantity = 10
            });

            service.AddProduct(new Product
            {
                Name = "Mouse",
                Description = "Wireless mouse",
                Price = 50,
                Quantity = 30
            });

            Console.WriteLine("\nСписок товарів:");
            service.ShowProducts();

            Console.WriteLine("\nРедагування товару:");
            service.EditProduct(1, "Gaming Laptop", "Laptop for games", 1500, 5);

            Console.WriteLine("\nКупівля товару:");
            service.BuyProduct(2, 3);

            Console.WriteLine("\nВидалення товару:");
            service.DeleteProduct(2);

            Console.WriteLine("\nСписок товарів після змін:");
            service.ShowProducts();
        }
    }
}
