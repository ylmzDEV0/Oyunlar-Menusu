using System;
using System.IO;
using System.Net;
using System.Linq;
using System.Drawing;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public static class Artwork {
 static string Clean(string s){
  return Data.Norm(Regex.Replace(s??"",@"\s*[-–|]\s*(shortcut|kısayol)$","",RegexOptions.IgnoreCase));
 }
 public static int FindId(string name) {
  if(String.IsNullOrWhiteSpace(name))return 0;
  try{
   var req=(HttpWebRequest)WebRequest.Create("https://store.steampowered.com/api/storesearch/?term="+Uri.EscapeDataString(name)+"&l=english&cc=us");
   req.Timeout=10000;req.ReadWriteTimeout=10000;req.UserAgent="OyunlarMenusu/1.0";
   using(var res=req.GetResponse())using(var rd=new StreamReader(res.GetResponseStream())){
    var obj=Data.Json.Deserialize<Dictionary<string,object>>(rd.ReadToEnd());
    object raw;if(!obj.TryGetValue("items",out raw))return 0;
    var items=raw as System.Collections.IEnumerable;if(items==null)return 0;
    foreach(var item in items){
     var d=item as Dictionary<string,object>;if(d==null||!d.ContainsKey("name")||!d.ContainsKey("id"))continue;
     if(Clean(Convert.ToString(d["name"]))==Clean(name)){int id;if(Int32.TryParse(Convert.ToString(d["id"]),out id))return id;}
    }
   }
  }catch{}
  return 0;
 }
 public static bool Exists(Entry game){
  try {using(var im=Image.FromFile(Data.Full(game.Cover))){return im.Width>0&&im.Height>0;}}catch{return false;}
 }
 public static string Local(Entry game){
  string rel=@"Kapaklar\"+Data.Norm(game.Name)+".jpg";
  try{if(File.Exists(Data.Full(rel)))return rel;}catch{}
  return "";
 }
 public static string Fetch(int id){
  if(id<=0)return "";
  string rel=@"Kapaklar\steam-"+id+".jpg",path=Data.Full(rel);
  try{
   Directory.CreateDirectory(Path.GetDirectoryName(path));
   using(var im=Image.FromFile(path)){if(im.Width>0)return rel;}
  }catch{}
  foreach(string image in new[]{"library_600x900.jpg","header.jpg"})try{
   var req=(HttpWebRequest)WebRequest.Create("https://cdn.akamai.steamstatic.com/steam/apps/"+id+"/"+image);
   req.Timeout=10000;req.ReadWriteTimeout=10000;req.UserAgent="OyunlarMenusu/1.0";
   byte[] bytes;
   using(var res=req.GetResponse())using(var input=res.GetResponseStream())using(var buf=new MemoryStream()){
    input.CopyTo(buf);bytes=buf.ToArray();
   }
   using(var buf=new MemoryStream(bytes))using(var im=Image.FromStream(buf)){if(im.Width<1||im.Height<1)continue;}
   File.WriteAllBytes(path,bytes);return rel;
  }catch{}
  return "";
 }
 public static string CopyLocal(string source) {
  using(var original=Image.FromFile(source)){
   string rel=@"Kapaklar\"+Guid.NewGuid().ToString("N")+".jpg";
   Directory.CreateDirectory(Path.Combine(Data.Root,"Kapaklar"));
   using(var bitmap=new Bitmap(original))bitmap.Save(Data.Full(rel),System.Drawing.Imaging.ImageFormat.Jpeg);
   return rel;
  }
 }
}
