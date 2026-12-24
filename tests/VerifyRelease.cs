using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;

// Exercise the actual installer in a disposable folder. The game and real launcher never run.
internal static class VerifyRelease
{
    static readonly string[] Files = { "vodka.exe", "vodka-launcher.exe" };
    static void Check(bool ok, string message)
    {
        if (!ok) throw new InvalidDataException(message);
    }

    static string Digest(string file)
    {
        using (var f = File.OpenRead(file))
        using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(f));
    }

    static void Main(string[] args)
    {
        var assembly = Assembly.LoadFile(Path.GetFullPath(args[0]));
        Check(assembly.GetManifestResourceNames().OrderBy(s=>s).SequenceEqual(Files.Select(s=>s+".delta").OrderBy(s=>s)),
              "Unexpected embedded resources");
        var run = assembly.GetType("Package",true).GetMethod("Run",BindingFlags.Static | BindingFlags.NonPublic);
        string root = Path.Combine(Path.GetTempPath(), "DSE "+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try {
            foreach (string file in Files) File.Copy(Path.Combine(args[1],file),Path.Combine(root,file));
            Action<bool> install = restore=>run.Invoke(null,new object[]{root,restore,new Action<int>(n=>{})});
            install(false);
            foreach (string file in Files)
                Check(Digest(Path.Combine(args[2],file))==Digest(Path.Combine(root,file)), "Rebuild mismatch: "+file);
            Console.WriteLine("PASS final installer reproduces both intended binaries");
            Check(Directory.GetFiles(root).Select(path=>Path.GetFileName(path)).OrderBy(n=>n).SequenceEqual(Files.OrderBy(n=>n)),
                "Unexpected files in the installation root");
            Check(Directory.GetDirectories(root).Select(path=>Path.GetFileName(path)).SequenceEqual(new[]{"DualSense-Backup-0.9.2"}),
                "Unexpected directory left behind");
            Console.WriteLine("PASS no scripts, shortcuts or separate launcher");
            install(true);
            foreach (string file in Files)
                Check(Digest(Path.Combine(args[1],file))==Digest(Path.Combine(root,file)), "Restore mismatch: "+file);
            Check(Directory.GetFiles(root).Length==2,"Unexpected files after restore");
            Console.WriteLine("PASS final installer restores the stock pair byte for byte");
        } finally {
            Directory.Delete(root,true);
        }
    }
}
