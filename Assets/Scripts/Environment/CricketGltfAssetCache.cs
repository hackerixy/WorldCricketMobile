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
    /// <summary>Loads bundled CC0 GLBs first, then caches remote downloads for offline reuse.</summary>
    public static class CricketGltfAssetCache
    {
        private const string CacheFolder = "WorldCricketAssets";
        private const long MaximumAssetBytes = 80L * 1024L * 1024L;

        public static async Task<GltfImport> LoadAsync(
            string url, Action<float> progress = null, string resourceKey = null)
        {
            if (string.IsNullOrWhiteSpace(url)) throw new ArgumentException("Asset URL is empty.", nameof(url));
            byte[] bytes = await GetAssetBytesAsync(url, resourceKey, progress);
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

        private static async Task<byte[]> GetAssetBytesAsync(
            string url, string resourceKey, Action<float> progress)
        {
            string directory = Path.Combine(Application.persistentDataPath, CacheFolder);
            string cachePath = Path.Combine(directory, Hash(url) + ".glb");
            if (File.Exists(cachePath))
            {
                try
                {
                    byte[] cached = File.ReadAllBytes(cachePath);
                    if (cached.Length > 0 && cached.Length <= MaximumAssetBytes) return cached;
                }
                catch (IOException) { }
                File.Delete(cachePath);
            }

            if (!string.IsNullOrWhiteSpace(resourceKey))
            {
                TextAsset bundled = Resources.Load<TextAsset>(resourceKey);
                if (bundled != null && bundled.bytes != null &&
                    bundled.bytes.Length > 0 && bundled.bytes.Length <= MaximumAssetBytes)
                {
                    byte[] bundledBytes = bundled.bytes;
                    SaveCache(directory, cachePath, bundledBytes);
                    progress?.Invoke(1f);
                    return bundledBytes;
                }
            }

            Directory.CreateDirectory(directory);
            using (UnityWebRequest request = UnityWebRequest.Get(url))
            {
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

                SaveCache(directory, cachePath, data);
                progress?.Invoke(1f);
                return data;
            }
        }

        private static void SaveCache(string directory, string cachePath, byte[] data)
        {
            Directory.CreateDirectory(directory);
            string temporaryPath = cachePath + ".tmp";
            File.WriteAllBytes(temporaryPath, data);
            if (File.Exists(cachePath)) File.Delete(cachePath);
            File.Move(temporaryPath, cachePath);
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