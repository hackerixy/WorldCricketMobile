using System;
using System.Collections.Generic;

namespace WorldCricket {
 [Serializable] public class CricketTeam { public string id; public string name; public string shortName; public string flag; public CricketTeam(string i,string n,string s,string f){id=i;name=n;shortName=s;flag=f;} }
 public static class InternationalTeams {
  public static readonly List<CricketTeam> All = new List<CricketTeam>{
   new CricketTeam("IND","India","IND","IN"),new CricketTeam("AUS","Australia","AUS","AU"),new CricketTeam("ENG","England","ENG","GB"),new CricketTeam("PAK","Pakistan","PAK","PK"),new CricketTeam("NZ","New Zealand","NZ","NZ"),new CricketTeam("SA","South Africa","SA","ZA"),new CricketTeam("SL","Sri Lanka","SL","LK"),new CricketTeam("BAN","Bangladesh","BAN","BD"),new CricketTeam("AFG","Afghanistan","AFG","AF"),new CricketTeam("WI","West Indies","WI","WI"),new CricketTeam("IRE","Ireland","IRE","IE"),new CricketTeam("ZIM","Zimbabwe","ZIM","ZW"),new CricketTeam("NED","Netherlands","NED","NL"),new CricketTeam("SCO","Scotland","SCO","GB-SCT"),new CricketTeam("NEP","Nepal","NEP","NP"),new CricketTeam("USA","United States","USA","US"),new CricketTeam("UAE","United Arab Emirates","UAE","AE"),new CricketTeam("OMA","Oman","OMA","OM"),new CricketTeam("NAM","Namibia","NAM","NA"),new CricketTeam("PNG","Papua New Guinea","PNG","PG")
  };
  public static CricketTeam Find(string id)=>All.Find(t=>t.id==id);
 }
}
