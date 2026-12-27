// FixtureSmith - automatic safety copies in Documents\FixtureSmith (the same file is used by the Free and Pro programs)
// Copyright (C) 2026 the FixtureSmith author. SPDX-License-Identifier: GPL-3.0-or-later. No warranty. See LICENSE.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
static class Copias {
  const int Max = 10; const string Head = "{\"app\":\"FixtureSmith\",\"type\":\"copia\"", Tail = ",\"end\":1}";
  // FixtureSmith-copia-2026-12-27-153012123-17.json : date, time with milliseconds, number of fixtures
  static readonly Regex Name = new Regex(@"^FixtureSmith-(copia|antes-de-repor)-(\d{4}-\d\d-\d\d-\d{9})-(\d{1,6})\.json$");
  static string dir;
  // tests give a folder of their own; nobody else sets this
  public static void Folder(string test) { dir = Path.Combine(test ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FixtureSmith"); }
  // a copy is good when it starts and ends as one: a cut file never does
  static bool Good(string f) {
    try {
      using (var s = new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)) {
        if (s.Length < Head.Length + Tail.Length) return false;
        var a = new byte[Head.Length]; var b = new byte[Tail.Length]; if (s.Read(a, 0, a.Length) != a.Length) return false; s.Seek(-b.Length, SeekOrigin.End); if (s.Read(b, 0, b.Length) != b.Length) return false;
        return Encoding.ASCII.GetString(a) == Head && Encoding.ASCII.GetString(b) == Tail;
      }
    } catch (IOException) { return false; } catch (UnauthorizedAccessException) { return false; }
  }
  static List<string> Files() { return !Directory.Exists(dir) ? new List<string>() : Directory.GetFiles(dir, "FixtureSmith-*.json").Where(f => Name.IsMatch(Path.GetFileName(f)) && Good(f)).OrderByDescending(f => Name.Match(Path.GetFileName(f)).Groups[2].Value, StringComparer.Ordinal).ToList(); }
  static int Count(string f) { return int.Parse(Name.Match(Path.GetFileName(f)).Groups[3].Value); }
  static T Alone<T>(Func<T> job) { using (var m = new Mutex(false, "FixtureSmith.Copias")) { bool own = false; try { try { own = m.WaitOne(15000); } catch (AbandonedMutexException) { own = true; } if (!own) throw new IOException("ocupado"); return job(); } finally { if (own) m.ReleaseMutex(); } } }
  public static string List() {
    return "[" + string.Join(",", Files().Select(f => { var m = Name.Match(Path.GetFileName(f)); DateTime d = DateTime.ParseExact(m.Groups[2].Value, "yyyy-MM-dd-HHmmssfff", CultureInfo.InvariantCulture);
      return "{\"f\":\"" + Path.GetFileName(f) + "\",\"at\":\"" + d.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture) + "\",\"n\":" + Count(f) + (m.Groups[1].Value == "copia" ? "" : ",\"pre\":1") + "}"; })) + "]";
  }
  public static byte[] Read(string name) { if (!Name.IsMatch(name)) return null; string f = Path.Combine(dir, name); return File.Exists(f) ? File.ReadAllBytes(f) : null; }
  // writes to a new file, reads it back, and only then lets an older copy go
  public static string Save(byte[] body, int n, bool before, string replaces) {
    if (n < 0 || n > 999999 || body.Length < Head.Length + Tail.Length || Encoding.ASCII.GetString(body, 0, Head.Length) != Head || Encoding.ASCII.GetString(body, body.Length - Tail.Length, Tail.Length) != Tail) throw new InvalidDataException("copia");
    return Alone(() => {
      Directory.CreateDirectory(dir); string name;
      do { name = "FixtureSmith-" + (before ? "antes-de-repor" : "copia") + "-" + DateTime.Now.ToString("yyyy-MM-dd-HHmmssfff", CultureInfo.InvariantCulture) + "-" + n + ".json"; if (File.Exists(Path.Combine(dir, name))) Thread.Sleep(2); else break; } while (true);
      string end = Path.Combine(dir, name), tmp = end + ".tmp";
      try {
        using (var s = new FileStream(tmp, FileMode.CreateNew, FileAccess.Write)) { s.Write(body, 0, body.Length); s.Flush(true); }
        if (!File.ReadAllBytes(tmp).SequenceEqual(body)) throw new IOException("confirmar");
        File.Move(tmp, end);
      } catch { try { File.Delete(tmp); } catch (IOException) { } catch (UnauthorizedAccessException) { } throw; }
      if (!before) Tidy(name, replaces);
      return name;
    });
  }
  // the large photos live once in Documents\\FixtureSmith\\Fotos and are never deleted by the app
  static readonly Regex PhotoName = new Regex(@"^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}\.(jpg|png)$");
  static bool Image(byte[] b) { return b.Length > 24 && b.Length < 40000000 && (b[0] == 0xFF && b[1] == 0xD8 || b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47); }
  public static string Photos() { string d = Path.Combine(dir, "Fotos"); return "[" + (Directory.Exists(d) ? string.Join(",", new DirectoryInfo(d).GetFiles().Where(f => PhotoName.IsMatch(f.Name) && f.Length > 24).Select(f => "\"" + f.Name + "\"")) : "") + "]"; }
  public static byte[] Photo(string name) { if (!PhotoName.IsMatch(name)) return null; string f = Path.Combine(dir, "Fotos", name); if (!File.Exists(f)) return null; byte[] b = File.ReadAllBytes(f); return Image(b) ? b : null; }
  public static void SavePhoto(string name, byte[] body) {
    if (!PhotoName.IsMatch(name) || !Image(body)) throw new InvalidDataException("foto");
    Alone(() => {
      string d = Path.Combine(dir, "Fotos"), end = Path.Combine(d, name), tmp = end + ".tmp"; Directory.CreateDirectory(d); if (File.Exists(end)) return 0;
      try { using (var s = new FileStream(tmp, FileMode.Create, FileAccess.Write)) { s.Write(body, 0, body.Length); s.Flush(true); } if (!File.ReadAllBytes(tmp).SequenceEqual(body)) throw new IOException("confirmar"); File.Move(tmp, end); }
      catch { try { File.Delete(tmp); } catch (IOException) { } catch (UnauthorizedAccessException) { } throw; }
      return 0;
    });
  }
  // keeps the last 10 good copies, and also the fullest one if it is older than those
  static void Tidy(string now, string replaces) {
    var l = Files().Where(f => Path.GetFileName(f).StartsWith("FixtureSmith-copia-", StringComparison.Ordinal)).ToList();
    if (l.Count == 0 || !l.Any(f => Path.GetFileName(f) == now)) return;
    string fullest = l.OrderByDescending(Count).First(); var go = new List<string>(l.Skip(Max));
    if (replaces != null && Name.IsMatch(replaces) && replaces != now && l.Count > 1 && Path.GetFileName(l[1]) == replaces) go.Add(l[1]);
    foreach (string f in go.Distinct()) if (Count(f) <= Count(Path.Combine(dir, now)) || f != fullest) try { File.Delete(f); } catch (IOException) { } catch (UnauthorizedAccessException) { }
  }
}
