using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

// Exercise the actual installer in a disposable folder. The game and real launcher never run.
internal static class VerifyRelease
{
    static readonly string[] Files = { "vodka.exe", "vodka-launcher.exe" };
    static readonly string[] Controls = { "LARP_DUALSENSE", "LARP_DS_SDL", "LARP_DS_TRIGGER_STYLE", "LARP_PROMPTS" };
    static readonly string[] Values = { "auto", "1", null, "auto" };

    static void Check(bool ok, string message)
    {
        if (!ok) throw new InvalidDataException(message);
    }

    static string Digest(string file)
    {
        using (var f = File.OpenRead(file))
        using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(f));
    }

    // The same test binary doubles as a stand-in for the launcher.
    static void Main(string[] args)
    {
        string self = Assembly.GetExecutingAssembly().Location;
        if (Path.GetFileName(self).Equals(Files[1], StringComparison.OrdinalIgnoreCase)) {
            bool ok = args.SequenceEqual(new[]{"--play"}) &&
                Controls.Select(k=>Environment.GetEnvironmentVariable(k)).SequenceEqual(Values) &&
                Path.GetDirectoryName(self).Equals(Environment.CurrentDirectory, StringComparison.OrdinalIgnoreCase);
            string result=Path.Combine(Path.GetDirectoryName(self),"result");
            File.WriteAllText(result+".tmp", (ok ? "pass " : "fail ")+Process.GetCurrentProcess().Id);
            File.Move(result+".tmp",result);
            return;
        }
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
            string stub = Path.Combine(root,"Test & Demo");
            Directory.CreateDirectory(stub);
            File.Copy(self,Path.Combine(stub,Files[1]));
            const string script="Play DualSense.cmd";
            File.Copy(Path.Combine(root,script),Path.Combine(stub,script));
            var start = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"cmd.exe"),"/d /c \"Play DualSense.cmd\"") {
                UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=stub
            };
            for(int i=0;i<Controls.Length;i++) {
                if (Values[i]==null) start.EnvironmentVariables.Remove(Controls[i]);
                else start.EnvironmentVariables[Controls[i]]=Values[i];
            }
            using (var child=Process.Start(start))
                Check(child.WaitForExit(15000) && child.ExitCode==0, "Quick start did not finish");
            // START is asynchronous. Wait for the stub's atomic result and exit,
            // not just cmd.exe, before opening or deleting anything in its folder.
            string output=Path.Combine(stub,"result");
            Check(System.Threading.SpinWait.SpinUntil(()=>File.Exists(output),15000),"No quick-start result");
            string[] message=File.ReadAllText(output).Split(' ');
            try {
                using(var launched=Process.GetProcessById(Int32.Parse(message[1])))
                    Check(launched.WaitForExit(15000),"Stub still running");
            } catch (ArgumentException) { /* Already exited. */ }
            Check(message[0]=="pass","Quick start changed input settings or arguments");
            Console.WriteLine("PASS quick start respects input and passes --play in a path containing spaces and &");
            install(true);
            foreach (string file in Files)
                Check(Digest(Path.Combine(args[1],file))==Digest(Path.Combine(root,file)), "Restore mismatch: "+file);
            Check(!File.Exists(Path.Combine(root,script)), "Shortcut left behind");
            Console.WriteLine("PASS final installer restores the stock pair byte for byte");
        } finally {
            Directory.Delete(root,true);
        }
    }
}
