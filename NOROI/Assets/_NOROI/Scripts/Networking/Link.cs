using System;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Threading;
using System.Text;
using System.Collections.Concurrent;
namespace Noroi {
public sealed class Link : IDisposable {
 readonly TcpClient client;
 readonly NetworkStream stream;
 readonly ConcurrentQueue<string> inbox=new ConcurrentQueue<string>();
 readonly ConcurrentQueue<byte[]> outbox=new ConcurrentQueue<byte[]>();
 readonly AutoResetEvent wake=new AutoResetEvent(false);
 int closed;
 public bool Alive=>closed==0;
 public Link(TcpClient c){
    client=c;c.NoDelay=true;c.ReceiveTimeout=15000;c.SendTimeout=3000;stream=c.GetStream();
    new Thread(Read){IsBackground=true}.Start();
    new Thread(Write){IsBackground=true}.Start();
 }
 public void Send(string json){
    if(!Alive)return;
    if(outbox.Count>48){Dispose();return;}
    outbox.Enqueue(Encoding.UTF8.GetBytes(json));wake.Set();
 }
 public bool Take(out string msg)=>inbox.TryDequeue(out msg);
 void Fill(byte[] data){
    int i=0;
    while(i<data.Length){int n=stream.Read(data,i,data.Length-i);if(n==0)throw new EndOfStreamException();i+=n;}
 }
 void Read(){
    try{
       var head=new byte[4];
       while(Alive){
          Fill(head);int size=BitConverter.ToInt32(head,0);
          if(size<=0||size>32768||inbox.Count>=96)break;
          var packet=new byte[size];Fill(packet);inbox.Enqueue(Encoding.UTF8.GetString(packet));
       }
    }catch(IOException){}catch(ObjectDisposedException){}finally{Dispose();}
 }
 void Write(){
    try{
      while(Alive){
        wake.WaitOne(500);
        while(outbox.TryDequeue(out byte[] packet)){
          stream.Write(BitConverter.GetBytes(packet.Length),0,4);stream.Write(packet,0,packet.Length);
        }
      }
    }catch(IOException){}catch(ObjectDisposedException){}finally{Dispose();}
 }
 public void Dispose(){if(Interlocked.Exchange(ref closed,1)==0){client.Close();wake.Set();}}
}
}
