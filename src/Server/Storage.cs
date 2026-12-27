using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Server.System;

public sealed partial class VesselSecurityPlugin
{
    readonly Dictionary<Guid,DateTime> removals=new();
    readonly HashSet<Guid> observed=new();
    DateTime nextScan;

    static Dictionary<Guid,Entry> ReadLocks(string file)
    {
        var records=JsonSerializer.Deserialize<Dictionary<Guid,Entry>>(File.ReadAllBytes(file));
        if(records==null || records.Any(pair=>pair.Key==Guid.Empty ||
            pair.Value is not {Salt.Length:16,Hash.Length:32} ||
            pair.Value.Owner is {Length:not 32} || pair.Value.SealedPin is {Length:not 32} ||
            (pair.Value.Identity && pair.Value.Owner==null) || pair.Value.Screen is {Length:not 48} || pair.Value.Source==Guid.Empty ||
            pair.Value.Pilots?.Any(x=>string.IsNullOrWhiteSpace(x.Key) || x.Value?.Length!=32)==true))
            throw new InvalidDataException("Invalid vessel protection database.");
        return records;
    }

    static void WriteAtomic(string file,byte[] bytes)
    {
        using(var stream=new FileStream(file+".tmp",FileMode.Create,FileAccess.Write,FileShare.None))
        {
            stream.Write(bytes);
            stream.Flush(true);
        }
        File.Move(file+".tmp",file,true);
    }

    void LoadLocks()
    {
        removals.Clear();
        observed.Clear();
        spawn.Clear();
        hot.Clear();
        nextScan=default;
        if(!File.Exists(path) && !File.Exists(path+".bak"))
        {
            if(File.Exists(path+".previous"))
                throw new InvalidDataException("Both current lock database copies are missing.");
            parked=new();
            return;
        }
        try{parked=ReadLocks(path);}
        catch(Exception e) when(e is IOException or InvalidDataException or JsonException)
        {
            parked=ReadLocks(path+".bak");
            if(File.Exists(path))File.Copy(path,path+".corrupt-"+DateTime.UtcNow.Ticks);
            WriteAtomic(path,JsonSerializer.SerializeToUtf8Bytes(parked));
            Console.WriteLine("Vessel Security restored locks from the last validated snapshot.");
        }
        WriteAtomic(path+".bak",JsonSerializer.SerializeToUtf8Bytes(parked));
    }

    void Persist(Dictionary<Guid,Entry> copy)
    {
        var bytes=JsonSerializer.SerializeToUtf8Bytes(copy);
        if(File.Exists(path))File.Copy(path,path+".previous",true);
        WriteAtomic(path,bytes);
        parked=copy;
        try{WriteAtomic(path+".bak",bytes);}
        catch(Exception e) when(e is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine("Vessel Security ERROR: snapshot update failed. Back up the active database before restarting.");
        }
    }

    void ReleaseGuard(Guid id)
    {
        var holder=LockSystem.LockQuery.GetLock(LmpCommon.Locks.LockType.Control,"",id,"");
        if(holder?.PlayerName!=Guard(id) || !LockSystem.ReleaseLock(holder))return;
        var release=Server.Context.ServerContext.ServerMessageFactory.CreateNewMessageData<LmpCommon.Message.Data.Lock.LockReleaseMsgData>();
        release.Lock=holder;
        release.LockResult=true;
        Server.Server.MessageQueuer.SendToAllClients<LmpCommon.Message.Server.LockSrvMsg>(release);
    }

    void Sweep(DateTime now)
    {
        if(now<nextScan)return;
        nextScan=now.AddSeconds(3);
        foreach(var pair in spawn.ToArray())if(now>=pair.Value.Until)spawn.Remove(pair.Key);
        List<Guid> expired=null;
        foreach(var id in parked.Keys)
        {
            if(VesselStoreSystem.VesselExists(id))
            {
                observed.Add(id);
                removals.Remove(id);
                continue;
            }
            if(!observed.Contains(id) && !removals.ContainsKey(id))continue;
            if(drivers.ContainsKey(id) || File.Exists(Path.Combine(Server.Context.ServerContext.UniverseDirectory,"Vessels",id+".txt")))continue;
            if(!removals.TryGetValue(id,out var after)){removals[id]=now.AddMinutes(2);continue;}
            if(now<after)continue;
            (expired??=new()).Add(id);
        }
        if(expired==null)return;
        var copy=new Dictionary<Guid,Entry>(parked);
        foreach(var id in expired)copy.Remove(id);
        Persist(copy);
        foreach(var id in expired)
        {
            InvalidateAccess(id,null);
            ReleaseGuard(id);
            Console.WriteLine("Vessel Security retired removed vessel "+id);
        }
    }

    readonly byte[] sessionKey=RandomNumberGenerator.GetBytes(32);
    readonly Dictionary<Guid,(Entry Record,byte[] Tag)> hot=new();

    byte[] Tag(Guid id,string pin)=>HMACSHA256.HashData(sessionKey,Encoding.ASCII.GetBytes(id.ToString("N")+pin));
    void Remember(Guid id,string pin)=>hot[id]=(parked[id],Tag(id,pin));

    byte[] Screen(byte[] salt,string pin)
    {
        var key=HMACSHA256.HashData(identityKey,Encoding.ASCII.GetBytes("RVS reject v1|"+Convert.ToBase64String(salt)));
        var bytes=new byte[48];
        HMACSHA256.HashData(key,Array.Empty<byte>()).AsSpan(0,16).CopyTo(bytes);
        HMACSHA256.HashData(key,Encoding.ASCII.GetBytes(pin)).CopyTo(bytes,16);
        return bytes;
    }

    bool CheckPin(Guid id,Entry entry,string pin)
    {
        if(hot.TryGetValue(id,out var cached) && ReferenceEquals(cached.Record,entry))
            return CryptographicOperations.FixedTimeEquals(cached.Tag,Tag(id,pin));
        // The keyed prefilter only rejects. A cold grant still requires the stored PIN verifier.
        if(entry.Screen!=null && identityKey!=null)
        {
            var probe=Screen(entry.Salt,pin);
            if(CryptographicOperations.FixedTimeEquals(probe.AsSpan(0,16),entry.Screen.AsSpan(0,16)) &&
               !CryptographicOperations.FixedTimeEquals(probe.AsSpan(16),entry.Screen.AsSpan(16)))return false;
        }
        if(!Matches(entry,pin))return false;
        Remember(id,pin);
        return true;
    }
}
