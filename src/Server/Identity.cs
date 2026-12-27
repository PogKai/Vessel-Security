using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Server.Client;

public sealed partial class VesselSecurityPlugin
{
    byte[] identityKey;
    void LoadIdentityKey()
    {
        var file=Path.Combine(Path.GetDirectoryName(path),"identity.key");
        identityKey=null;
        if(!File.Exists(file))
        {
            if(parked.Values.Any(e=>e.Identity))
            {
                Console.WriteLine("Vessel Security ERROR: restore Universe/RVS/identity.key. Automatic ownership disabled. Existing locks remain protected.");
                return;
            }
            var key=RandomNumberGenerator.GetBytes(32);
            File.WriteAllBytes(file+".tmp",key);
            File.Move(file+".tmp",file);
        }
        var bytes=File.ReadAllBytes(file);
        if(bytes.Length==32)identityKey=bytes;
        else Console.WriteLine("Vessel Security ERROR: invalid identity.key. Restore it before using automatic ownership.");
    }

    Proof IdentityProof(ClientStructure c,Guid id)
    {
        var name=c.PlayerName;
        var device=c.UniqueIdentifier;
        if(identityKey==null || !c.Authenticated || id==Guid.Empty ||
           string.IsNullOrWhiteSpace(name) || name.Length>128 || name.Any(char.IsControl) ||
           string.IsNullOrWhiteSpace(device) || device.Length>256 || device.Any(char.IsControl) ||
           device!=device.Trim() || device.All(x=>x=='0' || x=='-') ||
           device.Equals("unknown",StringComparison.OrdinalIgnoreCase) ||
           device.Equals("n/a",StringComparison.OrdinalIgnoreCase) ||
           device.Equals("unsupported",StringComparison.OrdinalIgnoreCase)) return null;
        var input=Encoding.UTF8.GetBytes($"RVS owner v1\0{id:N}\0{name}\0{device}");
        return Derive(Convert.ToHexString(HMACSHA256.HashData(identityKey,input))) with {Name=name};
    }

    void UpgradeOwner(ClientStructure c,Guid id,Proof legacy)
    {
        var old=parked[id];
        if(old.Identity || !IsOwner(id,legacy?.Hash))return;
        var owner=IdentityProof(c,id);
        if(owner==null)return;
        var pin=ReadPin(id,old,legacy);
        if(old.SealedPin!=null && pin=="")return;
        Save(id,pin=="" ? old with {Owner=owner.Hash,Identity=true,Source=null,Details=SealDetails(id,c.PlayerName,"")} : CreateEntry(id,owner,pin));
    }
}
