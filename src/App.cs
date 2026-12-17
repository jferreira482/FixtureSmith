// FixtureSmith - Windows wrapper: opens the app and reads scanned manuals with the Windows text reader
// Copyright (C) 2026 the FixtureSmith author. SPDX-License-Identifier: GPL-3.0-or-later. No warranty. See LICENSE.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Windows.Data.Pdf;
using Windows.Foundation;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;
using Windows.Storage.Streams;
[assembly: AssemblyTitle("FixtureSmith")]
[assembly: AssemblyProduct("FixtureSmith")]
[assembly: AssemblyVersion("0.9.0.0")]
static class App {
  static string key; static int open; static long last; static readonly object ocrLock = new object();
  [STAThread] static void Main(string[] args) {
    try {
      string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FixtureSmith");
      Directory.CreateDirectory(dir);
      string page = Path.Combine(dir, "app.html");
      using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("app.html"))
      using (FileStream f = File.Create(page)) s.CopyTo(f);
      // leitor de texto: só neste computador (127.0.0.1) e só para quem tem a chave desta abertura
      byte[] k = new byte[16]; using (var r = System.Security.Cryptography.RandomNumberGenerator.Create()) r.GetBytes(k);
      key = BitConverter.ToString(k).Replace("-", "").ToLowerInvariant();
      var l = new TcpListener(IPAddress.Loopback, 0); l.Start();
      string url = new Uri(page).AbsoluteUri + "#srv=" + ((IPEndPoint)l.LocalEndpoint).Port + "." + key;
      last = DateTime.UtcNow.Ticks;
      var th = new Thread(() => { while (true) { TcpClient c = l.AcceptTcpClient(); ThreadPool.QueueUserWorkItem(_ => Serve(c)); } }); th.IsBackground = true; th.Start();
      if (args.Length > 0 && args[0] == "--url") File.WriteAllText(args[1], url); else Open(url, page);
      // fecha sozinho depois de a janela da app fechar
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
  static void Reply(Stream s, string status, string type, string extra, byte[] body) {
    byte[] h = Encoding.ASCII.GetBytes("HTTP/1.1 " + status + "\r\nContent-Type: " + type + "\r\nContent-Length: " + body.Length + "\r\nAccess-Control-Allow-Origin: *\r\nAccess-Control-Allow-Private-Network: true\r\nAccess-Control-Expose-Headers: X-Pages\r\nCache-Control: no-store\r\nX-Content-Type-Options: nosniff\r\n" + extra + "Connection: close\r\n\r\n");
    s.Write(h, 0, h.Length); s.Write(body, 0, body.Length); s.Flush();
  }
  static void Serve(TcpClient c) {
    using (c) try {
      c.ReceiveTimeout = 30000; NetworkStream s = c.GetStream();
      var head = new StringBuilder(); int b;
      while (head.Length < 16384 && (b = s.ReadByte()) >= 0) { head.Append((char)b); if (b == 10 && head.Length > 3 && head[head.Length - 3] == '\n') break; }
      string[] hl = head.ToString().Split(new[] { "\r\n" }, StringSplitOptions.None), rq = hl[0].Split(' ');
      if (rq.Length < 2) return;
      if (!rq[1].StartsWith("/" + key + "/")) { Reply(s, "403 Forbidden", "text/plain", "", new byte[0]); return; }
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
      if (len < 0 || len > 200000000) { Reply(s, "413 Payload Too Large", "text/plain", "", new byte[0]); return; }
      var body = new byte[len]; int n = 0, g; while (n < len && (g = s.Read(body, n, len - n)) > 0) n += g;
      try {
        if (path == "ocr") Reply(s, "200 OK", "application/json", "", Encoding.UTF8.GetBytes(Ocr(body)));
        else if (path.StartsWith("pdf/")) { uint pages; byte[] img = Pdf(body, uint.Parse(path.Substring(4)), out pages); Reply(s, "200 OK", "image/png", "X-Pages: " + pages + "\r\n", img); }
        else Reply(s, "404 Not Found", "text/plain", "", new byte[0]);
      } catch (Exception e) { while (e.InnerException != null) e = e.InnerException; Reply(s, "500 Error", "text/plain; charset=utf-8", "", Encoding.UTF8.GetBytes(e.Message)); }
    } catch (IOException) { } catch (SocketException) { } catch (ObjectDisposedException) { }
  }
  static void End(IAsyncInfo a) { while (a.Status == AsyncStatus.Started) Thread.Sleep(5); if (a.Status == AsyncStatus.Error) throw a.ErrorCode; }
  static T Get<T>(IAsyncOperation<T> a) { End(a); return a.GetResults(); }
  static InMemoryRandomAccessStream Mem(byte[] b) {
    var m = new InMemoryRandomAccessStream(); var w = new DataWriter(m); w.WriteBytes(b); Get(w.StoreAsync()); w.DetachStream(); m.Seek(0); return m;
  }
  static string Ocr(byte[] img) {
    OcrEngine e = OcrEngine.TryCreateFromUserProfileLanguages(); if (e == null) throw new Exception("sem-leitor");
    using (var m = Mem(img)) {
      var d = Get(BitmapDecoder.CreateAsync(m));
      using (var bmp = Get(d.GetSoftwareBitmapAsync(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied))) {
        OcrResult r; lock (ocrLock) r = Get(e.RecognizeAsync(bmp));
        var o = new StringBuilder("{\"w\":" + bmp.PixelWidth + ",\"h\":" + bmp.PixelHeight + ",\"words\":["); bool first = true;
        foreach (OcrLine l in r.Lines) foreach (OcrWord w in l.Words) {
          if (!first) o.Append(','); first = false; var q = w.BoundingRect;
          o.Append("[\""); foreach (char ch in w.Text) { if (ch == '"' || ch == '\\') o.Append('\\').Append(ch); else if (ch < 32) o.Append(' '); else o.Append(ch); }
          o.Append("\"," + (int)q.X + "," + (int)q.Y + "," + (int)q.Width + "," + (int)q.Height + "]");
        }
        return o.Append("]}").ToString();
      }
    }
  }
  static byte[] Pdf(byte[] pdf, uint n, out uint pages) {
    using (var m = Mem(pdf)) {
      PdfDocument d = Get(PdfDocument.LoadFromStreamAsync(m)); pages = d.PageCount;
      if (n < 1 || n > pages) return new byte[0];
      using (PdfPage p = d.GetPage(n - 1)) using (var o = new InMemoryRandomAccessStream()) {
        double k = 3300 / Math.Max(p.Size.Width, p.Size.Height);
        var op = p.RenderToStreamAsync(o, new PdfPageRenderOptions { DestinationWidth = (uint)(p.Size.Width * k), DestinationHeight = (uint)(p.Size.Height * k) }); End(op); op.GetResults();
        var buf = new byte[o.Size]; o.Seek(0); var rd = new DataReader(o); Get(rd.LoadAsync((uint)o.Size)); rd.ReadBytes(buf); return buf;
      }
    }
  }
}
