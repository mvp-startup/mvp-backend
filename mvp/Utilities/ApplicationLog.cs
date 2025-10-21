using mvp.Middleware.Common;
using System.Text.Json;
using LogLevel = NLog.LogLevel;
using NLog;
using NLog.Config;

namespace mvp.Utilities;

    public class ApplicationLog
    {
        private static string nlogFileName = "nlog.config";
        private static NLog.Logger logger = LogManager.Setup().LoadConfigurationFromFile(nlogFileName).GetCurrentClassLogger();

        /// <summary>
        /// Write Log ne database
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="category"></param>
        public static void WriteLog(string title, string category, Exception ex, string? customer = null, string? flow = null, string? customMessage = null, (string TraceIdentifier, string TraceId)? traceInfo = null)
        {
            string message = string.Empty;
            if (ex is not null)
                message = $"{customer ?? ""} {ex.Message} {ex.InnerException?.Message}";
            else
                message = $"{customer ?? ""} {customMessage}";
        }
        /// <summary>
        /// Write Log ne database
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="category"></param>
        public static void WriteLogError(string title, string category, Exception? ex = null, string? customer = null, string? flow = null, string? customMessage = null, (string TraceIdentifier, string TraceId)? traceInfo = null)
        {
            string message = string.Empty;
            if (ex is not null)
                message = $"{customer ?? ""} {ex.Message} {ex.InnerException?.Message}";
            else
                message = $"{customer ?? ""} {customMessage}";

            writeLog(title, category, message, LogLevel.Error, customer, flow, message, traceInfo);
        }
        /// <summary>
        /// Write Log ne database
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="category"></param>
        public static void WriteLogInfo(string title, string category, string message, string? customer = null, string? flow = null, (string TraceIdentifier, string TraceId)? traceInfo = null)
        {
            writeLog(title, category, message, LogLevel.Info, customer, flow, null, traceInfo);
        }
        public static void WriteLogError(string title, string category, string message,  string? customer = null, string? flow = null, string? customMessage = null, (string TraceIdentifier, string TraceId)? traceInfo = null)
        {
            writeLog(title, category, message, LogLevel.Info, customer, flow, customMessage, traceInfo);
        }
        private static void writeLog(string title, string category, string message, LogLevel level, string? customer = null, string? flow = null, string? customMessage = null, (string TraceIdentifier, string TraceId)? traceInfo = null)
        {
            LogEventInfo theEvent = new LogEventInfo(level, null, message);
            theEvent.Properties["title"] = title;
            theEvent.Properties["category"] = category;
            IPHostEntry ip = Dns.GetHostEntry(Environment.MachineName);
            //string truncatedMsg = Truncate(msg, 1350);
            string newMsg = message + "\n Username: " + Environment.UserName + "\n IPAddress: " + ip.AddressList[0].ToString() + "\n Hostname: " + ip.HostName;
            theEvent.Properties["msg"] = newMsg;
            theEvent.Properties["requestId"] = traceInfo?.TraceIdentifier;
            theEvent.Properties["traceId"] = traceInfo?.TraceId;
            theEvent.Properties["customer"] = customer;
            theEvent.Properties["flow"] = flow;
            logger.Log(theEvent);
        }
        public static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }
    }
