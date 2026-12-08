using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace WorldCricket.EditorTests
{
    public sealed class RunningBetweenWicketsTests
    {
        [Test]
        public void CompletedRunSwapsBatterRolesButKeepsPhysicalCreasesFixed()
        {
            GameObject systems = new GameObject("Running Test Systems");
            systems.SetActive(false);
            GameObject strikerObject = new GameObject("Striker");
            GameObject nonStrikerObject = new GameObject("NonStriker");
            GameObject strikerCreaseObject = new GameObject("Striker Crease");
            GameObject nonStrikerCreaseObject = new GameObject("NonStriker Crease");

            Vector3 strikerStart = new Vector3(0f, 0f, -2.5f);
            Vector3 nonStrikerStart = new Vector3(0.5f, 0f, 8f);
            strikerObject.transform.position = strikerStart;
            nonStrikerObject.transform.position = nonStrikerStart;
            strikerCreaseObject.transform.position = strikerStart;
            nonStrikerCreaseObject.transform.position = nonStrikerStart;

            RunningBetweenWickets running = systems.AddComponent<RunningBetweenWickets>();
            var initialStriker = new RunningBetweenWickets.Runner { player = strikerObject.transform };
            var initialNonStriker = new RunningBetweenWickets.Runner { player = nonStrikerObject.transform };
            SetField(running, "striker", initialStriker);
            SetField(running, "nonStriker", initialNonStriker);
            SetField(running, "startingStriker", initialStriker);
            SetField(running, "startingNonStriker", initialNonStriker);
            SetField(running, "strikerCrease", strikerCreaseObject.transform);
            SetField(running, "nonStrikerCrease", nonStrikerCreaseObject.transform);
            systems.SetActive(true);

            Assert.IsTrue(running.CallRun());
            strikerObject.transform.position = nonStrikerStart;
            nonStrikerObject.transform.position = strikerStart;
            InvokeUpdate(running);

            Assert.AreSame(nonStrikerObject.transform, running.CurrentStriker);
            Assert.AreSame(strikerObject.transform, running.CurrentNonStriker);
            Assert.AreEqual(strikerStart, strikerCreaseObject.transform.position);
            Assert.AreEqual(nonStrikerStart, nonStrikerCreaseObject.transform.position);
            Assert.AreEqual(1, running.CompletedRuns);

            running.ResetForNewMatch();
            Assert.AreSame(strikerObject.transform, running.CurrentStriker);
            Assert.AreSame(nonStrikerObject.transform, running.CurrentNonStriker);
            Assert.AreEqual(strikerStart, strikerObject.transform.position);
            Assert.AreEqual(nonStrikerStart, nonStrikerObject.transform.position);

            Object.DestroyImmediate(systems);
            Object.DestroyImmediate(strikerObject);
            Object.DestroyImmediate(nonStrikerObject);
            Object.DestroyImmediate(strikerCreaseObject);
            Object.DestroyImmediate(nonStrikerCreaseObject);
        }

        [Test]
        public void RunnerShortOfCreaseWhenStumpsBreakIsRunOut()
        {
            GameObject systems = new GameObject("Run Out Test Systems");
            systems.SetActive(false);
            GameObject strikerObject = new GameObject("Striker");
            GameObject nonStrikerObject = new GameObject("NonStriker");
            GameObject strikerCreaseObject = new GameObject("Striker Crease");
            GameObject nonStrikerCreaseObject = new GameObject("NonStriker Crease");

            strikerObject.transform.position = new Vector3(0f, 0f, -2.5f);
            nonStrikerObject.transform.position = new Vector3(0f, 0f, 8f);
            strikerCreaseObject.transform.position = strikerObject.transform.position;
            nonStrikerCreaseObject.transform.position = nonStrikerObject.transform.position;

            RunningBetweenWickets running = systems.AddComponent<RunningBetweenWickets>();
            SetField(running, "striker", new RunningBetweenWickets.Runner { player = strikerObject.transform });
            SetField(running, "nonStriker", new RunningBetweenWickets.Runner { player = nonStrikerObject.transform });
            SetField(running, "strikerCrease", strikerCreaseObject.transform);
            SetField(running, "nonStrikerCrease", nonStrikerCreaseObject.transform);
            systems.SetActive(true);

            Transform dismissed = null;
            running.RunOut += runner => dismissed = runner;
            Assert.IsTrue(running.CallRun());
            running.AttemptRunOut(nonStrikerObject.transform, true);

            Assert.AreEqual(RunningState.RunOut, running.State);
            Assert.AreSame(nonStrikerObject.transform, dismissed);

            Object.DestroyImmediate(systems);
            Object.DestroyImmediate(strikerObject);
            Object.DestroyImmediate(nonStrikerObject);
            Object.DestroyImmediate(strikerCreaseObject);
            Object.DestroyImmediate(nonStrikerCreaseObject);
        }

        private static void InvokeUpdate(RunningBetweenWickets running)
        {
            MethodInfo update = typeof(RunningBetweenWickets).GetMethod(
                "Update", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(update, "RunningBetweenWickets.Update was not found.");
            update.Invoke(running, null);
        }

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, "Missing field: " + fieldName);
            field.SetValue(target, value);
        }
    }
}