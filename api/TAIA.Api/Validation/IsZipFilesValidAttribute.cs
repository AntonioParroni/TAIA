using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TAIA.Api.Validation
{
    public class IsZipFilesValidAttribute : ValidationAttribute
    {
        private readonly byte[] MAGIC_ZIP_SIGNATURE = new byte[] {0x50, 0x4B, 0x03, 0x04};
        private readonly byte[] MAGIC_EMPTY_ZIP_SIGNATURE = new byte[] {0x50, 0x4B, 0x05, 0x06};

        public override bool IsValid(object value)
        {
            byte[] first4bytes = new byte[MAGIC_ZIP_SIGNATURE.Length];

            foreach (IFormFile file in (IEnumerable<IFormFile>)value)
            {
                using(var stream = file.OpenReadStream())
                {
                    try
                    {
                        stream.Read(first4bytes, 0, first4bytes.Length);
                    }
                    catch(Exception)
                    {
                        ErrorMessage = "Non zip file detected";
                        return false;
                    }
                    
                    for(int i=0; i< first4bytes.Length; i++)
                    {
                        if (first4bytes[i] != MAGIC_ZIP_SIGNATURE[i])
                        {
                            if (first4bytes[i] == MAGIC_EMPTY_ZIP_SIGNATURE[i]) ErrorMessage = "Empty zip file detected";
                            else ErrorMessage = "Non zip file detected";

                            return false;
                        }
                    }
                }
            }
            return true;
        }
    }
}