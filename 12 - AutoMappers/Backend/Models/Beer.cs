using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
    public class Beer
    {
        [Key] // Primary key
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Auto-incremental field
        public int BeerId { get; set; }
        public string Name { get; set; }
        public int BrandId { get; set; }
        /*
         * In decimal types it is necessary to indicate how many digits there will be as an integer 
         * and then, separated by a comma, how many digits will be used to represent decimals.
         * This new field was added to represent a real change.
         */
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Alcohol {  get; set; }

        // Setting up a relationship
        [ForeignKey("BrandId")]
        public virtual Brand Brand { get; set; }

    }
}
