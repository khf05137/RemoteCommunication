# 外部コンポーネントとライセンス

[MIT-0](LICENSE) の対象は本リポジトリの独自部分です。外部パッケージの著作権と利用条件は各提供元に帰属します。このリポジトリには NuGet パッケージやビルド済み DLL を格納していません。

## 標準の通信プラグイン

.NET Framework 4.8 のビルドで解決した実行時パッケージを示します。Telnet と Mock の実装、ローダー、共通型には外部の通信用 NuGet パッケージは不要です。プロバイダーは [独自実装に差し替え](docs/plugins.md) できます。

| パッケージ | バージョン | 使用するプラグイン | ライセンス |
|---|---|---|---|
| [BouncyCastle.Cryptography](https://www.nuget.org/packages/BouncyCastle.Cryptography/2.7.0) | 2.7.0 | RemoteFileTransfer.Scp, RemoteShell.Ssh | MIT |
| [FluentFTP](https://www.nuget.org/packages/FluentFTP/55.1.0) | 55.1.0 | RemoteFileTransfer.Ftp | MIT |
| [Microsoft.Bcl.AsyncInterfaces](https://www.nuget.org/packages/Microsoft.Bcl.AsyncInterfaces/8.0.0) | 8.0.0 | RemoteFileTransfer.Scp, RemoteShell.Ssh | MIT |
| [Microsoft.Bcl.Cryptography](https://www.nuget.org/packages/Microsoft.Bcl.Cryptography/10.0.15) | 10.0.15 | RemoteFileTransfer.Scp, RemoteShell.Ssh | MIT |
| [Microsoft.Extensions.DependencyInjection.Abstractions](https://www.nuget.org/packages/Microsoft.Extensions.DependencyInjection.Abstractions/8.0.2) | 8.0.2 | RemoteFileTransfer.Scp, RemoteShell.Ssh | MIT |
| [Microsoft.Extensions.Logging.Abstractions](https://www.nuget.org/packages/Microsoft.Extensions.Logging.Abstractions/8.0.3) | 8.0.3 | RemoteFileTransfer.Scp, RemoteShell.Ssh | MIT |
| [SSH.NET](https://www.nuget.org/packages/SSH.NET/2026.0.1) | 2026.0.1 | RemoteFileTransfer.Scp, RemoteShell.Ssh | MIT |
| [System.Buffers](https://www.nuget.org/packages/System.Buffers/4.6.1) | 4.6.1 | RemoteFileTransfer.Scp, RemoteShell.Ssh | MIT |
| [System.Formats.Asn1](https://www.nuget.org/packages/System.Formats.Asn1/10.0.15) | 10.0.15 | RemoteFileTransfer.Scp, RemoteShell.Ssh | MIT |
| [System.Memory](https://www.nuget.org/packages/System.Memory/4.6.3) | 4.6.3 | RemoteFileTransfer.Scp, RemoteShell.Ssh | MIT |
| [System.Numerics.Vectors](https://www.nuget.org/packages/System.Numerics.Vectors/4.6.1) | 4.6.1 | RemoteFileTransfer.Scp, RemoteShell.Ssh | MIT |
| [System.Runtime.CompilerServices.Unsafe](https://www.nuget.org/packages/System.Runtime.CompilerServices.Unsafe/6.1.2) | 6.1.2 | RemoteFileTransfer.Scp, RemoteShell.Ssh | MIT |
| [System.Threading.Tasks.Extensions](https://www.nuget.org/packages/System.Threading.Tasks.Extensions/4.5.4) | 4.5.4 | RemoteFileTransfer.Scp, RemoteShell.Ssh | MIT |

## テストと開発

テストでは [Moq 4.20.72](https://www.nuget.org/packages/Moq/4.20.72)（BSD-3-Clause）、[Castle.Core 5.1.1](https://www.nuget.org/packages/Castle.Core/5.1.1)（Apache-2.0）、[MSTest.TestFramework](https://www.nuget.org/packages/MSTest.TestFramework/3.9.3) と [MSTest.TestAdapter](https://www.nuget.org/packages/MSTest.TestAdapter/3.9.3) 3.9.3、[Microsoft.NET.Test.Sdk 17.14.1](https://www.nuget.org/packages/Microsoft.NET.Test.Sdk/17.14.1)（各 MIT）を使用します。テスト用の出力はアプリの配布物に含めない構成です。

## 再配布時の確認

第三者の DLL を同梱する場合は、配布するバージョンの著作権表示とライセンス文、必要な付属通知を確認し、配布物に含めてください。下記は標準構成の主な表示です。パッケージの更新、差し替え、配布形態の変更時には、間接依存と各パッケージの THIRD-PARTY-NOTICES も再確認してください。

### SSH.NET

> The MIT License (MIT)
> 
> Copyright (c) Renci, Oleg Kapeljushnik, Gert Driesen and contributors
> 
> Permission is hereby granted, free of charge, to any person obtaining a copy
> of this software and associated documentation files (the "Software"), to deal
> in the Software without restriction, including without limitation the rights
> to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
> copies of the Software, and to permit persons to whom the Software is
> furnished to do so, subject to the following conditions:
> 
> The above copyright notice and this permission notice shall be included in all
> copies or substantial portions of the Software.
> 
> THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
> IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
> FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
> AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
> LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
> OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
> SOFTWARE.

### FluentFTP

> Copyright (c) 2015 Robin Rodricks and FluentFTP Contributors
> 
> Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:
> 
> The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.
> 
> THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.

### BouncyCastle.Cryptography

> MIT License (https://opensource.org/licenses/MIT)
> 
> Copyright (c) 2000-2026 The Legion of the Bouncy Castle Inc. (https://www.bouncycastle.org).
> Permission is hereby granted, free of charge, to any person obtaining a copy of this software and
> associated documentation files (the "Software"), to deal in the Software without restriction,
> including without limitation the rights to use, copy, modify, merge, publish, distribute,
> sub license, and/or sell copies of the Software, and to permit persons to whom the Software is
> furnished to do so, subject to the following conditions: The above copyright notice and this
> permission notice shall be included in all copies or substantial portions of the Software.
> 
> **THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT
> NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND
> NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM,
> DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT
> OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.**

### Microsoft.* / System.*

© Microsoft Corporation. All rights reserved.

> The MIT License (MIT)
> 
> Copyright (c) .NET Foundation and Contributors
> 
> All rights reserved.
> 
> Permission is hereby granted, free of charge, to any person obtaining a copy
> of this software and associated documentation files (the "Software"), to deal
> in the Software without restriction, including without limitation the rights
> to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
> copies of the Software, and to permit persons to whom the Software is
> furnished to do so, subject to the following conditions:
> 
> The above copyright notice and this permission notice shall be included in all
> copies or substantial portions of the Software.
> 
> THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
> IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
> FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
> AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
> LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
> OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
> SOFTWARE.
