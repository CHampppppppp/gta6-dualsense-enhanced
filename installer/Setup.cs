using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;

internal sealed class Setup : Form
{
    readonly Color ink=Color.FromArgb(24,34,53), muted=Color.FromArgb(76,89,110), accent=Color.FromArgb(28,76,196);
    readonly Button pick=new Button(), action=new Button(), secondary=new Button();
    readonly Label folder=new Label(), hint=new Label(), summary=new Label();
    readonly ProgressBar bar=new ProgressBar();
    readonly Label step=new Label();
    bool finished;
    readonly ToolTip tip=new ToolTip();
    string target;
    bool busy;
    Package.State state;
    static string T(string cn,string en) { return Package.T(cn,en); }

    [STAThread]
    static void Main(string[] args) {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Setup(args));
    }

    void Add(Control c, int x, int y, int w, int h) {
        c.SetBounds(x,y,w,h);
        Controls.Add(c);
    }

    void TextRow(Label c, string text, int y, int height, float size, bool strong) {
        c.Font=new Font(Font.FontFamily,size,strong ? FontStyle.Bold : FontStyle.Regular);
        c.ForeColor=strong ? ink : muted;
        c.Text=text; c.UseMnemonic=false; c.TextAlign=ContentAlignment.MiddleLeft;
        Add(c,26,y,532,height);
    }

    void ButtonStyle(Button b, bool primary) {
        b.FlatStyle=FlatStyle.Flat;
        b.FlatAppearance.BorderSize=primary?0:1;
        b.FlatAppearance.BorderColor=Color.FromArgb(202,210,225);
        b.ForeColor=primary?Color.White:ink;
        b.BackColor=primary?accent:Color.White;
        b.Cursor=Cursors.Hand;
        b.Font=new Font(Font.FontFamily,10,FontStyle.Bold);
    }

    Setup(string[] args) {
        Text="GTA6 DualSense Enhanced";
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        Font=new Font(Package.Chinese?"Microsoft YaHei UI":"Segoe UI",10);
        AutoScaleDimensions=new SizeF(96,96);
        AutoScaleMode=AutoScaleMode.Dpi;
        ClientSize=new Size(584,418);
        MaximizeBox=false; FormBorderStyle=FormBorderStyle.FixedSingle;
        StartPosition=FormStartPosition.CenterScreen;
        BackColor=Color.FromArgb(246,248,252);
        ForeColor=ink;
        var tag=new Label();
        TextRow(tag,"VODKA    /    "+Package.Version+"     ·     WINDOWS x64",17,24,9,true);
        tag.ForeColor=accent;
        TextRow(new Label(),"GTA6 DualSense Enhanced",42,46,20,true);
        TextRow(step,"",98,27,10,true);
        step.ForeColor=accent;
        TextRow(folder,"",134,45,10,false);
        folder.Width=388; folder.AutoEllipsis=true; folder.BackColor=Color.White; folder.Padding=new Padding(8,0,4,0);
        ButtonStyle(pick,false); pick.Text=T("选择文件夹","Browse…"); Add(pick,427,134,130,45);
        TextRow(summary,"",190,30,11,true);
        TextRow(hint,"",222,74,10,false);
        bar.Minimum=0; bar.Maximum=100; Add(bar,27,307,530,6);
        ButtonStyle(action,true); Add(action,300,338,257,49);
        ButtonStyle(secondary,false); Add(secondary,27,338,208,49);
        action.Click+=async (s,e)=>{
            if (busy) return;
            if (finished) { Close(); return; }
            if (target==null) { Browse(); return; }
            await Execute(state==Package.State.Mixed);
        };
        secondary.Click+=async (s,e)=>{
            if (busy) return;
            if (!finished && target!=null && (state==Package.State.Enhanced || state==Package.State.Previous)) await Execute(true);
            else Close();
        };
        pick.Click+=(s,e)=>Browse();
        AllowDrop=true;
        DragEnter+=(s,e)=>{if(!busy && !finished && e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};
        DragDrop+=(s,e)=>{var files=e.Data.GetData(DataFormats.FileDrop) as string[];if(!busy && !finished && files!=null && files.Length==1) Locate(files[0]);};
        FormClosing+=(s,e)=>{if(busy)e.Cancel=true;};
        Shown+=(s,e)=>Locate(args.Length>0?args[0]:AppDomain.CurrentDomain.BaseDirectory);
    }

    void Browse() {
        using(var dialog=new FolderBrowserDialog()){
            dialog.Description=T("选择现有的游戏文件夹或含有 vodka.exe 的 VODKA 0.9.2 目录。","Select your game folder or the VODKA 0.9.2 folder containing vodka.exe.");
            dialog.ShowNewFolderButton=false;
            if(target!=null)dialog.SelectedPath=target;
            if(dialog.ShowDialog(this)==DialogResult.OK)Locate(dialog.SelectedPath);
        }
    }

    void Locate(string path) {
        target=null; bar.Value=0;
        action.Enabled=false;
        secondary.Visible=true; secondary.Text=T("取消","Cancel");
        step.Text=T("1 / 3   选择已有安装","1 / 3   Choose your installation");
        action.Text=T("选择文件夹","Choose folder");
        folder.Text=T("将游戏或 VODKA 文件夹拖到这里","Drop a game or VODKA folder here");
        tip.SetToolTip(folder,"");
        summary.Text=T("需要已能正常运行游戏的 VODKA 0.9.2","Requires a working VODKA 0.9.2 installation");
        hint.Text=T("如果游戏与 VODKA 不在一起，请直接选择含有 vodka.exe 的文件夹。安装后继续用原来的方式启动游戏。",
            "If VODKA is in a different location, choose the folder containing vodka.exe. After installation, start your game as usual.");
        try {
            string root=Package.Find(path);
            if(root==null) {
                if(!String.Equals(path,AppDomain.CurrentDomain.BaseDirectory,StringComparison.OrdinalIgnoreCase))
                    summary.Text=T("未在所选位置找到 VODKA","VODKA was not found in this location");
                return;
            }
            folder.Text=root; tip.SetToolTip(folder,root);
            state=Package.Inspect(root);
            target=root;
            step.Text=T("2 / 3   确认安装位置","2 / 3   Confirm installation folder");
            if(state==Package.State.Mixed) {
                summary.Text=T("检测到上次安装未完成","Incomplete installation");
                hint.Text=T("请先恢复原程序。恢复完成后，可以重新打开安装器继续安装。","Restore the original programs first. You can then reopen this installer to try again.");
                action.Text=T("恢复原版","Restore original");
            } else if(state==Package.State.Previous) {
                summary.Text=T("可从增强版 0.9.2.1 升到 0.9.2.2","Update DualSense Enhanced from 0.9.2.1 to 0.9.2.2");
                hint.Text=T("关闭游戏和 VODKA 后直接更新。安装器会校验并保留原版备份。更新后，切换键鼠时手柄通话会继续播放。",
                    "Close the game and VODKA. Updating keeps your original backup and lets calls stay on the controller when you switch to keyboard or mouse.");
                action.Text=T("更新增强功能","Update enhancement");
                secondary.Text=T("恢复原版","Restore original");
            } else if(state==Package.State.Enhanced) {
                step.Text=T("3 / 3   已安装","3 / 3   Installed");
                summary.Text=T("DualSense 增强版 0.9.2.2 已启用","DualSense Enhanced 0.9.2.2 is installed");
                hint.Text=T("照常启动游戏即可。在 F10 → DualSense 调整手感。更新 VODKA 前，请点「恢复原版」。","Start the game as usual. Adjust feedback in F10 → DualSense. Restore the original programs before updating VODKA.");
                action.Text=T("关闭","Close"); secondary.Text=T("恢复原版","Restore original"); bar.Value=100;
            } else {
                summary.Text=T("已验证官方版 0.9.2","Verified VODKA 0.9.2");
                hint.Text=T("请先保存进度，关闭游戏和 VODKA。安装器将备份并更新原目录中的两个程序，保留存档、设置、MOD 和快捷方式。",
                    "Save your progress and close the game and VODKA. Both programs will be backed up and patched in place. Your saves, settings, mods and shortcuts stay intact.");
                action.Text=T("安装增强功能","Install enhancement");
            }
        } catch(Exception ex) {
            summary.Text=T("无法安装","Cannot install"); hint.Text=ex.Message;
            action.Text=T("重新选择","Choose again");
        } finally { action.Enabled=true; }
    }

    async Task Execute(bool restore) {
        if (state==Package.State.Enhanced && !restore) { Close(); return; }
        if (restore && MessageBox.Show(this,T("将从备份恢复原版程序。确定继续吗？","Restore both original programs from the backup?"),Text,
            MessageBoxButtons.OKCancel,MessageBoxIcon.Question)!=DialogResult.OK) return;
        busy=true; pick.Enabled=action.Enabled=secondary.Enabled=false;
        string root=target;
        try {
            summary.Text=restore?T("正在恢复原版…","Restoring originals…"):T("正在安装增强功能…","Installing enhancement…");
            hint.Text=T("正在校验本地文件，请稍候。","Checking local files. Please wait.");
            bar.Value=4;
            IProgress<int> progress=new Progress<int>(n=>{if(busy)bar.Value=n;});
            await Task.Run(()=>Package.Run(root,restore,n=>progress.Report(n)));
            finished=true; bar.Value=100;
            step.Text=T("3 / 3   完成","3 / 3   Done");
            summary.Text=restore?T("已恢复官方版","Original programs restored"):T("DualSense 增强功能已安装","DualSense Enhanced installed");
            hint.Text=restore?T("继续使用原来的快捷方式启动游戏。备份已保留。","Start the game as usual. Your backup has been retained."):
                T("连接手柄，照常启动游戏即可。按 F10 → DualSense 调整手感。更新 VODKA 前，请再次打开本工具并点「恢复原版」。",
                  "Connect your controller and start the game as usual. Adjust feedback in F10 → DualSense. Before updating VODKA, reopen this tool and choose Restore original.");
            action.Text=T("完成","Finish"); secondary.Visible=false;
            AcceptButton=action;
        } catch(Exception ex) {
            Locate(root);
            MessageBox.Show(this,ex.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);
        } finally {
            busy=false; pick.Enabled=!finished; secondary.Enabled=true; action.Enabled=true;
        }
    }
}
