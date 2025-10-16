using UnityEngine;
using System.IO;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;
using System;

/// <summary>
/// This SaveManager script will save your data in an encrypted JSON file
/// </summary>
/// <typeparam name="T"></typeparam>
public class SaveManager<T>
{
    private static string encryptionKey; // Replace with your own key
    private static string encryptionIV; // Replace with your own IV
    private static readonly string keyFileName = "encryptionKey.txt";
    private static readonly string ivFileName = "initializationVector.txt";
    static byte[] ivBytes;
    static byte[] keyBytes;

    public static void GetKeys()
    {
        if (File.Exists(keyFileName) && File.Exists(ivFileName))
        {
            Debug.Log("Key and IV exist");

            // If files exist, load key and IV
            keyBytes = File.ReadAllBytes(keyFileName);
            ivBytes = File.ReadAllBytes(ivFileName);

            // Use the key and IV for encryption/decryption
            encryptionKey = Convert.ToBase64String(keyBytes);
            encryptionIV = Convert.ToBase64String(ivBytes);

            Debug.Log("IV: " + encryptionIV + " Key: " + encryptionKey);
        }
        else
        {
            // If files don't exist, generate new key and IV
            GenerateKeyAndIV();
        }
    }

    private static void GenerateKeyAndIV()
    {
        using (Aes aes = Aes.Create())
        {
            aes.GenerateKey();
            aes.GenerateIV();
            SaveKeyAndIV(aes.Key, aes.IV);
            Debug.Log("Key size: " + aes.Key.Length * 8 + " bits");
            Debug.Log("IV size: " + aes.IV.Length * 8 + " bits");
        }
    }

    private static void SaveKeyAndIV(byte[] key, byte[] iv)
    {
        // Save the key to a file
        File.WriteAllBytes(keyFileName, key);
        Debug.Log("Key saved to: " + keyFileName);

        // Save the IV to a file
        File.WriteAllBytes(ivFileName, iv);
        Debug.Log("IV saved to: " + ivFileName);
    }

    public static void SaveData(T data, string fileName, bool encryptData = true)
    {
        if (encryptData)
        {
            EncryptAndSaveData(data, fileName);
        }
        else
        {
            SavePlainData(data, fileName);
        }
    }

    private static void EncryptAndSaveData(T data, string fileName)
    {
        string filePath = Path.Combine(Application.persistentDataPath, fileName);
        string jsonData = JsonConvert.SerializeObject(data);

        byte[] encryptedData = EncryptStringToBytes_Aes(jsonData, encryptionKey, encryptionIV);

        File.WriteAllBytes(filePath, encryptedData);
        Debug.Log("Data saved successfully at: " + filePath);
    }

    private static void SavePlainData(T data, string fileName)
    {
        string filePath = Path.Combine(Application.persistentDataPath, fileName);
        string jsonData = JsonConvert.SerializeObject(data);

        File.WriteAllText(filePath, jsonData);
        Debug.Log("Data saved successfully at: " + filePath);
    }

    public static T LoadData(string fileName, bool decryptData=true)
    {
        string filePath = Path.Combine(Application.persistentDataPath, fileName);

        if (File.Exists(filePath))
        {
            try
            {
                byte[] dataBytes = File.ReadAllBytes(filePath);

                if (decryptData)
                {
                    string jsonData = DecryptBytes_Aes(dataBytes, encryptionKey, encryptionIV);

                    if (!string.IsNullOrEmpty(jsonData))
                    {
                        T data = JsonConvert.DeserializeObject<T>(jsonData);
                        Debug.Log("Data loaded successfully from: " + filePath);
                        return data;
                    }
                    else
                    {
                        Debug.LogError("Failed to decrypt data. JSON data is null or empty.");
                        return default(T);
                    }
                }
                else
                {
                    string jsonData = Encoding.UTF8.GetString(dataBytes);
                    T data = JsonConvert.DeserializeObject<T>(jsonData);
                    Debug.Log("Data loaded successfully from: " + filePath);
                    return data;
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("Error loading data: " + ex.Message);
                return default(T);
            }
        }
        else
        {
            Debug.LogWarning("No saved data found at: " + filePath);
            return default(T);
        }
    }

    public static bool DeleteData(string fileName)
    {
        string filePath = Path.Combine(Application.persistentDataPath, fileName);

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            Debug.Log("Data deleted successfully at: " + filePath);
            return true;
        }
        else
        {
            Debug.LogWarning("No data found to delete at: " + filePath);
            return false;
        }
    }

    private static byte[] EncryptStringToBytes_Aes(string plainText, string key, string iv)
    {
        try
        {
            byte[] keyBytes = Convert.FromBase64String(key);
            byte[] ivBytes = Convert.FromBase64String(iv);

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = keyBytes;
                aesAlg.IV = ivBytes;

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(plainText);
                        }
                    }

                    return msEncrypt.ToArray();
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("Encryption failed: " + ex.Message);
            return null;
        }
    }

    private static string DecryptBytes_Aes(byte[] dataBytes, string key, string iv)
    {
        try
        {
            if (dataBytes == null || dataBytes.Length == 0)
            {
                Debug.LogError("DataBytes is null or empty.");
                return null;
            }

            byte[] keyBytes = Convert.FromBase64String(key);
            byte[] ivBytes = Convert.FromBase64String(iv);

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = keyBytes;
                aesAlg.IV = ivBytes;

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msDecrypt = new MemoryStream(dataBytes))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            return srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("Decryption failed: " + ex.Message);
            return null;
        }
    }
}
