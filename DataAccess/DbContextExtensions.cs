using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace DataAccess
{
    public static class DbContextExtensions
    {
        public static void SeedCarCategories(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CarCategory>().HasData(new[]
            {
                new CarCategory { Id = 1, Name = "Sedan" },
                new CarCategory { Id = 2, Name = "SUV" },
                new CarCategory { Id = 3, Name = "Electric" }
            });
        }

        public static void SeedCars(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Car>().HasData(new[]
            {
                new Car { Id = 1, Make = "BMW", Model = "X5", Year = 2020, Price = 45000m, Mileage = 30000, FuelType = "Diesel", Transmission = "Automatic", CarCategoryId = 2, ImageUrl = @"https://www.bmw.ua/content/dam/bmw/marketBMWCOM/bmwcom/categories/X_Series/X5/bmw-x5-sp-desktop.jpg" },
                new Car { Id = 2, Make = "Tesla", Model = "Model 3", Year = 2022, Price = 55000m, Mileage = 10000, FuelType = "Electric", Transmission = "Automatic", CarCategoryId = 3, ImageUrl = @"https://tesla-cdn.thron.com/delivery/public/image/tesla/84e2a2d4-6e4a-4d36-bf7d-2fafd79579a8/bvlatuR/std/0x0/Model-3-Main-Hero-Desktop-LHD" },
                new Car { Id = 3, Make = "Toyota", Model = "Camry", Year = 2019, Price = 25000m, Mileage = 60000, FuelType = "Petrol", Transmission = "Automatic", CarCategoryId = 1, ImageUrl = @"https://www.toyota.com/imgix/responsive/images/gallery/photos-videos/2022/camry/2022-camry-gallery-exterior-04.jpg" },
                new Car { Id = 4, Make = "Audi", Model = "Q7", Year = 2021, Price = 60000m, Mileage = 20000, FuelType = "Petrol", Transmission = "Automatic", CarCategoryId = 2, ImageUrl = @"https://www.audi.com/content/dam/ci/Images/Models/Audi-Q7.png" },
                new Car { Id = 5, Make = "Nissan", Model = "Leaf", Year = 2020, Price = 20000m, Mileage = 40000, FuelType = "Electric", Transmission = "Automatic", CarCategoryId = 3, ImageUrl = @"https://www.nissanusa.com/content/dam/Nissan/us/vehicles/leaf/2023/overview/2023-nissan-leaf-overview.jpg" }
            });
        }
    }
}
