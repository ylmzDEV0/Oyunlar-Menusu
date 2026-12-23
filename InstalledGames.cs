using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.Win32;

public static class InstalledGames {
 static string FindExe(string dir,string name) {
  if(String.IsNullOrWhiteSpace(dir)||!Directory.Exists(dir))return "";
  var pending=new Queue<Tuple<string,int>>();pending.Enqueue(Tuple.Create(dir,0));
  var choices=new List<Tuple<string,int>>();int count=0;
  while(pending.Count>0&&count++<150) {
   var current=pending.Dequeue();
   try {
    foreach(string f in Directory.GetFiles(current.Item1,"*.exe")) {
     string n=Path.GetFileNameWithoutExtension(f);
     if(Regex.IsMatch(n,@"unins|uninstall|setup|crash|report|redist|prereq|helper|launcher|updat|service|benchmark|editor|studio|server|config|vcredist|directx|dxsetup",RegexOptions.IgnoreCase))continue;
     int score=20-current.Item2*3;
     string a=Data.Norm(n),b=Data.Norm(name);
     if(a==b)score+=30;else if(a.Length>3&&b.Length>3&&(a.Contains(b)||b.Contains(a)))score+=14;
     if(Regex.IsMatch(current.Item1,@"[\\/](Binaries|Win64|Win32|Bin64|Bin)([\\/]|$)",RegexOptions.IgnoreCase))score+=5;
     choices.Add(Tuple.Create(f,score));
    }
    if(current.Item2<3)foreach(string sub in Directory.GetDirectories(current.Item1)) {
     if((File.GetAttributes(sub)&FileAttributes.ReparsePoint)==0&&!Regex.IsMatch(Path.GetFileName(sub),@"redist|support|installer|cache|logs|uninstall",RegexOptions.IgnoreCase))pending.Enqueue(Tuple.Create(sub,current.Item2+1));
    }
   }catch(IOException){}catch(UnauthorizedAccessException){}
  }
  var best=choices.OrderByDescending(x=>x.Item2).ThenBy(x=>x.Item1.Length).FirstOrDefault();
  return best==null?"":best.Item1;
 }
 public static void Scan(Library lib) {
  foreach(var hive in new[]{RegistryHive.CurrentUser,RegistryHive.LocalMachine})
   foreach(var view in new[]{RegistryView.Registry64,RegistryView.Registry32})try {
    using(var baseKey=RegistryKey.OpenBaseKey(hive,view))
    using(var key=baseKey.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall")) {
     if(key==null)continue;
     foreach(string sub in key.GetSubKeyNames())try {
      using(var k=key.OpenSubKey(sub)) {
       if(k==null)continue;
       Func<string,string> get=n=>Convert.ToString(k.GetValue(n,""));
       string name=get("DisplayName"),dir=get("InstallLocation"),publisher=get("Publisher"),un=get("UninstallString");
       var steam=Regex.Match(sub,@"^Steam App (\d+)$",RegexOptions.IgnoreCase);
       bool epic=Regex.IsMatch(publisher+" "+un,@"Epic Games|EpicGamesLauncher|com\.epicgames\.launcher",RegexOptions.IgnoreCase);
       if(name==""||(!steam.Success&&!epic))continue;
       if(steam.Success) {
        int id;if(!Int32.TryParse(steam.Groups[1].Value,out id))continue;
        if(dir!=""&&!Directory.Exists(dir))continue;
        Data.Add(lib,new Entry{Id="steam:"+id,Name=name,Target="steam://rungameid/"+id,Source="Steam",SteamId=id,InstallDir=dir});
       }else if(Directory.Exists(dir)) {
        var uri=Regex.Match(un,@"com\.epicgames\.launcher://apps/[^\s\x22']+",RegexOptions.IgnoreCase);
        string target=uri.Success?Regex.Replace(uri.Value,@"action=uninstall","action=launch",RegexOptions.IgnoreCase):FindExe(dir,name);
        if(target=="")continue;
        Data.Add(lib,new Entry{Id="epic:"+Data.Norm(name),Name=name,Target=target,Source="Epic",InstallDir=dir});
       }
      }
     }catch{}
    }
   }catch{}
  if(lib.ScanFolders==null)lib.ScanFolders=new List<string>();
  foreach(string root in lib.ScanFolders.ToArray())try {
   if(!Directory.Exists(root))continue;
   foreach(string dir in Directory.GetDirectories(root))try {
    if((File.GetAttributes(dir)&FileAttributes.ReparsePoint)!=0)continue;
    string name=Path.GetFileName(dir),exe=FindExe(dir,name);
    if(exe!="")Data.Add(lib,new Entry{Id="folder:"+Data.Norm(name),Name=name,Target=exe,InstallDir=dir,Source="Diğer"});
   }catch{}
   string rootExe=FindExe(root,Path.GetFileName(root.TrimEnd('\\','/')));
   if(rootExe!=""&&Path.GetDirectoryName(rootExe)==root)
    Data.Add(lib,new Entry{Id="folder:"+Data.Norm(Path.GetFileName(root)),Name=Path.GetFileName(root),Target=rootExe,InstallDir=root});
  }catch{}
 }
}
