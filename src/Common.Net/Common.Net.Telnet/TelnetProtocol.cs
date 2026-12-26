using System.Collections.Generic;
using System.Text;

namespace Common.Net
{
    /// <summary>
    /// TCP の受信境界をまたいで制御シーケンスの解析状態と文字デコーダーの状態を保持します。
    /// </summary>
    internal sealed class TelnetProtocol
    {
        const byte Iac = 255, Do = 253, Dont = 254, Will = 251, Wont = 252;
        const byte Echo = 1, SuppressGoAhead = 3, TerminalType = 24;

        /// <summary>
        /// 次のバイトを本文、制御コマンド、オプション、サブネゴシエーションのいずれとして読むかを表します。
        /// </summary>
        enum State { Text, Command, Option, Sub, SubCommand }
        State state;
        byte verb, subOption, subValue;
        int subLength;
        readonly bool[] remote = new bool[256], local = new bool[256];
        readonly Decoder decoder;
        readonly char[] chars;

        bool pendingLocal = true, pendingRemote = true;
        internal bool Binary => local[0]; // 送信側で BINARY オプションが有効かどうか

        /// <summary>
        /// 使用する文字コードと受信バッファーのサイズに合わせてデコーダーと文字領域を初期化します。
        /// </summary>
        /// <param name="encoding">送受信に使用する文字コード。</param>
        /// <param name="size">1 回に受信する最大バイト数。</param>
        internal TelnetProtocol(Encoding encoding, int size)
        {
            decoder = encoding.GetDecoder();
            chars = new char[encoding.GetMaxCharCount(size)];
        }

        /// <summary>
        /// 受信バッファーから制御情報を取り除いて本文をデコードし、必要な交渉応答を reply に追加します。
        /// </summary>
        /// <param name="buffer">受信バイト列。制御情報を除いた本文を先頭に詰めるため、内容が書き換わります。</param>
        /// <param name="count">バッファーの先頭から解析するバイト数。</param>
        /// <param name="reply">相手に送信する制御応答を追記するリスト。</param>
        /// <returns>制御情報を除いてデコードした本文。本文がない場合は空文字列。</returns>
        internal string Decode(byte[] buffer, int count, List<byte> reply)
        {
            int length = 0;
            for (int i = 0; i < count; i++)
            {
                byte b = buffer[i];
                switch (state)
                {
                    case State.Text:
                        if (b == Iac) state = State.Command;
                        else buffer[length++] = b;
                        break;
                    case State.Command:
                        state = State.Text;
                        if (b == Iac) buffer[length++] = b;
                        else if (b == 250) { subLength = 0; state = State.Sub; }
                        else if (b >= Will && b <= Dont) { verb = b; state = State.Option; }
                        break;
                    case State.Option:
                        Negotiate(b, reply);
                        state = State.Text;
                        break;
                    case State.Sub:
                        if (b == Iac) state = State.SubCommand;
                        else if (subLength < 3)
                        {
                            if (subLength == 0) subOption = b;
                            else subValue = b;
                            subLength++;
                        }
                        break;
                    case State.SubCommand:
                        if (b == 240)
                        {
                            if (local[TerminalType] && subLength == 2 &&
                                subOption == TerminalType && subValue == 1)
                                reply.AddRange(new byte[] { Iac, 250, TerminalType, 0,
                                    (byte)'d', (byte)'u', (byte)'m', (byte)'b', Iac, 240 });
                            state = State.Text;
                        }
                        else { subLength = 3; state = State.Sub; }
                        break;
                }
            }
            return new string(chars, 0, decoder.GetChars(buffer, 0, length, chars, 0, false));
        }

        /// <summary>
        /// 送受信方向ごとのオプション状態を更新し、重複する交渉への応答を抑制します。
        /// </summary>
        /// <param name="option">受信した Telnet オプション番号。</param>
        /// <param name="reply">相手に送信する制御応答を追記するリスト。</param>
        void Negotiate(byte option, List<byte> reply)
        {
            bool peer = verb == Will || verb == Wont;
            bool[] active = peer ? remote : local;
            bool enable = verb == Will || verb == Do;
            if (option == 0 && (peer ? pendingRemote : pendingLocal))
            {
                if (peer) pendingRemote = false; else pendingLocal = false;
                active[0] = enable;
                return; // 接続時に送信した BINARY 要求への応答なので、再度要求しない。
            }
            bool supported = option == 0 || option == SuppressGoAhead ||
                (peer ? option == Echo : option == TerminalType);
            if (active[option] == enable) return;
            active[option] = enable && supported;
            reply.Add(Iac);
            reply.Add(peer ? (active[option] ? Do : Dont) : (active[option] ? Will : Wont));
            reply.Add(option);
        }
    }
}
