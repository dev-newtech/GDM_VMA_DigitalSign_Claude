using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Core
{
    public class VMOeuvreDependante
    {
        [Key]
        public decimal OEUV_ID { get; set; }
        public string CATE_OEUV_CODE { get; set; }
        public string OEUV_TYPE { get; set; }
        [Required]
        [DisplayName("Titre")]
        [StringLength(100)]
        public string OEUV_TITR { get; set; }
    }
}
