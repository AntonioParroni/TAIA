using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TAIA.Api.Validation
{
    public class NotNullNotEmptyCollectionAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value == null)
            {
                ErrorMessage = "File is null";
                return false;
            }
            else if (((List<IFormFile>)value).Count == 0)
            {
                ErrorMessage = "No files uploaded";
                return false;
            }
            return true;
        }
    }
}