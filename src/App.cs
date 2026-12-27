// FixtureSmith - Windows program: opens the app in an Edge or Chrome window and keeps safety copies in Documents
// Copyright (C) 2026 the FixtureSmith author. SPDX-License-Identifier: GPL-3.0-or-later. No warranty. See LICENSE.
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;
[assembly: AssemblyTitle("FixtureSmith")]
[assembly: AssemblyProduct("FixtureSmith")]
[assembly: AssemblyVersion("1.8.1.0")]
static class App {
  static string key; static int open; static long last;
  [STAThread] static void Main(string[] args) {
    try {
      string test = Environment.GetEnvironmentVariable("FSP_DIR"), dir = test ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FixtureSmith");
      Directory.CreateDirectory(dir); Copias.Folder(test);
      // its own file name: version 1.1 keeps writing app.html, and must not replace this page
      string page = Path.Combine(dir, "app2.html"); byte[] now;
      using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("app.html")) { now = new byte[s.Length]; int n = 0, g; while (n < now.Length && (g = s.Read(now, n, now.Length - n)) > 0) n += g; }
      try { File.WriteAllBytes(page, now); } catch (IOException) { if (!File.Exists(page)) throw; }
      // the service that writes the copies: only this computer (127.0.0.1), and only with the random key of this run
      byte[] k = new byte[16]; using (var r = System.Security.Cryptography.RandomNumberGenerator.Create()) r.GetBytes(k);
      key = BitConverter.ToString(k).Replace("-", "").ToLowerInvariant();
      string url = new Uri(page).AbsoluteUri;
      try {
        var l = new TcpListener(IPAddress.Loopback, 0); l.Start(); url += "#srv=" + ((IPEndPoint)l.LocalEndpoint).Port + "." + key;
        var th = new Thread(() => { while (true) { TcpClient c = l.AcceptTcpClient(); ThreadPool.QueueUserWorkItem(_ => Serve(c)); } }); th.IsBackground = true; th.Start();
      } catch (SocketException) { Open(url, page); return; }
      last = DateTime.UtcNow.Ticks;
      if (args.Length > 1 && args[0] == "--url") File.WriteAllText(args[1], url); else Open(url, page);
      // closes by itself after the app window closes
      while (Volatile.Read(ref open) > 0 || new TimeSpan(DateTime.UtcNow.Ticks - Interlocked.Read(ref last)).TotalSeconds < 120) Thread.Sleep(2000);
    } catch (Exception e) {
      MessageBox.Show("The app could not be opened.\nNão foi possível abrir a app.\n\n" + e.Message, "FixtureSmith", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
  }
  static void Open(string url, string page) {
    foreach (string b in new[] { "msedge.exe", "chrome.exe" }) {
      try { Process.Start(new ProcessStartInfo(b, "--app=\"" + url + "\"") { UseShellExecute = true }); return; } catch (System.ComponentModel.Win32Exception) { }
    }
    Process.Start(new ProcessStartInfo(page) { UseShellExecute = true });
  }
  static void Reply(Stream s, string status, string type, byte[] body) {
    byte[] h = Encoding.ASCII.GetBytes("HTTP/1.1 " + status + "\r\nContent-Type: " + type + "\r\nContent-Length: " + body.Length + "\r\nAccess-Control-Allow-Origin: *\r\nAccess-Control-Allow-Private-Network: true\r\nCache-Control: no-store\r\nX-Content-Type-Options: nosniff\r\nConnection: close\r\n\r\n");
    s.Write(h, 0, h.Length); s.Write(body, 0, body.Length); s.Flush();
  }
  static void Serve(TcpClient c) {
    using (c) try {
      c.ReceiveTimeout = 30000; NetworkStream s = c.GetStream(); var head = new StringBuilder(); int b;
      while (head.Length < 16384 && (b = s.ReadByte()) >= 0) { head.Append((char)b); if (b == 10 && head.Length > 3 && head[head.Length - 3] == '\n') break; }
      string[] hl = head.ToString().Split(new[] { "\r\n" }, StringSplitOptions.None), rq = hl[0].Split(' ');
      if (rq.Length < 2) return;
      if (!rq[1].StartsWith("/" + key + "/", StringComparison.Ordinal)) { Reply(s, "403 Forbidden", "text/plain", new byte[0]); return; }
      string path = rq[1].Substring(key.Length + 2); int len = 0;
      foreach (string h in hl) if (h.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase)) int.TryParse(h.Substring(15).Trim(), out len);
      Interlocked.Exchange(ref last, DateTime.UtcNow.Ticks);
      if (path == "live") {
        Interlocked.Increment(ref open);
        try {
          byte[] h = Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Type: text/plain\r\nAccess-Control-Allow-Origin: *\r\nCache-Control: no-store\r\nConnection: close\r\n\r\nok"); s.Write(h, 0, h.Length);
          while (true) { Thread.Sleep(5000); s.WriteByte(46); s.Flush(); }
        } finally { Interlocked.Exchange(ref last, DateTime.UtcNow.Ticks - TimeSpan.FromSeconds(100).Ticks); Interlocked.Decrement(ref open); }
      }
      if (len < 0 || len > 300000000) { Reply(s, "413 Payload Too Large", "text/plain", new byte[0]); return; }
      var body = new byte[len]; int n = 0, g; while (n < len && (g = s.Read(body, n, len - n)) > 0) n += g;
      try {
        if (path == "fotos") Reply(s, "200 OK", "application/json", Encoding.UTF8.GetBytes(Copias.Photos()));
        else if (path.StartsWith("foto/") && rq[0] == "GET") { byte[] p = Copias.Photo(path.Substring(5)); Reply(s, p == null ? "404 Not Found" : "200 OK", "application/octet-stream", p ?? new byte[0]); }
        else if (path.StartsWith("foto/") && rq[0] == "POST" && n == len) { Copias.SavePhoto(path.Substring(5), body); Reply(s, "200 OK", "text/plain", new byte[0]); }
        else if (path == "copias") Reply(s, "200 OK", "application/json", Encoding.UTF8.GetBytes(Copias.List()));
        else if (path.StartsWith("copia/") && rq[0] == "GET") { byte[] f = Copias.Read(path.Substring(6)); Reply(s, f == null ? "404 Not Found" : "200 OK", "application/json", f ?? new byte[0]); }
        else if ((path.StartsWith("copia/") || path.StartsWith("antes/")) && rq[0] == "POST" && n == len) { string[] p = path.Split('/'); Reply(s, "200 OK", "text/plain", Encoding.UTF8.GetBytes(Copias.Save(body, int.Parse(p[1]), p[0] == "antes", p.Length > 2 ? p[2] : null))); }
        else Reply(s, "404 Not Found", "text/plain", new byte[0]);
      } catch (Exception e) { Reply(s, "500 Error", "text/plain; charset=utf-8", Encoding.UTF8.GetBytes(e.Message)); }
    } catch (IOException) { } catch (SocketException) { } catch (ObjectDisposedException) { }
  }
}
