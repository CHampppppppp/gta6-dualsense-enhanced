using System;
using System.Drawing;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
using System.Threading.Tasks;

internal sealed class Setup : Form
{
    readonly Color ink=Color.FromArgb(24,34,53), muted=Color.FromArgb(76,89,110), accent=Color.FromArgb(28,76,196);
    readonly Button pick=new Button(), action=new Button(), secondary=new Button();
    readonly Label folder=new Label(), hint=new Label(), summary=new Label();
    readonly ProgressBar bar=new ProgressBar();
    readonly CheckBox desktop=new CheckBox();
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
        ClientSize=new Size(584,424);
        MaximizeBox=false; FormBorderStyle=FormBorderStyle.FixedSingle;
        StartPosition=FormStartPosition.CenterScreen;
        BackColor=Color.FromArgb(246,248,252);
        ForeColor=ink;
        var tag=new Label();
        TextRow(tag,"VODKA    /    "+Package.Version+"     ·     WINDOWS x64",18,25,9,true);
        tag.ForeColor=accent;
        TextRow(new Label(),"GTA6 DualSense Enhanced",44,45,20,true);
        TextRow(new Label(),T("拖入游戏或 VODKA 文件夹，也可以选择游戏程序。","Drop your game or VODKA folder here, or browse for the game."),90,32,10,false);
        TextRow(folder,"",133,41,10,false);
        folder.Width=395; folder.AutoEllipsis=true; folder.BackColor=Color.White; folder.Padding=new Padding(8,0,4,0);
        ButtonStyle(pick,false); pick.Text=T("选择文件","Browse…"); Add(pick,433,133,124,41);
        TextRow(summary,"",187,31,11,true);
        TextRow(hint,"",219,58,10,false);
        bar.Minimum=0; bar.Maximum=100; Add(bar,27,283,530,5);
        desktop.Text=T("在桌面创建「GTA6 DualSense」快捷方式","Add a GTA6 DualSense desktop shortcut");
        desktop.Checked=true; Add(desktop,26,298,525,38);
        ButtonStyle(action,true); Add(action,273,350,284,49);
        ButtonStyle(secondary,false); Add(secondary,27,350,228,49);
        action.Click+=async (s,e)=>await Execute(true);
        secondary.Click+=async (s,e)=>await Execute(false);
        pick.Click+=(s,e)=>{
            using(var dialog=new OpenFileDialog()){
                dialog.Filter="GTA6 / VODKA|game_scarlett_master.exe;vodka.exe;vodka-launcher.exe";
                if(dialog.ShowDialog(this)==DialogResult.OK) Locate(dialog.FileName);
            }
        };
        AllowDrop=true;
        DragEnter+=(s,e)=>{if(!busy && e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};
        DragDrop+=(s,e)=>{var files=e.Data.GetData(DataFormats.FileDrop) as string[];if(!busy && files!=null && files.Length==1) Locate(files[0]);};
        FormClosing+=(s,e)=>{if(busy)e.Cancel=true;};
        Shown+=(s,e)=>Locate(args.Length>0?args[0]:AppDomain.CurrentDomain.BaseDirectory);
    }

    void Locate(string path) {
        target=null; action.Enabled=false; bar.Value=0;
        secondary.Visible=false; desktop.Visible=true;
        action.Text=T("安装并开始游戏","Install and play");
        summary.Text=T("选择已安装的游戏","Choose your installation");
        folder.Text=T("尚未选择","No folder selected"); tip.SetToolTip(folder,"");
        hint.Text=T("需要已能运行游戏的 VODKA 0.9.2 官方版。如果只找到游戏本体，请选择配套的 vodka.exe。",
            "Requires a working VODKA 0.9.2 installation. If the game is in a separate folder, choose vodka.exe.");
        try {
            string root=Package.Find(path);
            if(root==null)return;
            folder.Text=root; tip.SetToolTip(folder,root);
            state=Package.Inspect(root);
            target=root;
            if(state==Package.State.Mixed) {
                summary.Text=T("安装不完整","Partial installation");
                hint.Text=T("先从本地备份恢复，再重新安装。","Restore the original files from the backup before reinstalling.");
                desktop.Visible=false; secondary.Visible=true;
                secondary.Text=T("恢复原版","Restore original");
                return;
            }
            if(state==Package.State.Enhanced) {
                summary.Text=T("增强版已就绪","Ready to play");
                hint.Text=T("连接手柄，直接开始游戏。按 F10 → DualSense 调整手感。","Connect your controller. Tune the effects in F10 → DualSense.");
                action.Text=T("开始游戏","Play");
                secondary.Text=T("恢复原版","Restore original");
            } else {
                summary.Text=T("已验证官方版 0.9.2","Verified VODKA 0.9.2");
                hint.Text=T("请先关闭游戏和启动器。安装前会备份原程序，保留存档、设置和 MOD。",
                    "Close the game and launcher first. Both programs will be backed up. Saves, settings and mods stay in place.");
                secondary.Text=T("仅安装","Install only");
            }
            action.Enabled=true; secondary.Visible=true;
        } catch(Exception ex) {
            summary.Text=T("无法安装","Cannot install"); hint.Text=ex.Message;
        }
    }

    async Task Execute(bool play) {
        if(busy)return;
        if(target==null){Close();return;}
        bool restore=!play && state!=Package.State.Original;
        if(restore && MessageBox.Show(this,T("恢复原版程序并移除本工具创建的未修改快捷方式？","Restore both programs and remove unmodified shortcuts created by this installer?"),
            Text,MessageBoxButtons.OKCancel,MessageBoxIcon.Question)!=DialogResult.OK)return;
        busy=true; pick.Enabled=action.Enabled=secondary.Enabled=desktop.Enabled=false;
        string root=target;
        try {
            bool install=state==Package.State.Original;
            summary.Text=restore?T("正在恢复…","Restoring…"):install?T("正在安装…","Installing…"):T("正在检查…","Checking…");
            hint.Text=T("正在校验本地文件，请稍候。","Checking your local files.");
            bar.Value=4;
            var progress=new Progress<int>(n=>bar.Value=n);
            await Task.Run(()=>{
                if (install || restore) Package.Run(root,restore,n=>((IProgress<int>)progress).Report(n));
                else if(Package.Inspect(root)!=Package.State.Enhanced)
                    throw new IOException(T("程序已更改，请重新选择文件夹。","Installation changed. Choose the folder again."));
            });
            bool linked=false;
            if(restore || desktop.Checked) {
                try { linked=Package.Shortcut(root,Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),restore); }
                catch(Exception) { linked=false; }
            }
            Locate(root); bar.Value=100;
            if(restore) {
                summary.Text=T("已恢复官方版","Original restored");
                hint.Text=linked?T("原文件备份已保留。","Your backup has been retained."):
                    T("原文件备份已保留，桌面快捷方式未移除。","Backup retained. The desktop shortcut was left alone.");
                return;
            }
            string next=linked ? T("下次双击桌面的 GTA6 DualSense。","Next time, open GTA6 DualSense on your desktop.") :
                T("下次双击 VODKA 目录里的 Play DualSense.cmd。","Next time, use Play DualSense.cmd in the VODKA folder.");
            hint.Text=next + T("  游戏内按 F10 → DualSense 调整手感。","  Tune effects in F10 → DualSense.");
            if(play && target!=null && state==Package.State.Enhanced) {
                try {
                    using(var child=Process.Start(Package.PlayInfo(root))) {}
                    BeginInvoke(new Action(Close));
                } catch(Exception ex) {
                    summary.Text=T("已安装，启动失败","Installed. Could not start.");
                    hint.Text=ex.Message;
                }
            }
        } catch(Exception ex) {
            Locate(root);
            MessageBox.Show(this,ex.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);
        } finally {
            busy=false; pick.Enabled=secondary.Enabled=desktop.Enabled=true;
            action.Enabled=target!=null && state!=Package.State.Mixed;
        }
    }

}
