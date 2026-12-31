using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Win32;

namespace SX {
static class Core {
  internal const string SteamUri="steam://run/3932890";
  internal static readonly string[] Optional={"chrome","msedge","firefox","opera","brave","browser","Spotify"};
  [StructLayout(LayoutKind.Sequential)] internal struct Memory { public uint Size,Load; public ulong Total,Available,TotalPage,AvailablePage,TotalVirtual,AvailableVirtual,Extended; }
  [DllImport("kernel32.dll",SetLastError=true)] static extern bool GlobalMemoryStatusEx(ref Memory m);
  internal static Memory ReadMemory(){ var m=new Memory(); m.Size=(uint)Marshal.SizeOf(typeof(Memory)); if(!GlobalMemoryStatusEx(ref m)) throw new InvalidOperationException("RAM unavailable"); return m; }
  internal static double GB(ulong bytes){return bytes/1073741824d;}
  internal sealed class App {internal string Name;internal long Bytes;internal int Windows;public override string ToString(){return Name+"   |   "+(Bytes/1048576d).ToString("0")+" МБ (рабочий набор, оценка)";}}
  internal static bool Allowed(string name){return Optional.Any(x=>String.Equals(x,name,StringComparison.OrdinalIgnoreCase));}
  internal static List<App> Apps(){
    var items=new List<App>(); int session=Process.GetCurrentProcess().SessionId;
    foreach(string name in Optional){
      long mem=0; int windows=0;
      foreach(var p in Process.GetProcessesByName(name)){using(p){try{if(p.SessionId!=session)continue;mem+=p.WorkingSet64;if(p.MainWindowHandle!=IntPtr.Zero)windows++;}catch{}}}
      if(windows>0)items.Add(new App{Name=name,Bytes=mem,Windows=windows});
    } return items.OrderByDescending(x=>x.Bytes).ToList();
  }
  internal static int CloseChosen(IEnumerable<string> names){
    int count=0, session=Process.GetCurrentProcess().SessionId;
    foreach(string name in names.Distinct(StringComparer.OrdinalIgnoreCase)){
      if(!Allowed(name)) continue;
      foreach(var p in Process.GetProcessesByName(name)){using(p){try{if(p.SessionId==session && p.MainWindowHandle!=IntPtr.Zero && p.CloseMainWindow())count++;}catch{}}}
    } return count;
  }
  internal static bool GameRunning(){return Process.GetProcessesByName("EscapeFromTarkov").Any();}
  internal static string FindSteamGame(){
    string steam=null; try {using(var k=Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam")){if(k!=null)steam=k.GetValue("SteamPath") as string;}}catch{}
    if(String.IsNullOrEmpty(steam))return null;
    var paths=new List<string>{steam}; try{
      string file=Path.Combine(steam,@"steamapps\libraryfolders.vdf");
      if(File.Exists(file))foreach(Match m in Regex.Matches(File.ReadAllText(file),"\"path\"\\s*\"([^\"]+)\"",RegexOptions.IgnoreCase))paths.Add(m.Groups[1].Value.Replace(@"\\",@"\"));
    }catch{}
    foreach(string path in paths.Distinct(StringComparer.OrdinalIgnoreCase)){try{
      string folder=Path.Combine(path,"steamapps"); string manifest=Path.Combine(folder,"appmanifest_3932890.acf");
      if(!File.Exists(manifest))continue;
      Match m=Regex.Match(File.ReadAllText(manifest),"\"installdir\"\\s*\"([^\"]+)\"",RegexOptions.IgnoreCase);
      if(m.Success){string f=Path.Combine(folder,"common",m.Groups[1].Value);if(Directory.Exists(f))return f;}
    }catch{}}
    return null;
  }
  internal static bool SelfTest(){
    var m=ReadMemory();
    return m.Total>0 && m.Available<=m.Total && Allowed("CHROME") && !Allowed("Discord") && !Allowed("steam") && !Allowed("BEService") && !Allowed("EscapeFromTarkov") && !Allowed("Teams") && !Allowed("EpicGamesLauncher") && !Allowed("slack") && CloseChosen(new string[]{"Discord","steam","BEService","EscapeFromTarkov"})==0 && Apps()!=null && SteamUri=="steam://run/3932890";
  }
}
sealed class MainWindow:Form {
  readonly Color Bg=Color.FromArgb(19,22,27), Card=Color.FromArgb(29,35,43), Ink=Color.FromArgb(230,235,239), Muted=Color.FromArgb(151,168,181), Accent=Color.FromArgb(93,220,181);
  Label ram, disk, status; ProgressBar meter; ListBox list; Timer timer, launchTimer; Button run; ulong before; bool dragging; Point anchor;
  Label TextAt(string text,int x,int y,int w,int h,int size,Color color){var l=new Label{Text=text,Location=new Point(x,y),Size=new Size(w,h),Font=new Font("Segoe UI",size),ForeColor=color,BackColor=Color.Transparent};Controls.Add(l);return l;}
  Button Btn(string text,int x,int y,int w,int h,Action action,bool primary=false){var b=new Button{Text=text,Location=new Point(x,y),Size=new Size(w,h),FlatStyle=FlatStyle.Flat,BackColor=primary?Accent:Card,ForeColor=primary?Bg:Ink,Font=new Font("Segoe UI",10),Cursor=Cursors.Hand};b.FlatAppearance.BorderSize=0;b.Click+=(s,e)=>action();Controls.Add(b);return b;}
  internal MainWindow(){
    Text="SX Tarkov Ready 1.1";FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.CenterScreen;ClientSize=new Size(780,520);BackColor=Bg;ForeColor=Ink;AutoScaleMode=AutoScaleMode.Dpi;Font=new Font("Segoe UI",10);
    try{Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);}catch{}
    var header=TextAt("SX  /  TARKOV READY 1.1",22,13,580,40,20,Accent);
    header.MouseDown+=(s,e)=>{if(e.Button==MouseButtons.Left){dragging=true;anchor=e.Location;}};
    header.MouseMove+=(s,e)=>{if(dragging){Left+=e.X-anchor.X;Top+=e.Y-anchor.Y;}};
    header.MouseUp+=(s,e)=>dragging=false;header.MouseCaptureChanged+=(s,e)=>dragging=false;
    Btn("—",690,13,32,32,()=>WindowState=FormWindowState.Minimized);Btn("×",729,13,32,32,()=>Close());
    TextAt("Подготовка ПК • без администратора • без изменений игры и античита",22,56,740,25,10,Muted);
    ram=TextAt("Память...",22,91,730,38,17,Ink);
    meter=new ProgressBar{Location=new Point(24,132),Size=new Size(732,12),Style=ProgressBarStyle.Continuous,Maximum=100};Controls.Add(meter);
    disk=TextAt("Поиск установки Steam...",22,152,737,58,10,Muted);
    TextAt("Автоматически найденные браузеры и музыкальные приложения. Сохраните работу заранее.",22,213,737,30,10,Ink);
    list=new ListBox{Location=new Point(24,249),Size=new Size(732,140),SelectionMode=SelectionMode.None,BackColor=Card,ForeColor=Ink,BorderStyle=BorderStyle.None,Font=new Font("Segoe UI",10)};Controls.Add(list);
    status=TextAt("Нажатие зелёной кнопки штатно закроет перечисленные приложения. Discord и Steam останутся.",22,393,735,42,10,Muted);
    Btn("Обновить список",24,449,140,44,RefreshApps);
    Btn("Без подготовки",175,449,171,44,Launch);
    Btn("Дисп. задач",357,449,123,44,()=>{try{Process.Start(new ProcessStartInfo("taskmgr.exe"){UseShellExecute=true});}catch{}});
    run=Btn("Подготовить и запустить",490,449,266,44,AutoPrepare,true);
    RefreshApps();RefreshMemory();RefreshDisk();
    timer=new Timer{Interval=1500};timer.Tick+=(s,e)=>RefreshMemory();timer.Start();FormClosed+=(s,e)=>{timer.Dispose();if(launchTimer!=null)launchTimer.Dispose();};
  }
  void RefreshApps(){
    list.Items.Clear();
    foreach(var item in Core.Apps())list.Items.Add(item);
    if(list.Items.Count==0)status.Text="Из списка безопасного закрытия открытых приложений ничего нет.";
  }
  void RefreshMemory(){try{var m=Core.ReadMemory();ram.Text=String.Format("Свободно {0:0.0} ГБ / {1:0.0} ГБ  •  занято {2}%",Core.GB(m.Available),Core.GB(m.Total),m.Load);meter.Value=(int)Math.Min(100u,m.Load);if(before>0 && launchTimer==null){double delta=(double)m.Available/1073741824d-(double)before/1073741824d;status.Text=String.Format("Изменение свободной RAM: {0:+0.00;-0.00;0.00} ГБ. Не гарантия ускорения.",delta);}}catch{ram.Text="Не удалось прочитать объём RAM.";}}
  void RefreshDisk(){try{string game=Core.FindSteamGame();if(game==null){disk.Text="Установка Steam не найдена автоматически. Если игра уже установлена, её можно запустить кнопкой Steam.";return;}var d=new DriveInfo(Path.GetPathRoot(game));disk.Text=String.Format("Игра: диск {0} • свободно {1:0} ГБ. Проверьте, что это SSD, а файл подкачки Windows управляется системой.",d.Name,Core.GB((ulong)d.AvailableFreeSpace));}catch{disk.Text="Не удалось определить диск игры. Проверьте свободное место и наличие SSD вручную.";}}
  void AutoPrepare(){
    try{
      if(Core.GameRunning()){status.Text="Tarkov уже запущен. Приложения не закрываю.";return;}
      if(launchTimer!=null){launchTimer.Stop();launchTimer.Dispose();launchTimer=null;run.Text="Подготовить и запустить";status.Text="Запуск отменён. Уже закрытые приложения можно открыть заново.";return;}
      var names=Core.Apps().Select(a=>a.Name).ToArray();
      before=Core.ReadMemory().Available;
      if(names.Length==0){Launch();return;}
      // User explicitly initiates the clearly labeled one-click preparation.
      int count=Core.CloseChosen(names);
      int seconds=5;
      run.Text="Отменить запуск";
      status.Text="Штатное закрытие: "+count+" окон. Запуск через "+seconds+" сек. Незакрытые окна не завершаются принудительно.";
      launchTimer=new Timer{Interval=1000};
      launchTimer.Tick+=(s,e)=>{
        seconds--;
        if(seconds<=0){launchTimer.Stop();launchTimer.Dispose();launchTimer=null;run.Text="Подготовить и запустить";RefreshApps();Launch();}
        else status.Text="Запуск через "+seconds+" сек. Можно отменить. Незакрытые окна не завершаются принудительно.";
      };
      launchTimer.Start();
    }catch(Exception e){status.Text="Ошибка: "+e.Message;}
  }
  void Launch(){try{if(Core.GameRunning()){status.Text="Tarkov уже запущен. Вторую копию не запускаю.";return;}Process.Start(new ProcessStartInfo(Core.SteamUri){UseShellExecute=true});Close();}catch(Exception e){status.Text="Не удалось открыть Steam: "+e.Message;}}
}
static class Program {
 [STAThread] static int Main(string[] args){if(args.Length==1 && args[0]=="--selftest"){try{return Core.SelfTest()?0:1;}catch{return 2;}}Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new MainWindow());return 0;}
}}
