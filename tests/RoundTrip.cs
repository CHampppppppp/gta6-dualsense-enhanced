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
    static void Upgrade(string folder, string previousInstaller) {
        const string releaseHash="26831ba09d20d3b17d8069d6898daba447d814a7832eeb020f55fa24596ba7c1";
        Verify(Package.Digest(previousInstaller)==releaseHash,"verified 0.9.2.1 installer");
        var old=Assembly.LoadFile(Path.GetFullPath(previousInstaller)).GetType("Package",true)
            .GetMethod("Run",BindingFlags.Static|BindingFlags.NonPublic);
        Action<int> nop=n=>{};
        old.Invoke(null,new object[]{folder,false,nop});
        Verify(Package.Inspect(folder)==Package.State.Previous,"recognize previous release");
        string backup=Path.Combine(folder,Package.Backup,Package.Files[1]+".original");
        string saved=backup+".saved";
        File.Move(backup,saved);
        Reject(()=>Package.Run(folder,false,nop),"upgrade refuses missing backup");
        File.WriteAllText(backup,"corrupt");
        Reject(()=>Package.Run(folder,false,nop),"upgrade refuses corrupt backup");
        Verify(Package.Inspect(folder)==Package.State.Previous,"bad backups leave previous release working");
        File.Delete(backup);
        File.Move(saved,backup);
        bool swapped=false;
        Reject(()=>Package.Run(folder,false,n=>{
            if(n==65){
                swapped=Package.Inspect(folder)==Package.State.Mixed;
                throw new IOException("interrupted upgrade");
            }
        }),"interrupt upgrade between replacements");
        Verify(swapped && Package.Inspect(folder)==Package.State.Previous,"rollback to previous release");
        Package.Run(folder,false,nop);
        Verify(Package.Inspect(folder)==Package.State.Enhanced,"update in place from 0.9.2.1");
        for(int i=0;i<Package.Files.Length;i++)
            Verify(Package.Digest(Path.Combine(folder,Package.Backup,Package.Files[i]+".original"))==Hashes.Original[i],
                   "retain stock backup of "+Package.Files[i]);
        Package.Run(folder,true,nop);
        Verify(Package.Inspect(folder)==Package.State.Original,"restore official files after upgrade");
    }
    [STAThread]
    static void Main(string[] args) {
        // Use a new tree. The supplied official directory is always read-only.
        string baseDir = Path.GetFullPath(args[0]);
        if(Package.Inspect(baseDir)!=Package.State.Original)throw new InvalidDataException();
        string parent=Path.Combine(Path.GetTempPath(),"DSE test "+Guid.NewGuid().ToString("N"));
        string p=Path.Combine(parent,"VODKA");
        Directory.CreateDirectory(p);
        string run=Path.Combine(p,Package.Files[0]), ui=Path.Combine(p,Package.Files[1]);
        string script=Path.Combine(p,"Play DualSense.cmd");
        string[] untouched={"data/slot/save","mods/user.asi","plugins/test.ini","launcher-config.json","bindings.ini","cache/temp.bin","data/7952987A/settings.ini","DualSense-Backup-0.9.0/previous"};
        Action<int> nop=n=>{};
        try {
            Verify(Package.Find(parent)==null,"empty host ignored");
            foreach(string f in Package.Files)File.Copy(Path.Combine(baseDir,f),Path.Combine(p,f));
            Verify(Package.Find(parent)==p && Package.Find(ui)==p && Package.Find(p)==p,"directory and file detection");
            string game=Directory.CreateDirectory(Path.Combine(parent,"Game")).FullName;
            string title=Path.Combine(game,"game_scarlett_master.exe");
            File.WriteAllText(title,"fixture");
            Verify(Package.Find(game)==p && Package.Find(title)==p,"discover sibling VODKA from game folder and file");
            foreach(string file in untouched) {
                string dst=Path.Combine(p,file);
                Directory.CreateDirectory(Path.GetDirectoryName(dst));
                File.WriteAllText(dst,"DSE fixture");
            }
            File.AppendAllText(ui,"custom");
            Reject(()=>Package.Run(p,false,nop),"reject modified executable");
            Verify(Package.Digest(run)==Hashes.Original[0] && !Directory.Exists(Path.Combine(p,Package.Backup)),"no writes on mismatch");
            File.Copy(Path.Combine(baseDir,Package.Files[1]),ui,true);
            using(File.Open(ui,FileMode.Open,FileAccess.Read,FileShare.None))
                Reject(()=>Package.Run(p,false,nop),"refuse busy target");
            bool injected=false;
            Reject(()=>Package.Run(p,false,n=>{if(n==65){injected=true;throw new IOException("simulated interruption");}}),"injected failure after first swap");
            Verify(injected && Package.Inspect(p)==Package.State.Original && !File.Exists(script),"automatic rollback after first swap");
            Package.Run(p,false,nop);
            Verify(Package.Inspect(p)==Package.State.Enhanced && !File.Exists(script),"install and verify");
            Package.Run(p,false,nop);
            Verify(Package.Inspect(p)==Package.State.Enhanced,"idempotent install");
            Verify(Directory.GetFiles(p,"*.cmd").Length==0 && Directory.GetFiles(p,"*.lnk").Length==0,"no extra entry points");
            Verify(Directory.GetFiles(p,"*.exe").Length==2 && File.Exists(run) && File.Exists(ui),"both launch paths preserved");
            Verify(Directory.GetDirectories(p,".dse-*").Length==0,"staging removed");
            string bak=Path.Combine(p,Package.Backup,Package.Files[0]+".original");
            Reject(()=>Package.Run(p,true,n=>{if(n==65)throw new IOException("simulated interrupted restore");}),"interrupt restore after first swap");
            Verify(Package.Inspect(p)==Package.State.Enhanced && !File.Exists(script),"automatic rollback of interrupted restore");
            File.AppendAllText(bak,"changed");
            Reject(()=>Package.Run(p,true,nop),"corrupt backup blocked");
            Verify(Package.Inspect(p)==Package.State.Enhanced,"kept working installation");
            File.Copy(Path.Combine(baseDir,Package.Files[0]),bak,true);
            Package.Run(p,true,nop);
            Verify(Package.Inspect(p)==Package.State.Original && !File.Exists(script),"restore original pair without scripts");
            File.WriteAllText(script,"customized");
            File.WriteAllText(Path.Combine(p,"My game.lnk"),"personal shortcut");
            Package.Run(p,false,nop);
            Verify(File.ReadAllText(script)=="customized" && File.ReadAllText(Path.Combine(p,"My game.lnk"))=="personal shortcut","keep custom shortcuts and scripts on install");
            File.Copy(Path.Combine(baseDir,Package.Files[1]),ui,true);
            Verify(Package.Inspect(p)==Package.State.Mixed,"detect partial installation");
            Reject(()=>Package.Run(p,false,nop),"partial installation requires recovery");
            Package.Run(p,true,nop);
            Verify(Package.Inspect(p)==Package.State.Original && File.ReadAllText(script)=="customized","recover mixed pair and keep custom script");
            if(args.Length>1) Upgrade(p,args[1]);
            Verify(File.ReadAllText(script)=="customized" && File.ReadAllText(Path.Combine(p,"My game.lnk"))=="personal shortcut","user launch paths preserved");
            Verify(untouched.All(f=>File.ReadAllText(Path.Combine(p,f))=="DSE fixture"),"config, keys, saves, cache, mods and plugins unchanged");
        } finally {
            foreach (string path in Directory.GetFiles(parent,"*",SearchOption.AllDirectories)) File.Delete(path);
            foreach (string sub in Directory.GetDirectories(parent,"*",SearchOption.AllDirectories).OrderByDescending(x=>x.Length))Directory.Delete(sub);
            Directory.Delete(parent);
        }
    }
}
