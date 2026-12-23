using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

internal static class RoundTrip
{
    static void Verify(bool condition, string name) {
        if(!condition) throw new Exception(name);
        Console.WriteLine("PASS " + name);
    }
    static void Reject(Action test, string name) {
        bool refused=false;
        try{test();}catch(IOException){refused=true;}catch(InvalidDataException){refused=true;}
        Verify(refused, name);
    }
    static void Main(string[] args) {
        // Use a new tree. The supplied official directory is always read-only.
        string baseDir = Path.GetFullPath(args[0]);
        if(Package.Inspect(baseDir)!=Package.State.Original)throw new InvalidDataException();
        string parent=Path.Combine(Path.GetTempPath(),"DSE test "+Guid.NewGuid().ToString("N"));
        string p=Path.Combine(parent,"VODKA");
        Directory.CreateDirectory(p);
        string run=Path.Combine(p,Package.Files[0]), ui=Path.Combine(p,Package.Files[1]);
        string script=Path.Combine(p,Package.Quick);
        string[] untouched={"data/slot/save","mods/user.asi","plugins/test.ini","launcher-config.json","bindings.ini","cache/temp.bin"};
        Action<int> nop=n=>{};
        try {
            Verify(Package.Find(parent)==null,"empty host ignored");
            foreach(string f in Package.Files)File.Copy(Path.Combine(baseDir,f),Path.Combine(p,f));
            Verify(Package.Find(parent)==p && Package.Find(ui)==p && Package.Find(p)==p,"directory and file detection");
            foreach(string file in untouched) {
                string dst=Path.Combine(p,file);
                Directory.CreateDirectory(Path.GetDirectoryName(dst));
                File.WriteAllText(dst,"DSE fixture");
            }
            File.AppendAllText(ui,"custom");
            Reject(()=>Package.Run(p,false,nop),"reject modified executable");
            Verify(Package.Digest(run)==Hashes.Original[0] && !Directory.Exists(Path.Combine(p,Package.Backup)),"no writes on mismatch");
            File.Copy(Path.Combine(baseDir,Package.Files[1]),ui,true);
            Directory.CreateDirectory(script);
            Reject(()=>Package.Run(p,false,nop),"reject directory occupying quick start path");
            Verify(Directory.Exists(script) && !Directory.Exists(Path.Combine(p,Package.Backup)),"no writes on path conflict");
            Directory.Delete(script);
            File.WriteAllText(script,"user file");
            Reject(()=>Package.Run(p,false,nop),"preserve custom quick start");
            File.Delete(script);
            using(File.Open(ui,FileMode.Open,FileAccess.Read,FileShare.None))
                Reject(()=>Package.Run(p,false,nop),"refuse busy target");
            bool injected=false;
            Reject(()=>Package.Run(p,false,n=>{if(n==65){injected=true;throw new IOException("simulated interruption");}}),"injected failure after first swap");
            Verify(injected && Package.Inspect(p)==Package.State.Original && !File.Exists(script),"automatic rollback after first swap");
            Package.Run(p,false,nop);
            Verify(Package.Inspect(p)==Package.State.Enhanced && File.ReadAllText(script)==Package.StartText,"install and verify");
            Package.Run(p,false,nop);
            Verify(Package.Inspect(p)==Package.State.Enhanced,"idempotent install");
            string bak=Path.Combine(p,Package.Backup,Package.Files[0]+".original");
            Reject(()=>Package.Run(p,true,n=>{if(n==65)throw new IOException("simulated interrupted restore");}),"interrupt restore after first swap");
            Verify(Package.Inspect(p)==Package.State.Enhanced && File.ReadAllText(script)==Package.StartText,"automatic rollback of interrupted restore");
            File.AppendAllText(bak,"changed");
            Reject(()=>Package.Run(p,true,nop),"corrupt backup blocked");
            Verify(Package.Inspect(p)==Package.State.Enhanced,"kept working installation");
            File.Copy(Path.Combine(baseDir,Package.Files[0]),bak,true);
            Package.Run(p,true,nop);
            Verify(Package.Inspect(p)==Package.State.Original && !File.Exists(script),"restore original pair and remove own shortcut");
            Package.Run(p,false,nop);
            File.WriteAllText(script,"customized");
            File.Copy(Path.Combine(baseDir,Package.Files[1]),ui,true);
            Verify(Package.Inspect(p)==Package.State.Mixed,"detect partial installation");
            Reject(()=>Package.Run(p,false,nop),"partial installation requires recovery");
            Package.Run(p,true,nop);
            Verify(Package.Inspect(p)==Package.State.Original && File.ReadAllText(script)=="customized","recover mixed pair and keep custom script");
            Verify(untouched.All(f=>File.ReadAllText(Path.Combine(p,f))=="DSE fixture"),"config, keys, saves, cache, mods and plugins unchanged");
        } finally {
            foreach (string path in Directory.GetFiles(parent,"*",SearchOption.AllDirectories)) File.Delete(path);
            foreach (string sub in Directory.GetDirectories(parent,"*",SearchOption.AllDirectories).OrderByDescending(x=>x.Length))Directory.Delete(sub);
            Directory.Delete(parent);
        }
    }
}
