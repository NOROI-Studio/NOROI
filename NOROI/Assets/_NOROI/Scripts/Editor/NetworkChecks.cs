using System;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;
namespace Noroi {
public static class NetworkChecks {
 public static void Run(){
    using var host=new Session(new Profile(),true);
    using var client=new Session(new Profile{name="Diego",role=2},false,new TcpClient("127.0.0.1",27470));
    void WaitFor(Func<bool> test){
       for(int i=0;i<200;i++){
          Thread.Sleep(10);host.Receive();host.Broadcast(new InputFrame());client.Receive();
          if(test())return;
       }
       throw new Exception("Estado de rede divergente");
    }
    WaitFor(()=>client.Me!=null && client.Me.profile.name=="Diego" && client.Me.id==1);
    client.Broadcast(new InputFrame{use=true,z=1});
    WaitFor(()=>host.frames[1].use && host.frames[1].z==1);
    var a=host.world.party[1];a.x=0;a.z=2;Kurohana.Use(host.world,a);
    a.x=-10;a.z=10;Kurohana.Use(host.world,a);
    WaitFor(()=>client.world.items==1);
    host.world.StartFight();
    new Battle(host.world).Damage(a,20,false);
    WaitFor(()=>client.world.enemies.Length==3 && client.Me.hp==80);
    Debug.Log("NOROI TCP: avatar, entrada, item, confronto e dano confirmados.");
 }
}
}
