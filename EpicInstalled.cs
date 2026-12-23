using System;
using System.IO;
using System.Collections.Generic;

public static class EpicInstalled {
 public static void Scan(Library lib) {
  string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),@"Epic\UnrealEngineLauncher\LauncherInstalled.dat");
  if(!File.Exists(path))return;
  try {
   var root=Data.Json.Deserialize<Dictionary<string,object>>(File.ReadAllText(path));
   object raw;if(!root.TryGetValue("InstallationList",out raw))return;
   var list=raw as object[];if(list==null)return;
   foreach(object item in list)try {
    var d=item as Dictionary<string,object>;if(d==null)continue;
    Func<string,string> get=k=>d.ContainsKey(k)?Convert.ToString(d[k]):"";
    string dir=get("InstallLocation"),app=get("AppName"),ns=get("NamespaceId"),id=get("ItemId");
    if(dir==""||!Directory.Exists(dir)||app==""||ns==""||id=="")continue;
    if(app.StartsWith("UE_",StringComparison.OrdinalIgnoreCase))continue;
    string name=Path.GetFileName(dir.TrimEnd('\\','/'));
    if(String.IsNullOrWhiteSpace(name))continue;
    if(lib.Games.Exists(g=>String.Equals(g.InstallDir,dir,StringComparison.OrdinalIgnoreCase)||g.Target.IndexOf(app,StringComparison.OrdinalIgnoreCase)>=0))continue;
    string target="com.epicgames.launcher://apps/"+Uri.EscapeDataString(ns+":"+id+":"+app)+"?action=launch";
    Data.Add(lib,new Entry{Id="epic:"+Data.Norm(name),Name=name,Target=target,Source="Epic",InstallDir=dir});
   }catch{}
  }catch{}
 }
}
