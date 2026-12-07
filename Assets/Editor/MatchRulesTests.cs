using NUnit.Framework;
using UnityEngine;
namespace WorldCricket.EditorTests {
 public class MatchRulesTests {
  [Test] public void InningsCountsRunsAndLegalBalls(){var go=new GameObject();var m=go.AddComponent<CricketMatch>();m.StartInnings();m.RecordDelivery(4);m.RecordDelivery(1);Assert.AreEqual(5,m.Runs);Assert.AreEqual(2,m.Balls);Assert.AreEqual("0.2",m.OversText);Object.DestroyImmediate(go);}
  [Test] public void InningsEndsAtOverLimit(){var go=new GameObject();var m=go.AddComponent<CricketMatch>();m.oversLimit=1;m.StartInnings();for(int i=0;i<6;i++)m.RecordDelivery(0);Assert.AreEqual(InningsState.Completed,m.State);Object.DestroyImmediate(go);}

  [Test] public void LimitedOversChaseCompletesMatchAtTarget() {
   MatchRulesProfile rules; PitchProfile pitch; GameObject go;
   var m=CreateManager(out go,out rules,out pitch,MatchFormat.T20,1,1);
   m.InitializeMatch(); m.SetTossDecision(0,true); m.StartFirstInnings();
   for(int i=0;i<6;i++){m.BeginDelivery();m.ResolveDelivery(new DeliveryResult{batRuns=i==0?5:0,kind=DeliveryKind.Legal});}
   Assert.AreEqual(MatchState.InningsComplete,m.State);
   m.StartNextInnings(); m.StartFirstInnings();
   Assert.AreEqual(6,m.Target);
   m.BeginDelivery(); m.ResolveDelivery(new DeliveryResult{batRuns=6,kind=DeliveryKind.Legal});
   Assert.AreEqual(MatchState.MatchComplete,m.State);
   Assert.AreEqual(1,m.ResultCode);
   Object.DestroyImmediate(go); Object.DestroyImmediate(rules); Object.DestroyImmediate(pitch);
  }
  [Test] public void NoBallDoesNotConsumeBallOrAwardCaughtDismissal() {
   MatchRulesProfile rules; PitchProfile pitch; GameObject go;
   var m=CreateManager(out go,out rules,out pitch,MatchFormat.T20,1,20);
   m.InitializeMatch(); m.SetTossDecision(0,true); m.StartFirstInnings(); m.BeginDelivery();
   m.ResolveDelivery(new DeliveryResult{kind=DeliveryKind.NoBall,wicket=WicketKind.Caught});
   Assert.AreEqual(1,m.Runs); Assert.AreEqual(0,m.Wickets);
   Assert.AreEqual(0,m.LegalBalls); Assert.AreEqual(1,m.TotalNoBalls);
   Object.DestroyImmediate(go); Object.DestroyImmediate(rules); Object.DestroyImmediate(pitch);
  }
  [Test] public void TestFollowOnKeepsSecondTeamBattingInThirdInnings() {
   MatchRulesProfile rules; PitchProfile pitch; GameObject go;
   var m=CreateManager(out go,out rules,out pitch,MatchFormat.Test,2,1);
   rules.followOnLeadRuns=200;
   m.InitializeMatch(); m.SetTossDecision(0,true); m.StartFirstInnings();
   for(int i=0;i<6;i++){m.BeginDelivery();m.ResolveDelivery(new DeliveryResult{batRuns=i==0?220:0,kind=DeliveryKind.Legal});}
   m.StartNextInnings(); m.StartFirstInnings();
   for(int i=0;i<6;i++){m.BeginDelivery();m.ResolveDelivery(new DeliveryResult{batRuns=i==0?10:0,kind=DeliveryKind.Legal});}
   Assert.IsTrue(m.CanEnforceFollowOn()); Assert.IsTrue(m.EnforceFollowOn());
   m.StartNextInnings(); m.StartFirstInnings();
   Assert.AreEqual(1,m.BattingTeamIndex);
   Assert.AreEqual(0,m.Target);
   Object.DestroyImmediate(go); Object.DestroyImmediate(rules); Object.DestroyImmediate(pitch);
  }

  private static MatchManager CreateManager(out GameObject go, out MatchRulesProfile rules,
   out PitchProfile pitch, MatchFormat format, int inningsPerTeam, int oversPerInnings) {
   rules=ScriptableObject.CreateInstance<MatchRulesProfile>();
   rules.format=format; rules.inningsPerTeam=inningsPerTeam;
   rules.oversPerInnings=oversPerInnings; rules.wicketsPerInnings=10;
   pitch=ScriptableObject.CreateInstance<PitchProfile>();
   go=new GameObject("MatchManager Test");
   UnityEngine.TestTools.LogAssert.Expect(LogType.Error,
    "MatchManager: assign MatchRulesProfile and PitchProfile.");
   var manager=go.AddComponent<MatchManager>();
   var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
   typeof(MatchManager).GetField("rules",flags).SetValue(manager,rules);
   typeof(MatchManager).GetField("pitch",flags).SetValue(manager,pitch);
   manager.enabled=true;
   return manager;
  }
 }
}
