using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public static class ShortcutDiscovery {
 public static void Scan(Library lib) {
  var roots=new[] {
   Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu),
   Environment.GetFolderPath(Environment.SpecialFolder.StartMenu),
   Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory),
   Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
  };
  var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  for(int rootIndex=0;rootIndex<roots.Length;rootIndex++) {
   string root=roots[rootIndex];
   if(String.IsNullOrEmpty(root)||!Directory.Exists(root))continue;
   var dirs=new Stack<string>();dirs.Push(root);
   bool recursive=rootIndex<2;
   int visited=0;
   while(dirs.Count>0&&visited++<1500) {
    string dir=dirs.Pop();if(!seen.Add(dir))continue;
    try {
     foreach(string file in Directory.GetFiles(dir)) {
      string ext=Path.GetExtension(file).ToLowerInvariant();
      if(ext!=".lnk"&&ext!=".url")continue;
      string name=Path.GetFileNameWithoutExtension(file);
      if(Regex.IsMatch(name,@"uninstall|kaldır|launcher|başlatıcı|steam$|epic games|redistributable|documentation|readme|help|yardım|settings|ayarlar",RegexOptions.IgnoreCase))continue;
      bool gameFolder=Regex.IsMatch(dir,@"(^|[\\/])(games|game|oyunlar|oyun|gaming|my games)([\\/]|$)",RegexOptions.IgnoreCase);
      bool known=Data.Classify(name).Any(t=>t!="Diğer");
      var entry=new Entry{Name=name,Target=file};
      Data.Identify(entry);
      if(!gameFolder&&!known&&entry.Source!="Steam"&&entry.Source!="Epic")continue;
      if(lib.Games.Any(g=>String.Equals(g.Target,file,StringComparison.OrdinalIgnoreCase)||g.Id==entry.Id||Data.Norm(g.Name)==Data.Norm(name)))continue;
      Data.Add(lib,entry);
     }
    }catch(UnauthorizedAccessException){}catch(IOException){}
    if(recursive)try {
     foreach(string child in Directory.GetDirectories(dir)) {
      if((File.GetAttributes(child)&FileAttributes.ReparsePoint)==0)dirs.Push(child);
     }
    }catch(UnauthorizedAccessException){}catch(IOException){}
   }
  }
 }
}
