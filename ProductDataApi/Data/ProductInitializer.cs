using Microsoft.EntityFrameworkCore;

namespace ProductDataApi.Data;

public class ProductInitializer
{
    private readonly ModelBuilder _modelBuilder;
    public ProductInitializer(ModelBuilder modelBuilder)
    {
        _modelBuilder = modelBuilder;
    }

    public void Seed()
    {
        _modelBuilder.Entity<Product>().HasData(
            new Product()
            {
                Id = 1,
                Name = "iphone11",
                DateTime = new DateTime(2026, 2, 7, 12, 19, 0, 340, DateTimeKind.Local).AddTicks(2409),
                Description = "bla bla bla",
                ProductType = ProductType.Iphone,
                Price = 300
            },
            new Product()
            {
                Id = 2,
                Name = "Iphone13",
                ProductType = ProductType.Iphone,
                Price = 400,
                Description = "bla bla bla",
                DateTime = new DateTime(2026, 2, 7, 12, 19, 0, 340, DateTimeKind.Local).AddTicks(2409),
            },
            new Product()
            {
                Id = 3,
                Name = "Iphone14",
                ProductType = ProductType.Iphone,
                Price = 500,
                Description = "bla bla bla",
                DateTime = new DateTime(2026, 2, 7, 12, 19, 0, 340, DateTimeKind.Local).AddTicks(2409),
            },
            new Product()
            {
                Id = 4,
                Name = "samsung s23",
                ProductType = ProductType.Samsung,
                Price = 500,
                Description = "bla bla bla",
                DateTime = new DateTime(2026, 2, 7, 12, 19, 0, 340, DateTimeKind.Local).AddTicks(2409),
            },
            new Product()
            {
                Id = 5,
                Name = "samsung note12",
                ProductType = ProductType.Samsung,
                Price = 300,
                Description = "bla bla bla",
                DateTime = new DateTime(2026, 2, 7, 12, 19, 0, 340, DateTimeKind.Local).AddTicks(2409),
            }


            );
    }
}
