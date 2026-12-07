using System;
using UnityEngine;
namespace WorldCricket {
 [Serializable] public class PlayerProfile {
  public string playerId; public string displayName; public int batting=50; public int bowling=50; public int fielding=50; public int stamina=100;
  public PlayerProfile(string id,string name,int bat,int bowl,int field){playerId=id;displayName=name;batting=Mathf.Clamp(bat,1,100);bowling=Mathf.Clamp(bowl,1,100);fielding=Mathf.Clamp(field,1,100);}
 }
}
