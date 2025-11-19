using System;
using System.Security.Cryptography;
using System.Text;

namespace IndumentariaBD_MVC.Models
{
    // Clase estática (Helper) para gestionar el hashing de contraseñas.
    public static class SeguridadHelper
    {
        // NOTA: Esta función es la que genera el hash (el 'polvo' irreversible)
        public static string HashearPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentNullException(nameof(password));
            }

            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                // Conversión del array de bytes a una cadena hexadecimal (64 caracteres)
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString().ToUpper();
            }
        }

        // NOTA: Esta función compara la contraseña ingresada con el hash guardado en la BD.
        public static bool VerificarPassword(string passwordIngresada, string hashGuardado)
        {
            string hashDePasswordIngresada = HashearPassword(passwordIngresada);
            StringComparer comparer = StringComparer.OrdinalIgnoreCase;

            return comparer.Equals(hashDePasswordIngresada, hashGuardado);
        }
    }
}