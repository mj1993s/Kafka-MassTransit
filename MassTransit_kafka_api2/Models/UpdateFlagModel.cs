using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Model
{
    public class UpdateFlagModel
    {
        [Required(ErrorMessage = "The CSN is Request")]
        public string csn { get; set; }
        [JsonPropertyName("1st_wd_amount")]
        public string CampaignCode { get; set; }
        public string ContractNumber { get; set; }
        public DateTime GenDate { get; set; }
        public DateTime CampDateFrom { get; set; }
        public DateTime CampDateTo { get; set; }
    }
}
