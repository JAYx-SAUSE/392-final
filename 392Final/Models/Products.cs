using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CS392_WebApplication.Models
{
    public class Products
    {
        [Key]
        [Column("productID")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int product_ID { get; set; }

        [Required]
        [Column("product_name")]
        public string product_name { get; set; }

        [Required]
        [Column("description")]
        public string description { get; set; }

        [Required]
        [Column("retail_price")]
        public double retail_price { get; set; }

        [Column("item_rating")]
        public double? rating { get; set; }

        [Column("item_reviews")]
        public int? reviews { get; set; }

    }
}