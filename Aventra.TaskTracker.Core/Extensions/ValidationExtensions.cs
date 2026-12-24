using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Aventra.TaskTracker.Core.Models;

namespace Aventra.TaskTracker.Core.Extensions
{
    public static class ValidationExtensions
    {
        public static bool TryValidate<T>(this T request, out IReadOnlyList<ValidationError> errors)
            where T : class
        {
            if (request == null)
            {
                errors = new[]
                {
                    new ValidationError
                    {
                        PropertyName = nameof(request),
                        ErrorCode = ValidationCodes.RequestRequired
                    }
                };
                return false;
            }

            List<ValidationResult> results = new();
            if (Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true))
            {
                errors = Array.Empty<ValidationError>();
                return true;
            }

            // Request attributes use ErrorMessage to carry a stable code for the UI.
            errors = results.SelectMany(result => result.MemberNames.DefaultIfEmpty(),
                (result, member) => new ValidationError
                {
                    PropertyName = member,
                    ErrorCode = result.ErrorMessage
                }).ToArray();

            return false;
        }
    }
}
