using System;
using UnityEngine;

namespace WorldCricket
{
    public enum RunningState { Idle, Running, Completed, RunOut }

    /// <summary>Coordinates one run between two crease anchors; umpire/run-out resolution remains explicit.</summary>
    public sealed class RunningBetweenWickets : MonoBehaviour
    {
        [Serializable]
        public sealed class Runner
        {
            public Transform player;
            [Min(0.5f)] public float speed = 5.5f;
            [Min(0f)] public float acceleration = 10f;
        }

        [SerializeField] private Runner striker = new Runner();
        [SerializeField] private Runner nonStriker = new Runner();
        [SerializeField] private Transform strikerCrease;
        [SerializeField] private Transform nonStrikerCrease;
        [SerializeField, Min(0.1f)] private float creaseRadius = 0.35f;

        public event Action<int> RunsCompleted;
        public event Action<Transform> RunOut;
        public RunningState State { get; private set; }
        public int CompletedRuns { get; private set; }

        private Vector3 strikerTarget;
        private Vector3 nonStrikerTarget;
        private bool running;

        public bool CallRun()
        {
            if (running || striker.player == null || nonStriker.player == null ||
                strikerCrease == null || nonStrikerCrease == null) return false;

            strikerTarget = nonStrikerCrease.position;
            nonStrikerTarget = strikerCrease.position;
            running = true;
            State = RunningState.Running;
            return true;
        }

        private void Update()
        {
            if (!running) return;
            MoveRunner(striker, strikerTarget);
            MoveRunner(nonStriker, nonStrikerTarget);

            bool strikerSafe = Vector3.Distance(striker.player.position, strikerTarget) <= creaseRadius;
            bool nonStrikerSafe = Vector3.Distance(nonStriker.player.position, nonStrikerTarget) <= creaseRadius;
            if (strikerSafe && nonStrikerSafe)
            {
                running = false;
                CompletedRuns++;
                State = RunningState.Completed;
                RunsCompleted?.Invoke(CompletedRuns);
                SwapEnds();
            }
        }

        public void AttemptRunOut(Transform runner, bool stumpsBroken)
        {
            if (!running || runner == null || !stumpsBroken) return;
            Transform target = runner == striker.player ? strikerTargetTransform() :
                runner == nonStriker.player ? nonStrikerTargetTransform() : null;
            if (target == null || Vector3.Distance(runner.position, target.position) > creaseRadius)
            {
                running = false;
                State = RunningState.RunOut;
                RunOut?.Invoke(runner);
            }
        }

        private Transform strikerTargetTransform() { return nonStrikerCrease; }
        private Transform nonStrikerTargetTransform() { return strikerCrease; }

        private static void MoveRunner(Runner runner, Vector3 target)
        {
            Vector3 next = Vector3.MoveTowards(runner.player.position, target, runner.speed * Time.deltaTime);
            runner.player.position = next;
        }

        private void SwapEnds()
        {
            Transform temp = strikerCrease;
            strikerCrease = nonStrikerCrease;
            nonStrikerCrease = temp;
            Runner runner = striker;
            striker = nonStriker;
            nonStriker = runner;
        }

        public void ResetRunning()
        {
            running = false;
            State = RunningState.Idle;
        }
    }
}