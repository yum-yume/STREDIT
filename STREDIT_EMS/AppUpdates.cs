using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Net;
using System.IO;
using System.Windows.Forms;

using System.Diagnostics;
using System.Threading;

namespace CraftNetTools
{
    class AppUpdates
    {
        public static void Check()
        {
            if (File.Exists("noupdate.txt")) return;
            string name = Application.ProductName;
            int version = int.Parse(Application.ProductVersion.Replace(".", ""));

            string derp = string.Format("https://www.craftnet.nl/app_updates/updates.php?appname={0}&appver={1}", name, version);

            try
            {
                HttpWebRequest req = WebRequest.Create(derp) as HttpWebRequest;
                req.Timeout = 10000;
                req.ReadWriteTimeout = 10000;
                req.AllowAutoRedirect = false;
                req.Proxy = null;
                using (HttpWebResponse response = req.GetResponse() as HttpWebResponse)
                {
                    if (response.StatusCode != HttpStatusCode.OK) return;
                    using (StreamReader sr = new StreamReader(response.GetResponseStream()))
                    {
                        string responseText = sr.ReadLine();
                        if (String.IsNullOrEmpty(responseText)) return;
                        if (responseText.StartsWith("ERROR:", StringComparison.Ordinal))
                        {
                            MessageBox.Show(string.Format("Error occurred while checking for new version: {0}", responseText), name);
                        }
                        else
                        {
                            string url = sr.ReadLine();
                            int latestVersion;
                            Uri download;
                            if (!int.TryParse(responseText, out latestVersion) ||
                                !Uri.TryCreate(url, UriKind.Absolute, out download) ||
                                download.Scheme != Uri.UriSchemeHttps ||
                                !download.IsDefaultPort || !String.IsNullOrEmpty(download.UserInfo)) return;
                            if (latestVersion > version)
                            {
                                if (MessageBox.Show(string.Format("New version of STREDIT is released!\r\nVersion: {0}\r\n\r\nPress OK to go to download page!", latestVersion), name, MessageBoxButtons.OKCancel) == DialogResult.OK)
                                {
                                    Process.Start(download.AbsoluteUri);
                                }
                            }
                        }
                    }
                }
            }
            catch (WebException)
            {
                // Offline most likely

            }
        }
    }
}
