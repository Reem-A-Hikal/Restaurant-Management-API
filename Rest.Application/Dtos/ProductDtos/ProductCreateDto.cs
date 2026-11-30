using Rest.Application.Validation;
using Rest.Domain.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace Rest.Application.Dtos.ProductDtos
{
    public class ProductCreateDto
    {
        /// <summary>
        /// Name of the product
        /// </summary>
        public string Name { get; set; }
        public string? NameAr { get; set; }

        /// <summary>
        /// Price of the product
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Description of the product
        /// </summary>
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }

        /// <summary>
        /// Image URL of the product
        /// </summary>
        [LocalImageUrl(ImageUrlRules.Products), StringLength(255)]
        public string? ImageUrl { get; set; }

        /// <summary>
        /// Preparation time for the product in minutes
        /// </summary>
        public int PreparationTime { get; set; }

        /// <summary>
        /// Calories in the product
        /// </summary>
        public int? Calories { get; set; }

        /// <summary>
        /// Indicates if the product is promoted
        /// </summary>
        public bool IsPromoted { get; set; } = false;

        /// <summary>
        /// Discount percentage for the product
        /// </summary>
        public decimal DiscountPercent { get; set; } = 0.00m;

        /// <summary>
        /// Maximum allowed discount percentage for the product
        /// </summary>
        public decimal AllowedDiscountPercent { get; set; }

        /// <summary>
        /// Category ID of the product
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// How the dish is served; drives the Home page visual treatment
        /// </summary>
        public ServingStyle ServingStyle { get; set; } = ServingStyle.None;
    }
}
