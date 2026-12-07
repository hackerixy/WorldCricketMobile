using UnityEngine;
namespace WorldCricket {
 public enum CricketFormat { T20, ODI, Test }
 [System.Serializable] public class MatchSettings {
  public CricketFormat format=CricketFormat.T20;
  public string homeTeam="IND";
  public string awayTeam="AUS";
  public int overs=20;
  public int maxWickets=10;
  public bool nightMatch;
  public void ApplyFormat(){overs=format==CricketFormat.T20?20:format==CricketFormat.ODI?50:90;}
 }
}
