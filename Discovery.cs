using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Reflection;
using Microsoft.Win32;

public static class Discovery {
 static bool Auxiliary(string n) {
  return Regex.IsMatch(n??"",@"uninstall|kaldır|launcher|başlatıcı|redistributable|sdk|editor|studio|tracker|manual|help|settings|ayarlar|steamvr|proton|crash|setup|benchmark|server",RegexOptions.IgnoreCase);
 }
 static void Shortcut(Library lib,string file,bool gameFolder) {
  string name=Path.GetFileNameWithoutExtension(file);
  if(String.IsNullOrWhiteSpace(name)||Auxiliary(name))return;
  string target=file,uri="";
  if(file.EndsWith(".url",StringComparison.OrdinalIgnoreCase)){
   var m=Regex.Match(File.ReadAllText(file),@"(?im)^URL=(.+)$");if(m.Success)uri=m.Groups[1].Value.Trim();
  }else{
   object shell=null,link=null;
   try{
    shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
    link=shell.GetType().InvokeMember("CreateShortcut",BindingFlags.InvokeMethod,null,shell,new object[]{file});
    string dest=Convert.ToString(link.GetType().InvokeMember("TargetPath",BindingFlags.GetProperty,null,link,null));
    string args=Convert.ToString(link.GetType().InvokeMember("Arguments",BindingFlags.GetProperty,null,link,null));
    if(dest.Contains("://"))uri=dest;
    else {var m=Regex.Match(args,@"(?:steam://(?:rungameid|run)/\d+|com\.epicgames\.launcher://[^\s""]+)",RegexOptions.IgnoreCase);if(m.Success)uri=m.Value;}
   }finally{if(link!=null&&Marshal.IsComObject(link))Marshal.ReleaseComObject(link);if(shell!=null&&Marshal.IsComObject(shell))Marshal.ReleaseComObject(shell);}
  }
  var g=new Entry{Name=name,Target=target};Data.Identify(g);
  if(uri.StartsWith("steam://",StringComparison.OrdinalIgnoreCase)||uri.StartsWith("com.epicgames.launcher://",StringComparison.OrdinalIgnoreCase)){
   g.Target=uri;Data.Identify(g);
  }else if(!gameFolder&&!Data.Classify(name).Any(t=>t!="Diğer"))return;
  Data.Add(lib,g);
 }
 public static void Scan(Library lib){
  var roots=new[]{Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
   Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory),
   Environment.GetFolderPath(Environment.SpecialFolder.StartMenu),
   Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu)};
  for(int i=0;i<roots.Length;i++){
   if(String.IsNullOrEmpty(roots[i])||!Directory.Exists(roots[i]))continue;
   var q=new Queue<Tuple<string,int>>();q.Enqueue(Tuple.Create(roots[i],0));int count=0;
   while(q.Count>0&&count++<1200){
    var d=q.Dequeue();bool gameFolder=Regex.IsMatch(d.Item1,@"(^|[\\/])(games|oyunlar|oyun|my games)([\\/]|$)",RegexOptions.IgnoreCase);
    try{
     foreach(var f in Directory.GetFiles(d.Item1)){
      string ext=Path.GetExtension(f).ToLowerInvariant();if(ext!=".url"&&ext!=".lnk")continue;
      try{Shortcut(lib,f,gameFolder);}catch{}
     }
     if(i>=2&&d.Item2<8)foreach(var sub in Directory.GetDirectories(d.Item1))
      if((File.GetAttributes(sub)&FileAttributes.ReparsePoint)==0)q.Enqueue(Tuple.Create(sub,d.Item2+1));
    }catch(IOException){}catch(UnauthorizedAccessException){}
   }
  }
  foreach(var hive in new[]{RegistryHive.CurrentUser,RegistryHive.LocalMachine})
   foreach(var view in new[]{RegistryView.Registry64,RegistryView.Registry32})try{
    using(var baseKey=RegistryKey.OpenBaseKey(hive,view))
    using(var key=baseKey.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall")){
     if(key==null)continue;
     foreach(string sub in key.GetSubKeyNames())try{
      using(var k=key.OpenSubKey(sub)){
       if(k==null)continue;
       string name=Convert.ToString(k.GetValue("DisplayName","")),dir=Convert.ToString(k.GetValue("InstallLocation",""));
       var m=Regex.Match(sub,@"^Steam App (\d+)$",RegexOptions.IgnoreCase);int id;
       if(m.Success&&name!=""&&Int32.TryParse(m.Groups[1].Value,out id)&&id>0&&Directory.Exists(dir)&&!Auxiliary(name))
        Data.Add(lib,new Entry{Id="steam:"+id,Name=name,Source="Steam",SteamId=id,Target="steam://rungameid/"+id,InstallDir=dir});
      }
     }catch{}
    }
   }catch{}
 }
}
