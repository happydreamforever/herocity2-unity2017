using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using UnityEngine;

// Record Unity's actual log severity, including native engine errors that do
// not contain an Exception header. Messages, field text and packets are omitted.
public static class MigrationRuntimeLog
{
    static int faults;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Register()
    {
        Application.logMessageReceivedThreaded -= Record;
        Application.logMessageReceivedThreaded += Record;
        Debug.Log("MigrationRuntimeAudit active");
    }

    static void Record(string condition, string stack, LogType type)
    {
        if (type == LogType.Error || type == LogType.Assert || type == LogType.Exception)
        {
            string firstLine = (condition ?? "").Split('\n')[0].TrimEnd('\r');
            string fingerprint;
            using (var sha = new SHA256Managed())
                fingerprint = BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(firstLine)), 0, 8).Replace("-", "").ToLowerInvariant();
            Debug.Log("MigrationRuntimeFault type=" + type + " sequence=" + Interlocked.Increment(ref faults) + " fingerprint=" + fingerprint);
        }
    }
}
