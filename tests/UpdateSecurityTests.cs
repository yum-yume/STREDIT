using System;
using System.IO;
using System.Text;

// Replace network, UI and shell effects only. AppUpdates.Check is the real source.
namespace System.Net
{
    public class WebRequest
    {
        public static HttpWebRequest Last;
        public static WebRequest Create(string url) { Last = new HttpWebRequest { RequestUri = new Uri(url) }; return Last; }
    }
    public class HttpWebRequest : WebRequest
    {
        public Uri RequestUri; public object Proxy; public bool AllowAutoRedirect = true;
        public int Timeout; public int ReadWriteTimeout;
        public HttpWebResponse GetResponse() { return new HttpWebResponse(); }
    }
    public class HttpWebResponse : IDisposable
    {
        public static string Body;
        public HttpStatusCode StatusCode { get { return HttpStatusCode.OK; } }
        public Stream GetResponseStream() { return new MemoryStream(Encoding.UTF8.GetBytes(Body)); }
        public void Dispose() { }
    }
}
namespace System.Diagnostics
{
    public class Process
    {
        public static string Started;
        public static Process Start(string target) { Started = target; return new Process(); }
    }
}
namespace System.Windows.Forms
{
    public enum DialogResult { OK, Cancel }
    public enum MessageBoxButtons { OKCancel }
    public class Application
    {
        public static string ProductName { get { return "STREDIT"; } }
        public static string ProductVersion { get { return "1.0.0.0"; } }
    }
    public class MessageBox
    {
        public static DialogResult Show(string message, string title) { return DialogResult.OK; }
        public static DialogResult Show(string message, string title, MessageBoxButtons buttons) { return DialogResult.OK; }
    }
}
public class UpdateSecurityTests
{
    private static int failures;
    private static void Check(string body, bool allowed, string name)
    {
        System.Net.HttpWebResponse.Body = body;
        System.Diagnostics.Process.Started = null;
        try
        {
            CraftNetTools.AppUpdates.Check();
            bool launched = System.Diagnostics.Process.Started != null;
            if (launched != allowed) throw new Exception("unexpected launch decision");
            if (System.Net.WebRequest.Last.RequestUri.Scheme != "https") throw new Exception("metadata transport is not HTTPS");
            if (System.Net.WebRequest.Last.AllowAutoRedirect) throw new Exception("metadata redirects allowed");
            Console.WriteLine("PASS " + name);
        }
        catch (Exception ex) { failures++; Console.WriteLine("FAIL " + name + ": " + ex.Message); }
    }
    public static int Main()
    {
        Check("9999\nhttps://www.craftnet.nl/download\n", true, "ordinary HTTPS update");
        Check("9999\nfile:///C:/Windows/System32/calc.exe\n", false, "file URL");
        Check("9999\n\\\\attacker.example\\share\\update.exe\n", false, "UNC path");
        Check("9999\njavascript:alert(1)\n", false, "custom scheme");
        Check("9999\nhttp://www.craftnet.nl/download\n", false, "HTTP downgrade");
        Check("9999\nhttps://user:password@example.com/download\n", false, "URL credentials");
        Check("not-a-version\nhttps://example.com/download\n", false, "malformed version");
        Check("", false, "empty response");
        Check("1\nhttps://www.craftnet.nl/download\n", false, "older version");
        return failures == 0 ? 0 : 1;
    }
}
