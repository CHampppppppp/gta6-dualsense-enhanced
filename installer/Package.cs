using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using System.Globalization;
using System.Reflection;
using System.Collections.Generic;

[assembly: AssemblyTitle("GTA6 DualSense Enhanced")]
[assembly: AssemblyProduct("GTA6 DualSense Enhanced")]
[assembly: AssemblyVersion("0.9.2.2")]
[assembly: AssemblyFileVersion("0.9.2.2")]
[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

internal static class Package
{
    internal const string Version = "0.9.2";
    internal const string Backup = "DualSense-Backup-0.9.2";
    internal static readonly string[] Files = { "vodka.exe", "vodka-launcher.exe" };
    internal static readonly bool Chinese = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "zh";
    internal static string T(string cn, string en) { return Chinese ? cn : en; }

    [DllImport("msdelta.dll", CharSet=CharSet.Unicode, SetLastError=true, ExactSpelling=true)]
    private static extern bool ApplyDeltaW(long flags, string source, string delta, string result);

    static void Rebuild(string original, string bundle, string result)
    {
        string from = bundle + ".source", patch = bundle + ".part", to = bundle + ".output";
        using (var reader = new BinaryReader(File.OpenRead(bundle)))
        using (var source = new BinaryReader(File.OpenRead(original)))
        using (var target = new FileStream(result, FileMode.CreateNew, FileAccess.Write)) {
            while(reader.BaseStream.Position < reader.BaseStream.Length) {
                int offset=reader.ReadInt32(), bytes=reader.ReadInt32();
                int expected=reader.ReadInt32(), count=reader.ReadInt32();
                Check(offset>=0 && bytes>0 && offset+(long)bytes<=source.BaseStream.Length
                    && expected>0 && expected<=20971520 && count>0
                    && count<=reader.BaseStream.Length-reader.BaseStream.Position, "Invalid delta bounds");
                source.BaseStream.Position=offset;
                File.WriteAllBytes(from,source.ReadBytes(bytes));
                File.WriteAllBytes(patch,reader.ReadBytes(count));
                if(!ApplyDeltaW(0,from,patch,to)) throw new Win32Exception(Marshal.GetLastWin32Error());
                Check(new FileInfo(to).Length==expected,"Segment length mismatch");
                using (var f=File.OpenRead(to)) f.CopyTo(target);
                File.Delete(to);
            }
            target.Flush(true);
        }
    }

    internal static string Digest(string path)
    {
        using (var f = File.OpenRead(path))
        using (var h = SHA256.Create())
            return BitConverter.ToString(h.ComputeHash(f)).Replace("-", "").ToLowerInvariant();
    }

    internal static string Find(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;
        string dir = Path.GetFullPath(input.Trim().Trim('"'));
        if (File.Exists(dir)) dir = Path.GetDirectoryName(dir);
        if (!Directory.Exists(dir)) return null;
        foreach (string root in new[] {dir, Path.Combine(dir, "VODKA")})
            if (Files.All(n => File.Exists(Path.Combine(root, n)))) return root;
        // A title folder is often next to VODKA. Do not scan unrelated directories.
        var parent = Directory.GetParent(dir);
        if (parent != null && (File.Exists(Path.Combine(dir,"game_scarlett_master.exe")) ||
            string.Equals(Path.GetFileName(dir),"Game",StringComparison.OrdinalIgnoreCase))) {
            foreach (var root in new[]{Path.Combine(parent.FullName,"VODKA"),parent.FullName})
                if (Files.All(n=>File.Exists(Path.Combine(root,n)))) return root;
        }
        return null;
    }

    static void Check(bool ok, string why) { if (!ok) throw new InvalidDataException(why); }

    static void Plain(string path)
    {
        if (File.Exists(path) || Directory.Exists(path))
            Check((File.GetAttributes(path) & FileAttributes.ReparsePoint) == 0,
                  T("请使用真实文件夹，跳过了链接 ", "Link not supported: ") + path);
    }

    // Both outputs from the published 0.9.2.1 wizard, in Files order.
    // An update always rebuilds from the verified stock backup.
    static readonly string[] Previous = {
        "aa08bec90a4d390d5aeebd59a8d678a8d180af60e210281c8c8c00b9184e7f7a",
        "4f534582e530168a6393ff54894f4effaa2278962ef93f4f1626be8da95c2521"
    };

    internal enum State { Original, Previous, Enhanced, Mixed }
    internal static State Inspect(string root)
    {
        Check(!String.IsNullOrEmpty(root) && Directory.Exists(root), T("请选择 VODKA 文件夹。","Select your VODKA folder."));
        Plain(root);
        int patched = 0, previous = 0;
        for (int i=0; i<2; i++) {
            string path = Path.Combine(root, Files[i]);
            Plain(path);
            Check(File.Exists(path), T("缺少文件 ","Missing file: ") + Files[i]);
            string hash = Digest(path);
            if (hash=="89aecf048941482fac6df310c9c9af44efe4d75fb99eacaedbebed6c8a89435a"
                || hash=="d3267f5196cdf69a2bea178aeb7ac18057c94cc9b38f062cc259f131d054b1d2")
                throw new InvalidDataException(T("请先用 v0.9.0.1 安装器恢复原版，再将 VODKA 更新至 0.9.2。",
                    "Restore with the v0.9.0.1 installer first, then update VODKA to 0.9.2."));
            if (hash == Hashes.Patched[i]) patched++;
            else if (hash == Previous[i]) previous++;
            else Check(hash == Hashes.Original[i],
                Files[i] + T(" 与支持的版本不匹配。请检查 VODKA 版本及其他补丁。文件未更改。",
                " does not match a supported build. Check your VODKA version and other patches. No files changed."));
        }
        if (patched==2) return State.Enhanced;
        if (previous==2) return State.Previous;
        return patched+previous==0 ? State.Original : State.Mixed;
    }

    static void Stopped(string root)
    {
        foreach (string name in Files)
            foreach (var p in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(name)))
                using(p) {
                    string path;
                    try { path = p.MainModule.FileName; }
                    catch (InvalidOperationException) { continue; }
                    catch (Win32Exception) { throw new IOException(T("请先正常关闭游戏和启动器。","Close the game and launcher first.")); }
                    Check(!string.Equals(path, Path.Combine(root, name), StringComparison.OrdinalIgnoreCase),
                        T("请先保存进度并关闭游戏和启动器。","Save your progress and close the game and launcher first."));
                }
    }

    static string CheckedBackup(string folder, int i)
    {
        string p = Path.Combine(folder, Files[i] + ".original");
        Plain(p);
        Check(File.Exists(p) && Digest(p)==Hashes.Original[i],
            T("原版备份缺失或校验失败。请重新解压原版。","Missing or modified backup. Re-extract the original build."));
        return p;
    }

    // All replacement files exist on the target volume and are checked before the first swap.
    internal static void Run(string root, bool restore, Action<int> progress)
    {
        using (var mutex = new Mutex(false, @"Local\GTA6_DualSenseEnhanced_092")) {
            bool entered;
            try { entered = mutex.WaitOne(0); } catch (AbandonedMutexException) { entered=true; }
            Check(entered, T("另一个安装任务正在运行。","Another installation is running."));
            try { Install(root, restore, progress); }
            finally { mutex.ReleaseMutex(); }
        }
    }

    private static void Install(string root, bool restore, Action<int> progress)
    {
        root = Path.GetFullPath(root);
        State state = Inspect(root);
        Stopped(root);
        if (restore && state==State.Original) return;
        Check(restore || state!=State.Mixed, T("检测到部分安装，请先恢复原版。","Partial installation. Restore first."));
        string folder = Path.Combine(root,Backup);
        Plain(folder);
        if (!restore && state==State.Enhanced) return;
        string work = Path.Combine(root,".dse-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
        var done = new List<int>();
        bool keep = false;
        try {
            if (!restore && state==State.Original) Directory.CreateDirectory(folder);
            for(int i=0;i<2;i++) {
                string live = Path.Combine(root,Files[i]);
                string saved = Path.Combine(folder,Files[i]+".original");
                string ready = Path.Combine(work,"ready"+i);
                if (!restore && state==State.Original && !File.Exists(saved)) {
                    string temp = Path.Combine(work,"original"+i);
                    File.Copy(live,temp);
                    Check(Digest(temp)==Hashes.Original[i],"Backup verification failed");
                    File.Move(temp,saved);
                }
                saved=CheckedBackup(folder,i);
                if (restore) {
                    File.Copy(saved,ready);
                    Check(Digest(ready)==Hashes.Original[i],"Restore verification failed");
                } else {
                    string delta = Path.Combine(work,"patch"+i);
                    using(var data = Assembly.GetExecutingAssembly().GetManifestResourceStream(Files[i]+".delta"))
                    using(var dst = File.Open(delta,FileMode.CreateNew)) { data.CopyTo(dst); }
                    Check(Digest(delta)==Hashes.Delta[i],"Damaged patch");
                    Rebuild(saved,delta,ready);
                    Check(Digest(ready)==Hashes.Patched[i],"Result verification failed");
                }
                progress(15+i*34);
            }
            Stopped(root);
            Check(Inspect(root)==state,"Installation changed while preparing files");
            for(int i=0;i<2;i++) {
                string live=Path.Combine(root,Files[i]);
                string destHash=(restore ? Hashes.Original : Hashes.Patched)[i];
                if(Digest(live)==destHash) continue;
                File.Replace(Path.Combine(work,"ready"+i),live,Path.Combine(work,"rollback"+i));
                done.Add(i);
                Check(Digest(live)==destHash,"Final verification failed");
                progress(65+i*15);
            }
            Check(Inspect(root)==(restore?State.Original:State.Enhanced),"Unexpected final state");
        } catch(Exception err) {
            try {
                for (int k=done.Count-1;k>=0;k--) {
                    int i=done[k];
                    File.Replace(Path.Combine(work,"rollback"+i),Path.Combine(root,Files[i]),null);
                }
            } catch(Exception) {
                keep=true;
                throw new IOException(T("回退未完成，请保留备份和临时目录。","Rollback incomplete. Keep backup and staging folder. ") + work,err);
            }
            throw;
        } finally {
            if (!keep) {
                try {
                    foreach(string f in Directory.GetFiles(work)) File.Delete(f);
                    Directory.Delete(work);
                } catch(IOException) {} catch(UnauthorizedAccessException) {}
            }
        }
    }
}
