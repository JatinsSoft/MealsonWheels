using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using System.ComponentModel;
using System.Drawing;
using System.IO.Compression;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace WC.Shared.CommonHelper
{
    public static class MethodHelper
    {
        public static string FormatException(Exception ex, string errorSource = "WC Error", string correlationId = "")
        {
            if (ex != null)
            {
                return $"|ErrorSource: {errorSource} | CorrelationId: {correlationId} |Message: {ex.Message}|Exception: {ex}|Stack Trace: {ex.StackTrace}";
            }
            return string.Empty;
        }
        public static T? Convert<T>(this string input)
        {
            try
            {
                var converter = TypeDescriptor.GetConverter(typeof(T));
                if (converter != null)
                {
                    return (T?)converter.ConvertFromString(input);
                }
                return default(T);
            }
            catch (NotSupportedException)
            {
                return default(T);
            }
        }

        public static string FromObjectToJsonString<T>(T fromObject)
        {
            return JsonConvert.SerializeObject(fromObject);
        }

        public static T? FromJsonStringToObject<T>(string fromString)
        {
            if (!string.IsNullOrEmpty(fromString))
            {
                return JsonConvert.DeserializeObject<T>(fromString);
            }
            return default;
        }

        public static string Zip(string stringToBeZipped)
        {
            var bytes = Encoding.UTF8.GetBytes(stringToBeZipped);

            using (var msi = new MemoryStream(bytes))
            using (var mso = new MemoryStream())
            {
                using (var gs = new GZipStream(mso, CompressionMode.Compress))
                {
                    CopyTo(msi, gs);
                }

                return System.Convert.ToBase64String(mso.ToArray());
            }
        }

        public static string Unzip(string stringToBeUnZipped)
        {
            try
            {
                byte[] bytes = System.Convert.FromBase64String(stringToBeUnZipped);
                using (var msi = new MemoryStream(bytes))
                using (var mso = new MemoryStream())
                {
                    using (var gs = new GZipStream(msi, CompressionMode.Decompress))
                    {
                        CopyTo(gs, mso);
                    }
                    return Encoding.UTF8.GetString(mso.ToArray());
                }
            }
            catch (Exception)
            {
                return string.Empty;
            }

        }
        private static void CopyTo(Stream src, Stream dest)
        {
            byte[] bytes = new byte[4096];

            int byteCount;

            while ((byteCount = src.Read(bytes, 0, bytes.Length)) != 0)
            {
                dest.Write(bytes, 0, byteCount);
            }
        }

        public static string? GetClaimValue(IEnumerable<Claim>? claims, string claimType)
        {
            if (claims != null && claims.Any() && claims.FirstOrDefault(c => c.Type == claimType) != null)
            {
                return claims.FirstOrDefault(c => c.Type == claimType)?.Value;
            }

            return string.Empty;
        }
        public static string Encrypt(string json, string encryptionKey, string hmacKey)
        {
            using var aes = Aes.Create();
            aes.Key = SHA256.HashData(Encoding.UTF8.GetBytes(encryptionKey));
            aes.GenerateIV();

            var encryptor = aes.CreateEncryptor();
            var plainBytes = Encoding.UTF8.GetBytes(json);
            var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            var combined = new byte[aes.IV.Length + cipherBytes.Length];
            Buffer.BlockCopy(aes.IV, 0, combined, 0, aes.IV.Length);
            Buffer.BlockCopy(cipherBytes, 0, combined, aes.IV.Length, cipherBytes.Length);
            var encryptedBase64 = System.Convert.ToBase64String(combined);

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(hmacKey));
            var hmacBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(encryptedBase64));
            var hmacBase64 = System.Convert.ToBase64String(hmacBytes);
            
            return $"{encryptedBase64}.{hmacBase64}";
        }

        public static bool Decrypt(string cipherText, string encryptionKey, string hmacKey, out string payload)
        {
            const int IvSize = 16; 
            payload = string.Empty;

            var parts = cipherText.Split('.');
            if (parts.Length != 2)
                return false;

            var encryptedBase64 = parts[0];
            var receivedHmac = System.Convert.FromBase64String(parts[1]);

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(hmacKey));
            var computedHmac = hmac.ComputeHash(Encoding.UTF8.GetBytes(encryptedBase64));

            if (!CryptographicOperations.FixedTimeEquals(receivedHmac, computedHmac))
                return false;

            var combined = System.Convert.FromBase64String(encryptedBase64);

            using var aes = Aes.Create();
            aes.Key = SHA256.HashData(Encoding.UTF8.GetBytes(encryptionKey));

            var iv = new byte[IvSize];
            var cipher = new byte[combined.Length - IvSize];

            Buffer.BlockCopy(combined, 0, iv, 0, IvSize);
            Buffer.BlockCopy(combined, IvSize, cipher, 0, cipher.Length);

            aes.IV = iv;

            using var decryptor = aes.CreateDecryptor();
            var plainBytes = decryptor.TransformFinalBlock(cipher, 0, cipher.Length);
            payload = Encoding.UTF8.GetString(plainBytes);
         
            return true;
        }

    }
}
