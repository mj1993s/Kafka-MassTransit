using System.ComponentModel.DataAnnotations;
using MassTransit_kafka_api2.Models;

namespace MassTransit_kafka_api2.Extensions
{
    public static class ValidateModelExtension
    {
        public static ValidationResponse Validate(object instance)
        {
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(instance);
            bool isValid = Validator.TryValidateObject(instance, validationContext, validationResults, true);

            return new ValidationResponse
            {
                IsValid = isValid,
                Results = validationResults
            };
        }
    }
}
