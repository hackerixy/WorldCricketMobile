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
            public CricketPlayerAnimator animator;
            [Min(0.5f)] public float speed = 5.5f;
            [HideInInspector] public Vector3 velocity;
            [Min(0f)] public float acceleration = 10f;
        }

        [SerializeField] private Runner striker = new Runner();
        [SerializeField] private Runner nonStriker = new Runner();
        [SerializeField] private Transform strikerCrease;
        [SerializeField] private Transform nonStrikerCrease;
        [SerializeField, Min(0.1f)] private float creaseRadius = 0.35f;

        public event Action<int> RunsCompleted;
        public event Action RunCompleted;
        public event Action<Transform> RunOut;
        public RunningState State { get; private set; }
        public Transform CurrentStriker { get { return striker.player; } }
        public Transform CurrentNonStriker { get { return nonStriker.player; } }
        public int CompletedRuns { get; private set; }
        public int RunsOnCurrentDelivery { get; private set; }

        public void BeginDelivery()
        {
            ResetRunning();
            RunsOnCurrentDelivery = 0;
        }

        private Vector3 strikerTarget;
        private Vector3 nonStrikerTarget;
        private bool running;
        private Runner startingStriker;
        private Runner startingNonStriker;

        private void Awake()
        {
            startingStriker = striker;
            startingNonStriker = nonStriker;
        }

        public void ResetForNewMatch()
        {
            striker = startingStriker;
            nonStriker = startingNonStriker;
            if (striker.player != null && strikerCrease != null)
                striker.player.position = strikerCrease.position;
            if (nonStriker.player != null && nonStrikerCrease != null)
                nonStriker.player.position = nonStrikerCrease.position;
            FacePlayersAtCreases();
            CompletedRuns = 0;
            RunsOnCurrentDelivery = 0;
            ResetRunning();
        }

        public void ResetPositionsToCreases()
        {
            if (striker.player != null && strikerCrease != null)
                striker.player.position = strikerCrease.position;
            if (nonStriker.player != null && nonStrikerCrease != null)
                nonStriker.player.position = nonStrikerCrease.position;
            FacePlayersAtCreases();
            ResetRunning();
        }

        public bool CallRun()
        {
            if (running || striker.player == null || nonStriker.player == null ||
                strikerCrease == null || nonStrikerCrease == null) return false;

            strikerTarget = nonStrikerCrease.position;
            nonStrikerTarget = strikerCrease.position;
            striker.velocity = Vector3.zero;
            nonStriker.velocity = Vector3.zero;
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
                RunsOnCurrentDelivery++;
                striker.velocity = Vector3.zero;
                nonStriker.velocity = Vector3.zero;
                if (striker.animator != null) striker.animator.SetMovementSpeed(0f);
                if (nonStriker.animator != null) nonStriker.animator.SetMovementSpeed(0f);
                State = RunningState.Completed;
                SwapEnds();
                FacePlayersAtCreases();
                RunsCompleted?.Invoke(RunsOnCurrentDelivery);
                RunCompleted?.Invoke();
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
                striker.velocity = Vector3.zero;
                nonStriker.velocity = Vector3.zero;
                if (striker.animator != null) striker.animator.SetMovementSpeed(0f);
                if (nonStriker.animator != null) nonStriker.animator.SetMovementSpeed(0f);
                State = RunningState.RunOut;
                RunOut?.Invoke(runner);
            }
        }

        private Transform strikerTargetTransform() { return nonStrikerCrease; }
        private Transform nonStrikerTargetTransform() { return strikerCrease; }

        private static void MoveRunner(Runner runner, Vector3 target)
        {
            Vector3 offset = target - runner.player.position;
            Vector3 desiredVelocity = offset.sqrMagnitude < 0.0001f ? Vector3.zero :
                offset.normalized * runner.speed;
            runner.velocity = Vector3.MoveTowards(
                runner.velocity, desiredVelocity, runner.acceleration * Time.deltaTime);
            float step = runner.velocity.magnitude * Time.deltaTime;
            if (offset.sqrMagnitude > 0.001f)
                runner.player.rotation = Quaternion.LookRotation(offset.normalized, Vector3.up);
            if (offset.magnitude <= step)
            {
                runner.player.position = target;
                runner.velocity = Vector3.zero;
            }
            else
            {
                runner.player.position += runner.velocity * Time.deltaTime;
            }
            if (runner.animator != null) runner.animator.SetMovementSpeed(runner.velocity.magnitude);
        }

        private void FacePlayersAtCreases()
        {
            if (striker.player != null)
                striker.player.rotation = Quaternion.LookRotation(Vector3.forward, Vector3.up);
            if (nonStriker.player != null)
                nonStriker.player.rotation = Quaternion.LookRotation(Vector3.back, Vector3.up);
        }

        private void SwapEnds()
        {
            Runner runner = striker;
            striker = nonStriker;
            nonStriker = runner;
        }

        public void ResetRunning()
        {
            if (running)
            {
                if (striker.player != null && strikerCrease != null)
                    striker.player.position = strikerCrease.position;
                if (nonStriker.player != null && nonStrikerCrease != null)
                    nonStriker.player.position = nonStrikerCrease.position;
                FacePlayersAtCreases();
            }
            running = false;
            striker.velocity = Vector3.zero;
            nonStriker.velocity = Vector3.zero;
            if (striker.animator != null) striker.animator.SetMovementSpeed(0f);
            if (nonStriker.animator != null) nonStriker.animator.SetMovementSpeed(0f);
            State = RunningState.Idle;
        }
    }
}