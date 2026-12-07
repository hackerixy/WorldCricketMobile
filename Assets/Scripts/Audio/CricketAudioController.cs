using UnityEngine;

namespace WorldCricket
{
    /// <summary>Event-driven cricket SFX and crowd ambience. Audio clips are assigned in the Inspector.</summary>
    public sealed class CricketAudioController : MonoBehaviour
    {
        [SerializeField] private CricketBallController ball;
        [SerializeField] private AudioSource effectsSource;
        [SerializeField] private AudioSource crowdSource;
        [SerializeField] private AudioClip releaseClip;
        [SerializeField] private AudioClip bounceClip;
        [SerializeField] private AudioClip batImpactClip;
        [SerializeField] private AudioClip catchClip;
        [SerializeField] private AudioClip crowdLoop;
        [SerializeField] private AudioClip boundaryClip;
        [SerializeField] private AudioClip wicketClip;
        [SerializeField, Range(0f, 1f)] private float effectsVolume = 0.9f;
        [SerializeField, Range(0f, 1f)] private float crowdVolume = 0.25f;

        private void Awake()
        {
            if (effectsSource == null) effectsSource = GetComponent<AudioSource>();
            if (releaseClip == null) releaseClip = Resources.Load<AudioClip>("CricketAudio/ball_bounce");
            if (bounceClip == null) bounceClip = Resources.Load<AudioClip>("CricketAudio/ball_bounce");
            if (batImpactClip == null) batImpactClip = Resources.Load<AudioClip>("CricketAudio/bat_hit");
            if (catchClip == null) catchClip = Resources.Load<AudioClip>("CricketAudio/crowd_applause");
            if (crowdLoop == null) crowdLoop = Resources.Load<AudioClip>("CricketAudio/crowd_loop");
            if (boundaryClip == null) boundaryClip = Resources.Load<AudioClip>("CricketAudio/crowd_cheer");
            if (wicketClip == null) wicketClip = Resources.Load<AudioClip>("CricketAudio/crowd_applause");
            if (crowdSource != null && crowdLoop != null)
            {
                crowdSource.clip = crowdLoop;
                crowdSource.loop = true;
                crowdSource.volume = crowdVolume;
                crowdSource.Play();
            }
        }

        private void OnEnable()
        {
            if (ball == null) return;
            ball.BallLaunched += OnBallLaunched;
            ball.PitchBounce += OnPitchBounce;
            ball.BatImpact += OnBatImpact;
        }

        private void OnDisable()
        {
            if (ball == null) return;
            ball.BallLaunched -= OnBallLaunched;
            ball.PitchBounce -= OnPitchBounce;
            ball.BatImpact -= OnBatImpact;
        }

        public void PlayCatch()
        {
            Play(catchClip);
        }

        public void PlayBoundary()
        {
            Play(boundaryClip);
        }

        public void PlayWicket()
        {
            Play(wicketClip);
        }

        private void OnBallLaunched(Vector3 position) { Play(releaseClip); }
        private void OnPitchBounce(Vector3 position) { Play(bounceClip); }
        private void OnBatImpact(Vector3 position) { Play(batImpactClip); }

        private void Play(AudioClip clip)
        {
            if (effectsSource != null && clip != null)
                effectsSource.PlayOneShot(clip, effectsVolume);
        }
    }
}