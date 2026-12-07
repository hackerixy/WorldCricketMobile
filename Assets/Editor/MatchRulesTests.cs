using NUnit.Framework;
using UnityEngine;
namespace WorldCricket.EditorTests {
 public class MatchRulesTests {
  [Test] public void InningsCountsRunsAndLegalBalls(){var go=new GameObject();var m=go.AddComponent<CricketMatch>();m.StartInnings();m.RecordDelivery(4);m.RecordDelivery(1);Assert.AreEqual(5,m.Runs);Assert.AreEqual(2,m.Balls);Assert.AreEqual("0.2",m.OversText);Object.DestroyImmediate(go);}
  [Test] public void InningsEndsAtOverLimit(){var go=new GameObject();var m=go.AddComponent<CricketMatch>();m.oversLimit=1;m.StartInnings();for(int i=0;i<6;i++)m.RecordDelivery(0);Assert.AreEqual(InningsState.Completed,m.State);Object.DestroyImmediate(go);}
 }
}
