using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using System;
using MarketStore.Helper.AuthanticationResponse;

namespace MarketStore.Helper
{
    public static class AuthanticationHelper
    {
        public static ResponseType2 CombineEncrypt( string message)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Convert.FromBase64String("ZjhB8UyBMFWHrZCkD5Iqc4YhBQxdh36NLHyw8fLH6Bs=");
                aesAlg.Mode = CipherMode.CBC;
                aesAlg.Padding = PaddingMode.PKCS7;
                aesAlg.IV = Convert.FromBase64String("GoBjeVVqByIjAP6TRJPzrA==");// Initialization Vector, you may want to generate a random IV

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                byte[] encryptedData;

                using (var msEncrypt = new System.IO.MemoryStream())
                {
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (var swEncrypt = new System.IO.StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(message);
                        }
                        encryptedData = msEncrypt.ToArray();
                    }
                }
                //Convert.ToBase64String(encryptedData),
                var output = new ResponseDTO()
                {
                    Value = Convert.ToBase64String(encryptedData),
                    Key = Convert.ToBase64String(aesAlg.Key),
                    IV = Convert.ToBase64String(aesAlg.IV),
                };
                string publicKey, _privateKey;
                using (var rsa = new RSACryptoServiceProvider(2048))
                {
                    publicKey = rsa.ToXmlString(false);
                    _privateKey = rsa.ToXmlString(true);
                }
                using (var rsa = new RSACryptoServiceProvider())
                {
                    rsa.FromXmlString(publicKey);
                    byte[] encryptedData2 = rsa.Encrypt(Encoding.UTF8.GetBytes(output.Value), true);
                    // Convert the encrypted data to Base64 string and return
                    string encryptedBase64 = Convert.ToBase64String(encryptedData2);
                    var res = new ResponseType2()
                    {
                        Value = encryptedBase64,
                        PrivateKey = _privateKey
                    };
                    return res;
                }
            }
        }
        public static string CombineDecrypt( string encryptedBase64, string privateKey, string Key, string Iv)
        {
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(privateKey);
                byte[] encryptedData = Convert.FromBase64String(encryptedBase64);
                byte[] decryptedDataRsa = rsa.Decrypt(encryptedData, true);
                // Convert the decrypted data to string and return
                string decryptedText = Encoding.UTF8.GetString(decryptedDataRsa);
                //DO ASE Here
                using (Aes aesAlg = Aes.Create())
                {
                    aesAlg.Key = Convert.FromBase64String(Key);
                    aesAlg.Mode = CipherMode.CBC;
                    aesAlg.Padding = PaddingMode.PKCS7;
                    aesAlg.IV = Convert.FromBase64String(Iv); // Initialization Vector, same as used for encryption

                    ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                    byte[] decryptedData;

                    using (var msDecrypt = new System.IO.MemoryStream(Convert.FromBase64String(decryptedText)))
                    {
                        using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                        {
                            using (var srDecrypt = new System.IO.StreamReader(csDecrypt))
                            {
                                decryptedData = Encoding.UTF8.GetBytes(srDecrypt.ReadToEnd());
                            }
                        }
                    }

                    return Encoding.UTF8.GetString(decryptedData);
                }
            }
        }

        public static string Sha1( string data)
        {
            using (var sha1 = new SHA1Managed())
            {
                byte[] hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(data));
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

        public static string Sha256( string data)
        {
            using (var sha256 = new SHA256Managed())
            {
                byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(data));
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
        public static string Sha384( string data)
        {
            using (var sha384 = new SHA384Managed())
            {
                byte[] hash = sha384.ComputeHash(Encoding.UTF8.GetBytes(data));
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

        public static string Sha512( string data)
        {
            using (var sha512 = new SHA512Managed())
            {
                byte[] hash = sha512.ComputeHash(Encoding.UTF8.GetBytes(data));
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
    }
}
