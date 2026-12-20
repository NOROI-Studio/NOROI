using System.IO;
using UnityEngine;
namespace Noroi {
public interface ISave {Profile Load();void Write(Profile p);}
public sealed class LocalSave : ISave {
 readonly string filename;
 string PathName=>Path.Combine(Application.persistentDataPath,filename);
 public LocalSave(string file="kurohana-solo-v1.json"){filename=file;}
 public Profile Load(){
    foreach(string path in new[]{PathName,PathName+".bak"}){
       if(!File.Exists(path))continue;
       try{var p=JsonUtility.FromJson<Profile>(File.ReadAllText(path));if(p!=null && p.choices?.Length==7)return p;}catch(System.ArgumentException){}
    }
    return new Profile();
 }
 public void Write(Profile p){
    string path=PathName;
    File.WriteAllText(path+".tmp",JsonUtility.ToJson(p,true));
    if(File.Exists(path))File.Replace(path+".tmp",path,path+".bak");else File.Move(path+".tmp",path);
 }
}
}


