using Cortex.Studio.Global.Classes.Log;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Utils
{
    public static class CxLogger
    {
        // Lista em memória para manter o histórico da sessão atual
        private static readonly List<CxLogEntry> _sessionLogs = new List<CxLogEntry>();

        // Evento disparado sempre que um novo log é registrado
        public static event Action<CxLogEntry> OnLogReceived;

        public static void Log(string origin, string message, bool isError = false)
        {
            if (string.IsNullOrWhiteSpace(message)) return;

            var entry = new CxLogEntry
            {
                Origin = origin,
                Message = message,
                IsError = isError
            };

            // Guarda no histórico
            lock (_sessionLogs)
            {
                _sessionLogs.Add(entry);
            }

            // Opcional: Você pode plugar o CxStorageUtil aqui se quiser persistir entre sessões
            CxStorageUtil.Set("Terminal_History", _sessionLogs);

            // Avisa quem estiver escutando (A Tela de Terminal ou o Modal)
            OnLogReceived?.Invoke(entry);
        }

        public static void Info(string origin, string message) => Log(origin, message, false);
        public static void Error(string origin, string message) => Log(origin, message, true);

        // Retorna uma cópia dos logs para a página do Terminal poder filtrar
        public static List<CxLogEntry> GetHistory()
        {
            lock (_sessionLogs)
            {
                return _sessionLogs.ToList();
            }
        }

        public static void Clear()
        {
            lock (_sessionLogs)
            {
                _sessionLogs.Clear();
            }
        }
    }
}
