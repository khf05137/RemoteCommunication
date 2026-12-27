# Protocol Test Application

A Windows Forms application that exercises the repository's SSH, Telnet, SCP, and FTP implementations through the shared provider APIs.

## Features

- Separate SSH, Telnet, SCP, and FTP tabs with independent connection settings and logs.
- SSH and Telnet command execution in an authenticated shell session.
- SCP and FTP upload and download of individual files.
- Configurable host, port, user, password, Telnet shell prompt, and FTP KeepAlive behavior.
- Required SHA-256 host-key pin for SSH and SCP connections.

## Build and run

Open `RemoteCommunication.sln` in Visual Studio, restore NuGet packages, and build `ProtocolTestApp` for .NET Framework 4.8. The project copies the SSH.NET plugin and its dependencies into the app's `Plugins` directory as part of its build. Connect to a server with the matching protocol enabled, enter credentials, and use the Run or file-transfer controls after connecting.

For SSH and SCP, obtain the server's host-key SHA-256 fingerprint through a trusted channel and enter it exactly as shown (with or without the `SHA256:` prefix). Connections fail when the key does not match. The app supports password authentication; private-key authentication is not exposed by the library's current provider APIs.

Telnet and FTP transmit credentials and data without transport encryption. Use them only in an isolated test environment. Logs include shell commands and server output, so avoid running commands that print credentials or other sensitive data.

## Operations

- SSH and Telnet commands are sent as one line and the output is written to the protocol log. Only run trusted commands.
- For uploads, select a local file and enter a full remote file path, including the filename. For downloads, enter the remote file path and choose the local save location.
- Remote directories must already exist. FTP paths follow the server's FTP-root rules; SCP requires an SSH server that supports SCP.
- Disconnect to close the session. The app also closes active sessions when its window exits.
