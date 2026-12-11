# Update security checks

Run `powershell -File tests/Run-UpdateSecurityTests.ps1` from the repository root on Windows with the .NET Framework C# compiler installed.

The harness compiles the actual updater from all three editions with doubles for network, confirmation dialogs, and process launch. It checks ordinary HTTPS updates, rejected non-HTTPS or credential-bearing targets, malformed/empty metadata, and older versions. No remote server is contacted and no downloaded program is started.

The updater now requires HTTPS metadata, rejects redirects, and only opens absolute HTTPS URLs on the default port without embedded credentials. If the legacy update service cannot provide HTTPS, automatic updates fail closed; use a trusted manual download until the service is updated.

The updater sources also compile independently against the actual .NET Framework and Windows Forms assemblies. The complete historical application and live update hosting require separate integration verification.
