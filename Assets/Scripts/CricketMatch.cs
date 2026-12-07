using UnityEngine;
namespace WorldCricket {
 public enum InningsState { Ready, Bowling, Completed }
 public class CricketMatch : MonoBehaviour {
  public int oversLimit = 2;
  public int Runs { get; private set; }
  public int Wickets { get; private set; }
  public int Balls { get; private set; }
  public InningsState State { get; private set; } = InningsState.Ready;
  public string OversText => $"{Balls / 6}.{Balls % 6}";
  public void StartInnings() { Runs = Wickets = Balls = 0; State = InningsState.Bowling; }
  public void RecordDelivery(int runs, bool wicket = false, bool legal = true) {
   if (State != InningsState.Bowling) return;
   Runs += Mathf.Max(0, runs); if (wicket) Wickets++; if (legal) Balls++;
   if (Wickets >= 10 || Balls >= oversLimit * 6) State = InningsState.Completed;
  }
 }
}
