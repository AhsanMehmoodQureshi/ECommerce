using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Infrastructure.Helper
{
    public static class PasswordValidator
    {
        public static bool IsValid(string password, out string errorMessage)
        {
            const int minLength = 8;
            const int maxLength = 20;

            errorMessage = password switch
            {
                null or "" => "Password is required.",
                _ when password.Length < minLength => $"Password must be at least {minLength} characters long.",
                _ when password.Length > maxLength => $"Password must be at most {maxLength} characters long.",
                _ when !Regex.IsMatch(password, "[A-Z]") => "Password must contain at least one uppercase letter.",
                _ when !Regex.IsMatch(password, "[a-z]") => "Password must contain at least one lowercase letter.",
                _ when !Regex.IsMatch(password, "[0-9]") => "Password must contain at least one digit.",
                _ when !Regex.IsMatch(password, @"[!@#$%^&*(),.?""{}|<>]") => "Password must contain at least one special character.",
                _ => string.Empty
            };

            return errorMessage == string.Empty;
        }
    }


}
