using System;
using Renci.SshNet;

namespace Common.Net
{
    internal static class SshHostKey
    {
        internal static void Require(BaseClient client, string hostKeySha256)
        {
            var pin = hostKeySha256?.Trim();
            if (string.IsNullOrEmpty(pin)) throw new ArgumentException("HostKeySha256 is required.");
            if (pin.StartsWith("SHA256:", StringComparison.Ordinal)) pin = pin.Substring(7);
            pin = pin.TrimEnd('=');
            client.HostKeyReceived += (sender, e) =>
                e.CanTrust = string.Equals(e.FingerPrintSHA256, pin, StringComparison.Ordinal);
        }
    }
}
