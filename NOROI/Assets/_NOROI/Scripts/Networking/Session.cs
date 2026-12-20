using System;
using System.Net;
using System.Net.Sockets;
using UnityEngine;
namespace Noroi {
[Serializable] public class Request {public Profile avatar; public InputFrame input;}
[Serializable] public class Snapshot {public int id,mask; public World world;}
public sealed class Session : IDisposable {
 TcpListener listener;
 readonly Link[] links=new Link[4];
 public World world=new World();
 public readonly InputFrame[] frames=new InputFrame[4];
 public int id;
 public bool remote;
 public Actor Me=>id<0?null:world.party[id];
 public Session(Profile p,bool host,TcpClient socket=null){
    for(int i=0;i<4;i++)frames[i]=new InputFrame();
    if(socket!=null){
       remote=true;id=-1;links[0]=new Link(socket);
       links[0].Send(JsonUtility.ToJson(new Request{avatar=p}));return;
    }
    if(host){listener=new TcpListener(IPAddress.Any,27470);listener.Start(4);}
    world.Restore(p);Join(0,p);
 }
 void Join(int slot,Profile p){
    world.party[slot]=new Actor{id=slot,profile=p,x=slot,y=1,z=world.stage==Stage.Confronto?35:-2,nextCall=14+slot*3};
 }
 public void Receive(){
    if(remote){
       if(!links[0].Alive)throw new Exception("Sessão encerrada");
       while(links[0].Take(out var json)){
         var s=JsonUtility.FromJson<Snapshot>(json);
         if(s.id<1||s.id>3||s.world.party.Length!=4)throw new Exception("Sessão incompatível");
         world=s.world;id=s.id;
         for(int j=0;j<4;j++)if((s.mask&(1<<j))==0)world.party[j]=null;
       }
       return;
    }
    if(listener!=null && listener.Pending()){
       var socket=listener.AcceptTcpClient();int free=Array.FindIndex(links,1,l=>l==null);
       if(free<0)socket.Close();else links[free]=new Link(socket);
    }
    for(int i=1;i<4;i++){
       var l=links[i];if(l==null)continue;
       try{
         while(l.Take(out var data)){
           var req=JsonUtility.FromJson<Request>(data);
           if(world.party[i]==null){
             var p=req.avatar;
             if(string.IsNullOrWhiteSpace(p.name)||p.name.Length>18||p.role<0||p.role>2)throw new FormatException();
             Join(i,new Profile{name=p.name,role=p.role,face=p.face&1,hair=p.hair&1,dye=p.dye&1,skin=p.skin&1,height=Mathf.Clamp(p.height,0,2),body=Mathf.Clamp(p.body,0,2)});
           }else if(req.input!=null){
             var f=req.input;
             if(!(Mathf.Abs(f.x)<=1 && Mathf.Abs(f.z)<=1 && Mathf.Abs(f.yaw)<1000000))throw new FormatException();
             var prev=frames[i];
             f.use|=prev.use;f.attack|=prev.attack;f.heavy|=prev.heavy;f.roll|=prev.roll;f.skill|=prev.skill;f.shift|=prev.shift;f.potion|=prev.potion;
             frames[i]=f;
           }
         }
       }catch(Exception){l.Dispose();}
       if(!l.Alive){links[i]=null;world.party[i]=null;frames[i]=new InputFrame();}
    }
 }
 public void Broadcast(InputFrame local){
    if(remote){links[0].Send(JsonUtility.ToJson(new Request{input=local}));local.Clear();return;}
    int mask=1;
    for(int i=1;i<4;i++)if(links[i]!=null && world.party[i]!=null)mask|=1<<i;
    if(mask==1)return;
    var copy=new World{wounds=world.wounds,casts=world.casts,bursts=world.bursts,spell=world.spell,alerted=world.alerted,hunted=world.hunted,trapped=world.trapped,shrines=world.shrines,channel=world.channel,party=(Actor[])world.party.Clone(),stage=world.stage,enemies=world.enemies,timer=world.timer,items=world.items,lamps=world.lamps,floors=world.floors};
    for(int i=1;i<4;i++)if((mask&(1<<i))!=0)links[i].Send(JsonUtility.ToJson(new Snapshot{id=i,mask=mask,world=copy}));
 }
 public void Dispose(){listener?.Stop();foreach(var link in links)link?.Dispose();}
}
}

