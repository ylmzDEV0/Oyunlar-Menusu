using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Net;
using System.Web.Script.Serialization;
using Microsoft.Win32;

public class Entry {
 public string Id="",Name="",Target="",Cover="",InstallDir="",Source="Diğer";
 public List<string> Tags=new List<string>();
 public bool Favorite,Hidden,ManualTags,Checked;
 public long Played;
 public int SteamId;
}
public class Library {
 public List<Entry> Games=new List<Entry>();
 public bool OnlineMetadata=false, AutoSync=true, SetupComplete=false;
 public int Revision;
}
public static class Data {
 public static string LoadNotice="";
 public static readonly string Root=AppDomain.CurrentDomain.BaseDirectory;
 public static readonly string[] Tags={"Co-op","FPS","TPS","Çok oyunculu","Aksiyon","Macera","Korku","Yarış","Spor","Strateji","Simülasyon","RPG","Bulmaca","Platform","Hayatta kalma","Sandbox","Battle Royale","Diğer"};
 public static readonly JavaScriptSerializer Json=new JavaScriptSerializer{MaxJsonLength=16000000};
 public static string Full(string p){if(String.IsNullOrWhiteSpace(p))return "";if(p.Contains("://"))return p;return Path.IsPathRooted(p)?p:Path.Combine(Root,p);}
 public static string Rel(string p){if(String.IsNullOrEmpty(p))return "";return p.StartsWith(Root,StringComparison.OrdinalIgnoreCase)?p.Substring(Root.Length):p;}
 public static string Norm(string n){return Regex.Replace((n??"").ToLowerInvariant(),@"[^\p{L}\p{N}]","");}
 public static string Url(Entry e){
  if(String.IsNullOrWhiteSpace(e.Target))return "";
  if(e.Target.StartsWith("steam://",StringComparison.OrdinalIgnoreCase)||e.Target.StartsWith("com.epicgames.",StringComparison.OrdinalIgnoreCase))return e.Target;
  if(e.Target.EndsWith(".url",StringComparison.OrdinalIgnoreCase)){
   try{var m=Regex.Match(File.ReadAllText(Full(e.Target)),@"(?im)^URL=(.+)$");return m.Success?m.Groups[1].Value.Trim():"";}catch{}
  }return "";
 }
 public static void Identify(Entry e){
  string u=Url(e);
  var m=Regex.Match(u,@"steam://(?:rungameid|run)/(\d+)",RegexOptions.IgnoreCase);
  if(m.Success){e.SteamId=Int32.Parse(m.Groups[1].Value);e.Source="Steam";e.Id="steam:"+e.SteamId;return;}
  if(u.StartsWith("com.epicgames",StringComparison.OrdinalIgnoreCase)){e.Source="Epic";e.Id="epic:"+Norm(e.Name);return;}
  if(e.Name.IndexOf("valorant",StringComparison.OrdinalIgnoreCase)>=0){e.Source="Riot";}else e.Source="Diğer";
  e.Id="local:"+Norm(e.Name);
 }
 public static List<string> Classify(string name){
  string n=Norm(name), t="";
  var known=new Dictionary<string,string>{
   {"aimlabs","FPS|Simülasyon"},{"alanwakeremastered","Aksiyon|Macera|Korku|TPS"},
   {"fallguys","Platform|Çok oyunculu|Aksiyon"},{"flotsam","Simülasyon|Strateji"},
   {"fortnite","TPS|Battle Royale|Co-op|Çok oyunculu|Aksiyon"},
   {"hexologic","Bulmaca"},{"minecraft","Co-op|Çok oyunculu|Sandbox|Hayatta kalma|Macera"},
   {"movingout","Co-op|Bulmaca|Çok oyunculu"},{"outlast2","Korku|Macera"},{"outlast","Korku|Macera"},
   {"overcooked2","Co-op|Bulmaca|Çok oyunculu"},{"ranchsimulator","Simülasyon|Co-op|Çok oyunculu"},
   {"roblox","Sandbox|Çok oyunculu"},{"rocketleague","Spor|Yarış|Co-op|Çok oyunculu"},
   {"trackmania","Yarış|Spor|Çok oyunculu"},{"valorant","FPS|Aksiyon|Çok oyunculu"},
   {"onlinekafatopu1","Spor|Çok oyunculu"},{"kafatopu","Spor|Çok oyunculu"}
  };
  foreach(var kv in known.OrderByDescending(x=>x.Key.Length))if(n.Contains(kv.Key)){t=kv.Value;break;}
  return t==""?new List<string>{"Diğer"}:t.Split('|').ToList();
 }
 static void ApplyLocalCovers(Library lib){
  foreach(var g in lib.Games)try{
   if(!String.IsNullOrWhiteSpace(g.Cover)&&File.Exists(Full(g.Cover)))continue;
   string rel=@"Kapaklar\"+Norm(g.Name)+".jpg";
   if(File.Exists(Full(rel)))g.Cover=rel;
  }catch{}
 }
 public static Library Load(){
  string f=Full("veri.json");
  if(File.Exists(f)){
   Library loaded=null;
   try{loaded=Json.Deserialize<Library>(File.ReadAllText(f));}catch{}
   if(loaded==null||loaded.Games==null){
    string backup=Full("veri.onceki.json");
    if(File.Exists(backup))try{loaded=Json.Deserialize<Library>(File.ReadAllText(backup));}catch{}
    string preserved=Full("veri.okunamayan-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".json");
    File.Copy(f,preserved);
    if(loaded==null||loaded.Games==null)loaded=new Library();
    LoadNotice="Kayıt dosyası okunamadı. Eski dosya korunarak "+Path.GetFileName(preserved)+" adıyla saklandı. Varsa önceki kayıt yüklendi.";
   }
   loaded.Games=loaded.Games.Where(g=>g!=null&&!String.IsNullOrWhiteSpace(g.Name)).ToList();
   foreach(var g in loaded.Games){if(g.Target==null)g.Target="";if(g.Cover==null)g.Cover="";if(g.Tags==null)g.Tags=Classify(g.Name);}
   ApplyLocalCovers(loaded);return loaded;
  }
  var lib=new Library();string old=Full("oyunlar.txt");
  if(File.Exists(old))foreach(string line in File.ReadAllLines(old,Encoding.UTF8)){
   var p=line.Split('|');if(p.Length<2||String.IsNullOrWhiteSpace(p[0]))continue;
   var e=new Entry{Name=p[0],Target=p[1],Cover=p.Length>2?p[2]:""};Identify(e);e.Tags=Classify(e.Name);lib.Games.Add(e);
  }
  return lib;
 }
 public static void Save(Library lib){
  string f=Full("veri.json"),temp=Full("veri.tmp");
  File.WriteAllText(temp,Json.Serialize(lib),new UTF8Encoding(true));
  if(File.Exists(f)){File.Copy(f,Full("veri.onceki.json"),true);File.Replace(temp,f,null);}else File.Move(temp,f);
 }
 static string Vdf(string s,string key){
  char q=(char)34;var m=Regex.Match(s,q+Regex.Escape(key)+q+@"\s+"+q+"([^"+q+"]*)"+q,RegexOptions.IgnoreCase);
  return m.Success?m.Groups[1].Value.Replace(@"\\",@"\"):"";
 }
 public static void Add(Library l,Entry e){
  if(String.IsNullOrWhiteSpace(e.Name)||String.IsNullOrWhiteSpace(e.Id))return;
  var old=l.Games.FirstOrDefault(x=>(!String.IsNullOrEmpty(x.Id)&&x.Id==e.Id)||Norm(x.Name)==Norm(e.Name));
  if(old!=null){
   if(e.SteamId>0)old.SteamId=e.SteamId;
   if(!String.IsNullOrEmpty(e.InstallDir))old.InstallDir=e.InstallDir;
   if(old.Source=="Diğer"&&e.Source!="Diğer"){
    old.Source=e.Source;
    if(e.Source=="Steam"||e.Source=="Epic"){old.Target=e.Target;old.Id=e.Id;}
   }
   if(String.IsNullOrWhiteSpace(old.Target))old.Target=e.Target;
   return;
  }
  e.Tags=Classify(e.Name);l.Games.Add(e);
 }
 public static int Sync(Library l){
  int before=l.Games.Count;var roots=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  try{
   var p=Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam");
   if(p!=null){var sp=Convert.ToString(p.GetValue("SteamPath"));if(Directory.Exists(sp))roots.Add(sp);p.Dispose();}
  }catch{}
  foreach(string sp in new[]{@"C:\Program Files (x86)\Steam",@"C:\Program Files\Steam"})if(Directory.Exists(sp))roots.Add(sp);
  foreach(var sp in roots.ToArray()){
   string vf=Path.Combine(sp,@"steamapps\libraryfolders.vdf");
   try{if(File.Exists(vf))foreach(Match m in Regex.Matches(File.ReadAllText(vf),@"\x22path\x22\s+\x22([^\x22]+)\x22",RegexOptions.IgnoreCase)){
    string p=m.Groups[1].Value.Replace(@"\\",@"\");if(Directory.Exists(p))roots.Add(p);
   }}catch{}
  }
  foreach(string sp in roots){
   string apps=Path.Combine(sp,"steamapps");if(!Directory.Exists(apps))continue;
   try{foreach(string f in Directory.GetFiles(apps,"appmanifest_*.acf")){
    try{
     string text=File.ReadAllText(f),name=Vdf(text,"name"),id=Vdf(text,"appid"),dir=Vdf(text,"installdir");
     int num;if(!Int32.TryParse(id,out num)||name==""||dir==""||!Directory.Exists(Path.Combine(apps,"common",dir)))continue;
     if(Regex.IsMatch(name,@"^(Steamworks Common Redistributables|SteamVR|Proton |Steam Linux Runtime|Ubisoft Connect Services|Steamworks SDK)",RegexOptions.IgnoreCase))continue;
     Add(l,new Entry{Id="steam:"+id,Name=name,Target="steam://rungameid/"+id,Source="Steam",SteamId=num,InstallDir=Path.Combine(apps,"common",dir)});
    }catch{}
   }}catch{}
  }
  string epic=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),@"Epic\EpicGamesLauncher\Data\Manifests");
  if(Directory.Exists(epic))try{foreach(var f in Directory.GetFiles(epic,"*.item")){
   try{
    var d=Json.Deserialize<Dictionary<string,object>>(File.ReadAllText(f));
    Func<string,string> get=k=>d.ContainsKey(k)?Convert.ToString(d[k]):"";
    string name=get("DisplayName"),loc=get("InstallLocation"),app=get("AppName"),ns=get("CatalogNamespace"),cat=get("CatalogItemId");
    if(name==""||app==""||loc==""||!Directory.Exists(loc)||get("bIsIncompleteInstall").Equals("True",StringComparison.OrdinalIgnoreCase))continue;
    if(name.StartsWith("Unreal Engine",StringComparison.OrdinalIgnoreCase))continue;
    string target="com.epicgames.launcher://apps/"+Uri.EscapeDataString(ns+":"+cat+":"+app)+"?action=launch";
    Add(l,new Entry{Id="epic:"+Norm(name),Name=name,Target=target,Source="Epic",InstallDir=loc});
   }catch{}
  }}catch{}
  Discovery.Scan(l);
  return l.Games.Count-before;
 }
 public static List<string> MapTags(IEnumerable<string> words){
  string all=String.Join(" | ",words).ToLowerInvariant();var a=new HashSet<string>();
  Action<string,string> map=(pattern,tag)=>{if(Regex.IsMatch(all,pattern,RegexOptions.IgnoreCase))a.Add(tag);};
  map(@"co.?op|cooperative","Co-op");map(@"\bfps\b|first.person shooter","FPS");map(@"\btps\b|third.person shooter","TPS");
  map(@"multi.player|pvp|mmo","Çok oyunculu");map(@"action","Aksiyon");map(@"adventure","Macera");map(@"horror","Korku");
  map(@"racing|driving","Yarış");map(@"sports|football|soccer","Spor");map(@"strategy|tactical","Strateji");
  map(@"simulation|simulator","Simülasyon");map(@"\brpg\b|role.playing","RPG");map(@"puzzle","Bulmaca");
  map(@"platform","Platform");map(@"survival","Hayatta kalma");map(@"sandbox|crafting","Sandbox");map(@"battle royale","Battle Royale");
  return Tags.Where(a.Contains).ToList();
 }
 public static Tuple<int,List<string>> Metadata(string name,int id){
  ServicePointManager.SecurityProtocol=(SecurityProtocolType)3072;
  Func<string,string> fetch=url=>{
   var req=(HttpWebRequest)WebRequest.Create(url);req.Timeout=7000;req.ReadWriteTimeout=7000;req.UserAgent="OyunlarMenusu/3.0";
   using(var res=req.GetResponse())using(var rd=new StreamReader(res.GetResponseStream(),Encoding.UTF8))return rd.ReadToEnd();
  };
  if(id==0){
   var obj=Json.Deserialize<Dictionary<string,object>>(fetch("https://store.steampowered.com/api/storesearch/?term="+Uri.EscapeDataString(name)+"&l=english&cc=us"));
   object items;if(obj.TryGetValue("items",out items)){
    var arr=items as System.Collections.IEnumerable;if(arr!=null)foreach(var it in arr){
     var d=it as Dictionary<string,object>;if(d!=null&&d.ContainsKey("name")&&Norm(Convert.ToString(d["name"]))==Norm(name)&&d.ContainsKey("id")){id=Convert.ToInt32(d["id"]);break;}
    }
   }
   if(id==0)return Tuple.Create(0,new List<string>());
   System.Threading.Thread.Sleep(1100);
  }
  string json=fetch("https://store.steampowered.com/api/appdetails?appids="+id+"&l=english&filters=genres,categories,type");
  var outer=Json.Deserialize<Dictionary<string,object>>(json);
  var item=outer.ContainsKey(id.ToString())?outer[id.ToString()] as Dictionary<string,object>:null;
  if(item==null||!item.ContainsKey("data"))return Tuple.Create(id,new List<string>());
  var data=item["data"] as Dictionary<string,object>;var words=new List<string>();
  if(data!=null)foreach(string key in new[]{"genres","categories"}){
   object raw;if(!data.TryGetValue(key,out raw))continue;
   var arr=raw as System.Collections.IEnumerable;if(arr!=null)foreach(var it in arr){var d=it as Dictionary<string,object>;if(d!=null&&d.ContainsKey("description"))words.Add(Convert.ToString(d["description"]));}
  }
  System.Threading.Thread.Sleep(1100);
  try{
   string html=fetch("https://store.steampowered.com/app/"+id+"/?l=english");
   foreach(Match m in Regex.Matches(html,@"class=\x22app_tag\x22[^>]*>\s*([^<]+)",RegexOptions.IgnoreCase))words.Add(WebUtility.HtmlDecode(m.Groups[1].Value));
  }catch{}
  return Tuple.Create(id,MapTags(words));
 }
 public static string DownloadCover(int id){
  if(id<=0)return "";
  string rel=@"Kapaklar\steam-"+id+".jpg",f=Full(rel);
  try {
   Directory.CreateDirectory(Path.GetDirectoryName(f));
   if(File.Exists(f))return rel;
   foreach(string image in new[]{"library_600x900.jpg","header.jpg"}){
    try {
     var req=(HttpWebRequest)WebRequest.Create("https://cdn.akamai.steamstatic.com/steam/apps/"+id+"/"+image);
     req.Timeout=10000;req.ReadWriteTimeout=10000;req.UserAgent="OyunlarMenusu/1.0";
     byte[] bytes;
     using(var res=req.GetResponse())using(var input=res.GetResponseStream())using(var mem=new MemoryStream()){
      input.CopyTo(mem);bytes=mem.ToArray();
     }
     using(var mem=new MemoryStream(bytes))using(var img=System.Drawing.Image.FromStream(mem)){ }
     File.WriteAllBytes(f,bytes);return rel;
    }catch{}
   }
  }catch{}
  return "";
 }
}
