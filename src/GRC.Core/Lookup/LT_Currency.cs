using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_Currency : BaseEntity
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }


        [DisplayName("Country")]
        public int LF_CountryID { get; set; }


        [Required(ErrorMessage = "Enter the Currency Name")]
        [DisplayName("Currency Name")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string CurrencyName { get; set; }

        [Required(ErrorMessage = "Enter the Currency Code")]
        [DisplayName("Currency Code")]
        [MaxLength(3, ErrorMessage = "Length cannot be more than 3")]
        [StringLength(3)]
        public string CurrencyCode { get; set; }


        [DisplayName("Exchange Rate")]
        [Column(TypeName = "numeric")]
        public decimal? ExchangeRate { get; set; }






        [NotMapped]
        [ForeignKey("LF_CountryID")]
        public virtual LT_Country LT_Country { get; set; }

     
       
    }
}
