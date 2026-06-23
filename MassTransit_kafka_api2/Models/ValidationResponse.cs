using System.ComponentModel.DataAnnotations;

namespace MassTransit_kafka_api2.Models
{
    public class ValidationResponse
    {
        public List<ValidationResult> Results { get; set; }
        public bool IsValid { get; set; }

        public ValidationResponse()
        {
            Results = new List<ValidationResult>();
            IsValid = false;
        }
    }
}
