using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Helper
{
    public static class PasswordHasherHelper
    {
        //private readonly PasswordHasher<AppUser> _passwordHasher;

        //public PasswordHasherHelper()
        //{
        //    _passwordHasher = new PasswordHasher<AppUser>();
        //}

        //public string HashPassword(AppUser user, string password)
        //{
        //    return _passwordHasher.HashPassword(user, password);
        //}

        private static readonly string key = "7qD4jYpNz8rLaM6tQeVuZxB2cH9Lg3Ys"; // 32 chars = 256 bits
        private static readonly string iv = "Xh7Fq1Zp9Rk2Lm4T"; // 16 chars = 128 bits

        public static string Encrypt(string plainText)
        {
            using var aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes(key);
            aes.IV = Encoding.UTF8.GetBytes(iv);

            var encryptor = aes.CreateEncryptor();
            var plainBytes = Encoding.UTF8.GetBytes(plainText);

            var encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
            return Convert.ToBase64String(encryptedBytes);
        }

        public static string Decrypt(string encryptedText)
        {
            using var aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes(key);
            aes.IV = Encoding.UTF8.GetBytes(iv);

            var decryptor = aes.CreateDecryptor();
            var encryptedBytes = Convert.FromBase64String(encryptedText);

            var decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
            return Encoding.UTF8.GetString(decryptedBytes);
        }
    }
}
