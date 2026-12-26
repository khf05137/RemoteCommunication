using System;
using Renci.SshNet;

namespace Common.Net
{
    /// <summary>SSH と SCP で共通のホスト鍵照合処理を提供します。</summary>
    internal static class SshHostKey
    {
        /// <summary>
        /// SHA256: 接頭辞と末尾のパディングを除いた指紋が一致した場合だけホスト鍵を信頼するよう設定します。
        /// </summary>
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
