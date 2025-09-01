using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DataAccess.Entities
{
    public class Car
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Марка обов'язкова"), MinLength(2, ErrorMessage = "Мінімум 2 символи")]
        public string Make { get; set; } // Напр. "BMW"

        [Required(ErrorMessage = "Модель обов'язкова"), MinLength(1, ErrorMessage = "Мінімум 1 символ")]
        public string Model { get; set; } // Напр. "X5"

        [Range(1900, 2100, ErrorMessage = "Рік повинен бути реалістичним")]
        public int Year { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Ціна має бути більшою за 0")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Пробіг не може бути від’ємним")]
        public int Mileage { get; set; }

        public string? FuelType { get; set; } // бензин, дизель, електро
        public string? Transmission { get; set; } // механіка, автомат

        public string? ImageUrl { get; set; } // Фото машини

        // Зв’язок з категорією
        public int CarCategoryId { get; set; }
        public CarCategory? CarCategory { get; set; }
    }
}
