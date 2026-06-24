using Cortex.Studio.Global.Classes.Session;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Utils
{
    public static class CxStorageUtil
    {
        // Define o diretório de cache isolado no AppData do Windows
        private static readonly string CacheDirectory = PathProvider.Cache;

        // O construtor estático garante que a pasta física exista antes de qualquer leitura/escrita
        static CxStorageUtil()
        {
            if (!Directory.Exists(CacheDirectory))
            {
                Directory.CreateDirectory(CacheDirectory);
            }
        }

        // Wrapper privado para encapsular os dados e controlar a validade
        private class CacheWrapper<T>
        {
            public T Data { get; set; }
            public DateTime? ExpiryDate { get; set; }
        }

        /// <summary>
        /// Armazena (ou sobrescreve) um valor no cache.
        /// </summary>
        public static void Set<T>(string key, T data, TimeSpan? timeToLive = null)
        {
            try
            {
                var wrapper = new CacheWrapper<T>
                {
                    Data = data,
                    ExpiryDate = timeToLive.HasValue ? DateTime.UtcNow.Add(timeToLive.Value) : (DateTime?)null
                };

                string filePath = GetFilePath(key);
                string json = JsonConvert.SerializeObject(wrapper, Formatting.Indented);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CxStorageUtil] Erro ao gravar cache [{key}]: {ex.Message}");
            }
        }

        /// <summary>
        /// Recupera um valor do cache. Retorna o valor default(T) se não existir ou estiver expirado.
        /// </summary>
        public static T Get<T>(string key)
        {
            try
            {
                string filePath = GetFilePath(key);

                if (!File.Exists(filePath))
                    return default;

                string json = File.ReadAllText(filePath);
                var wrapper = JsonConvert.DeserializeObject<CacheWrapper<T>>(json);

                // Verifica se o cache passou do tempo de vida útil
                if (wrapper.ExpiryDate.HasValue && wrapper.ExpiryDate.Value < DateTime.UtcNow)
                {
                    Remove(key); // Limpa o arquivo morto automaticamente
                    return default;
                }

                return wrapper.Data;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CxStorageUtil] Erro ao ler cache [{key}]: {ex.Message}");
                return default;
            }
        }

        /// <summary>
        /// Edita um cache existente em memória e salva novamente sem alterar o tempo de expiração.
        /// </summary>
        public static bool Edit<T>(string key, Func<T, T> editAction)
        {
            T currentData = Get<T>(key);

            if (currentData == null || currentData.Equals(default(T)))
                return false;

            T updatedData = editAction(currentData);

            string filePath = GetFilePath(key);
            string json = File.ReadAllText(filePath);
            var wrapper = JsonConvert.DeserializeObject<CacheWrapper<T>>(json);

            wrapper.Data = updatedData;
            File.WriteAllText(filePath, JsonConvert.SerializeObject(wrapper, Formatting.Indented));

            return true;
        }

        /// <summary>
        /// Remove um arquivo de cache específico.
        /// </summary>
        public static void Remove(string key)
        {
            try
            {
                string filePath = GetFilePath(key);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CxStorageUtil] Erro ao excluir cache [{key}]: {ex.Message}");
            }
        }

        /// <summary>
        /// Apaga absolutamente todos os arquivos de cache armazenados na máquina.
        /// </summary>
        public static void ClearAll()
        {
            try
            {
                DirectoryInfo di = new DirectoryInfo(CacheDirectory);
                foreach (FileInfo file in di.GetFiles("*.cache"))
                {
                    file.Delete();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CxStorageUtil] Erro ao limpar todos os caches: {ex.Message}");
            }
        }

        /// <summary>
        /// Verifica se um cache existe e ainda é válido (não expirou).
        /// </summary>
        public static bool Exists(string key)
        {
            string filePath = GetFilePath(key);
            if (!File.Exists(filePath)) return false;

            try
            {
                string json = File.ReadAllText(filePath);
                var wrapper = JsonConvert.DeserializeAnonymousType(json, new { ExpiryDate = (DateTime?)null });

                if (wrapper.ExpiryDate.HasValue && wrapper.ExpiryDate.Value < DateTime.UtcNow)
                {
                    Remove(key);
                    return false;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        // Método auxiliar para criar nomes de arquivo seguros baseados na chave fornecida
        private static string GetFilePath(string key)
        {
            string safeKey = string.Join("_", key.Split(Path.GetInvalidFileNameChars()));
            return Path.Combine(CacheDirectory, $"{safeKey}.cache");
        }
    }
}
