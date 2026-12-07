using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using GLTFast;
using UnityEngine;
using UnityEngine.Networking;

namespace WorldCricket
{
    /// <summary>Downloads versioned CC0 GLBs once, caches them locally and feeds bytes to glTFast.</summary>
    public static class CricketGltfAssetCache
    {
        private const string CacheFolder = "WorldCricketAssets";
        private const long MaximumAssetBytes = 80L * 1024L * 1024L;

        public static async Task<GltfImport> LoadAsync(string url, Action<float> progress = null)
        {
            if (string.IsNullOrWhiteSpace(url)) throw new ArgumentException("Asset URL is empty.", nameof(url));
            byte[] bytes = await GetAssetBytesAsync(url, progress);
            GltfImport importer = new GltfImport();
            bool loaded;
            try
            {
                loaded = await importer.LoadGltfBinary(bytes, new Uri(url));
            }
            catch
            {
                importer.Dispose();
                throw;
            }
            if (!loaded)
            {
                importer.Dispose();
                throw new InvalidDataException("glTFast rejected the downloaded GLB: " + url);
            }
            return importer;
        }

        private static async Task<byte[]> GetAssetBytesAsync(string url, Action<float> progress)
        {
            string directory = Path.Combine(Application.persistentDataPath, CacheFolder);
            string cachePath = Path.Combine(directory, Hash(url) + ".glb");
            if (File.Exists(cachePath))
            {
                byte[] cached = File.ReadAllBytes(cachePath);
                if (cached.Length > 0 && cached.Length <= MaximumAssetBytes) return cached;
                File.Delete(cachePath);
            }

            Directory.CreateDirectory(directory);
            using (UnityWebRequest request = UnityWebRequest.Get(url))
            {
                request.downloadHandler = new DownloadHandlerBuffer();
                request.timeout = 45;
                UnityWebRequestAsyncOperation operation = request.SendWebRequest();
                while (!operation.isDone)
                {
                    progress?.Invoke(request.downloadProgress);
                    await Task.Yield();
                }

                if (request.result != UnityWebRequest.Result.Success)
                    throw new IOException("Asset download failed (" + request.responseCode + "): " + request.error);

                byte[] data = request.downloadHandler.data;
                if (data == null || data.Length == 0 || data.Length > MaximumAssetBytes)
                    throw new InvalidDataException("Downloaded GLB is empty or exceeds the 80 MB asset limit.");

                string temporaryPath = cachePath + ".tmp";
                File.WriteAllBytes(temporaryPath, data);
                if (File.Exists(cachePath)) File.Delete(cachePath);
                File.Move(temporaryPath, cachePath);
                progress?.Invoke(1f);
                return data;
            }
        }

        private static string Hash(string value)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(value));
                StringBuilder result = new StringBuilder(hash.Length * 2);
                foreach (byte valueByte in hash) result.Append(valueByte.ToString("x2"));
                return result.ToString();
            }
        }
    }
}