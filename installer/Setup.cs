using System;
using System.Drawing;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
using System.Threading.Tasks;

internal sealed class Setup : Form
{
    readonly Color ink=Color.FromArgb(24,34,53), muted=Color.FromArgb(76,89,110), accent=Color.FromArgb(28,76,196);
    readonly Button pick = new Button(), action = new Button();
    readonly Label folder = new Label(), hint = new Label(), summary = new Label();
    readonly ProgressBar bar=new ProgressBar();
    readonly CheckBox launch = new CheckBox();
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
        ClientSize=new Size(584,399);
        MaximizeBox=false;FormBorderStyle=FormBorderStyle.FixedSingle;
        StartPosition=FormStartPosition.CenterScreen;
        BackColor=Color.FromArgb(246,248,252);
        ForeColor=ink;
        var tag=new Label();
        TextRow(tag, "VODKA    /    0.9.0     ·     WINDOWS x64",18,25,9,true);
        tag.ForeColor=accent;
        TextRow(new Label(),"GTA6 DualSense Enhanced",44,45,20,true);
        TextRow(new Label(),T("拖入 VODKA 文件夹，或选择其中的 vodka.exe。","Drop a VODKA folder here or select its vodka.exe."),90,29,10,false);
        TextRow(folder,"",133,41,10,false);
        folder.Width=395;folder.AutoEllipsis=true;folder.BackColor=Color.White;folder.Padding=new Padding(8,0,4,0);
        ButtonStyle(pick,false);pick.Text=T("选择文件","Browse…"); Add(pick,433,133,124,41);
        TextRow(summary,"",188,30,11,true);
        TextRow(hint,"",221,57,10,false);
        bar.Minimum=0;bar.Maximum=100;Add(bar,27,292,530,5);
        launch.Text=T("安装后打开启动器","Open launcher after install");launch.Checked=true;Add(launch,25,323,282,44);
        ButtonStyle(action,true);Add(action,319,321,238,49);
        action.Click+=async (s,e)=>await Execute();
        pick.Click+=(s,e)=>{
            using(var dialog=new OpenFileDialog()){
                dialog.Filter="VODKA|vodka.exe;vodka-launcher.exe";
                if(dialog.ShowDialog(this)==DialogResult.OK) Locate(dialog.FileName);
            }
        };
        AllowDrop=true;
        DragEnter+=(s,e)=>{if(!busy && e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};
        DragDrop+=(s,e)=>{var files=e.Data.GetData(DataFormats.FileDrop) as string[];if(!busy && files!=null && files.Length==1) Locate(files[0]);};
        FormClosing+=(s,e)=>{if(busy)e.Cancel=true;};
        Shown+=(s,e)=>{Locate(args.Length>0?args[0]:AppDomain.CurrentDomain.BaseDirectory);};
    }

    void Locate(string path) {
        target=null;action.Enabled=false;bar.Value=0;
        action.Text=T("安装增强版","Install enhanced");
        summary.Text=T("等待选择 VODKA 0.9.0","Select VODKA 0.9.0");
        folder.Text=T("尚未选择","No folder selected");
        hint.Text=T("只更新运行程序和启动器。原文件会自动备份，存档、设置和 MOD 保持原样。","Only the runtime and launcher are patched. Both are backed up. Saves, settings and mods stay in place.");
        launch.Visible=true;
        try {
            string root=Package.Find(path);
            if(root==null)return;
            folder.Text=root;
            state=Package.Inspect(root);
            target=root;
            if(state!=Package.State.Original) {
                summary.Text=state==Package.State.Mixed?T("安装不完整","Partial install"):T("已安装增强版","Enhanced version installed");
                hint.Text=T("选择恢复只会还原原版程序并移除本工具创建的快速启动脚本。","Restore puts back the original programs and removes our unmodified quick start script.");
                launch.Visible=false; action.Text=T("恢复原版","Restore original");
            } else {
                summary.Text=T("已验证官方版 0.9.0","Verified original 0.9.0");
            }
            action.Enabled=true;
        } catch(Exception ex) {
            summary.Text=T("无法安装","Cannot install");hint.Text=ex.Message;
        }
    }

    async Task Execute() {
        if(target==null){Close();return;}
        if(busy)return;
        bool restore=state!=Package.State.Original;
        bool open=!restore && launch.Checked;
        if (restore && MessageBox.Show(this,T("确定要恢复原版程序吗？","Restore both original programs?"),Text,
            MessageBoxButtons.OKCancel,MessageBoxIcon.Question)!=DialogResult.OK)return;
        busy=true; pick.Enabled=launch.Enabled=action.Enabled=false;
        string root=target;
        try {
            summary.Text=restore?T("正在恢复原版…","Restoring…"):T("正在安装…","Installing…");
            hint.Text=T("正在核对原文件和安装结果，请稍候。","Checking backups and verifying both files.");
            bar.Value=4;
            await Task.Run(()=>Package.Run(root,restore,n=>BeginInvoke((Action)(()=>{bar.Value=n;}))));
            bar.Value=100;
            summary.Text=restore?T("已恢复官方版","Original restored"):T("安装成功","Ready to play");
            hint.Text=restore?T("已保留备份。直接打开原启动器即可。","Backup retained. Use the original launcher."):
                T("下次双击 Play DualSense.cmd 快速开始。再运行此安装器可恢复原版。",
                    "Use Play DualSense.cmd for a quick start. Run this installer again to restore the original.");
            target=null; launch.Visible=false;action.Text=T("完成","Done");
            if(open){
                try {
                    var start=new ProcessStartInfo(Path.Combine(root,Package.Files[1]));
                    start.UseShellExecute=false; start.WorkingDirectory=root;
                    start.EnvironmentVariables["LARP_DUALSENSE"]="native";
                    start.EnvironmentVariables["LARP_DS_SDL"]="0";
                    start.EnvironmentVariables["LARP_DS_TRIGGER_STYLE"]="enhanced";
                    start.EnvironmentVariables["LARP_PROMPTS"]="playstation";
                    Process.Start(start);
                } catch(Exception) {
                    hint.Text=T("安装成功。请手动打开 vodka-launcher.exe。","Installed. Open vodka-launcher.exe manually.");
                }
            }
        } catch(Exception ex) {
            Locate(root);
            MessageBox.Show(this,ex.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);
        } finally {
            busy=false; pick.Enabled=launch.Enabled=true;
            if(target!=null || bar.Value==100)action.Enabled=true;
        }
    }
}
