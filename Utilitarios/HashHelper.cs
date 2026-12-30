using System;
using System.Text;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.IO;

namespace Utilitarios
{
    public static class HashHelper
    {
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Expresión regular para validar el formato del email
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            Regex regex = new Regex(pattern);

            return regex.IsMatch(email);
        }

        public static string HashPasswordSHA1(string password) 
        {
            using (SHA1 sha1 = SHA1.Create()) 
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = sha1.ComputeHash(passwordBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        public static string DecryptString(string cipherText)
        {
            string key = "8uZon.2@zas3gur0";
            string iv = "8uZon.2@zas3gur0";

            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = Encoding.UTF8.GetBytes(iv);

                using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
                {
                    using (var ms = new MemoryStream(cipherBytes))
                    {
                        using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                        {
                            using (var reader = new StreamReader(cs))
                            {
                                return reader.ReadToEnd();
                            }
                        }
                    }
                }
            }
        }

        public static string ObtenerContentType(string extensionArchivo)
        { 
            string contentType = string.Empty;

            if (extensionArchivo.Equals("pdf"))
            {
                contentType = "application/pdf";
            }
            else if (extensionArchivo.Equals("xls") || extensionArchivo.Equals("xlsx"))
            {
                contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            }
            else if (extensionArchivo.Equals("doc") || extensionArchivo.Equals("docx"))
            {
                contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
            }
            else if (extensionArchivo.Equals("zip"))
            {
                contentType = "application/zip";
            }
            else if (extensionArchivo.Equals("png"))
            {
                contentType = "image/png";
            }
            else if (extensionArchivo.Equals("jpg") || extensionArchivo.Equals("jpeg"))
            {
                contentType = "image/jpeg";
            }
            else if (extensionArchivo.Equals("txt"))
            {
                contentType = "text/plain";
            }
            else if (extensionArchivo.Equals("csv"))
            {
                contentType = "text/csv";
            }
            else if (extensionArchivo.Equals("xml"))
            {
                contentType = "application/xml";
            }
            else if (extensionArchivo.Equals("msg"))
            {
                contentType = "application/vnd.ms-outlook";
            }
            else if (extensionArchivo.Equals("xlt") || extensionArchivo.Equals("xltx"))
            {
                contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.template";
            }
            else if (extensionArchivo.Equals("ppt") || extensionArchivo.Equals("pptx"))
            {
                contentType = "application/vnd.openxmlformats-officedocument.presentationml.presentation";
            }
            else if (extensionArchivo.Equals("odt"))
            {
                contentType = "application/vnd.oasis.opendocument.text";
            }
            else if (extensionArchivo.Equals("rar"))
            {
                contentType = "application/x-rar-compressed";
            }
            else if (extensionArchivo.Equals("mp3"))
            {
                contentType = "audio/mpeg";
            }
            else if (extensionArchivo.Equals("mp4"))
            {
                contentType = "video/mp4";
            }
            else if (extensionArchivo.Equals("avi"))
            {
                contentType = "video/x-msvideo";
            }
            else if (extensionArchivo.Equals("mov"))
            {
                contentType = "video/quicktime";
            }
            else if (extensionArchivo.Equals("wmv"))
            {
                contentType = "video/x-ms-wmv";
            }
            else if (extensionArchivo.Equals("flv"))
            {
                contentType = "video/x-flv";
            }
            else if (extensionArchivo.Equals("wav"))
            {
                contentType = "audio/wav";
            }
            else if (extensionArchivo.Equals("ogg"))
            {
                contentType = "audio/ogg";
            }
            else if (extensionArchivo.Equals("webm"))
            {
                contentType = "video/webm";
            }
            else if (extensionArchivo.Equals("mkv"))
            {
                contentType = "video/x-matroska";
            }
            else if (extensionArchivo.Equals("3gp"))
            {
                contentType = "video/3gpp";
            }
            else if (extensionArchivo.Equals("7z"))
            {
                contentType = "application/x-7z-compressed";
            }
            else if (extensionArchivo.Equals("tar"))
            {
                contentType = "application/x-tar";
            }
            else if (extensionArchivo.Equals("gz"))
            {
                contentType = "application/gzip";
            }
            else if (extensionArchivo.Equals("bz2"))
            {
                contentType = "application/x-bzip2";
            }
            else if (extensionArchivo.Equals("exe"))
            {
                contentType = "application/x-ms";
            }
            else
            {
                contentType = "application/octet-stream";
            }

            return contentType;
        }

    }
}
