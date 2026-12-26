using System;
using Renci.SshNet;

namespace Common.Net
{
    /// <summary>
    /// SSH と SCP で共通のホスト鍵照合処理を提供します。
    /// </summary>
    internal static class SshHostKey
    {
        /// <summary>
        /// SHA256: 接頭辞と末尾のパディングを除いた指紋が一致した場合だけホスト鍵を信頼するよう設定します。
        /// </summary>
        /// <param name="client">接続前にホスト鍵の検証処理を登録する SSH.NET クライアント。</param>
        /// <param name="hostKeySha256">信頼できる経路で確認したサーバーのホスト鍵の SHA-256 指紋。SHA256: 接頭辞は省略できます。</param>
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
