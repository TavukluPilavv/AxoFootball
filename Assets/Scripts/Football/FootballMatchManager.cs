using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace AxoFootball
{
    public class FootballMatchManager : MonoBehaviour
    {
        [Header("Score and clock UI")]
        [SerializeField] private Text homeScoreText;
        [SerializeField] private Text awayScoreText;
        [SerializeField] private Text matchClockText;
        [SerializeField] private Text matchStatusText;
        [SerializeField] private float matchLengthSeconds = 300f;
        [SerializeField, Min(0f)] private float halfTimePauseSeconds = 8f;

        [Header("Match audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip goalAudio;
        [SerializeField] private AudioClip whistleAudio;

        [Header("Kickoff reset")]
        [SerializeField] private FootballBall ball;
        [SerializeField] private Transform ballKickoffPosition;
        [SerializeField] private Transform[] homeKickoffPositions;
        [SerializeField] private Transform[] awayKickoffPositions;
        [SerializeField] private Rigidbody[] homePlayers;
        [SerializeField] private Rigidbody[] awayPlayers;
        [SerializeField] private float restartDelay = 2.5f;

        private int homeScore;
        private int awayScore;
        private float timeRemaining;
        private bool matchRunning;
        private bool goalSequenceRunning;
        private bool halfTimeTriggered;
        private bool halfTimePause;
        private bool matchFinished;

        public int HomeScore => homeScore;
        public int AwayScore => awayScore;
        public float TimeRemaining => timeRemaining;
        public bool IsMatchRunning => matchRunning;

        public void ConfigurePresentation(Text homeScore, Text awayScore, Text clock, Text status)
        {
            homeScoreText = homeScore;
            awayScoreText = awayScore;
            matchClockText = clock;
            matchStatusText = status;
            UpdateUI();
        }

        private void Start()
        {
            timeRemaining = Mathf.Max(1f, matchLengthSeconds);
            UpdateUI();
            matchRunning = true;
        }

        private void Update()
        {
            if (!matchRunning || halfTimePause || matchFinished) return;
            timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);
            UpdateClock();
            if (!halfTimeTriggered && timeRemaining <= Mathf.Max(1f, matchLengthSeconds) * 0.5f)
            {
                halfTimeTriggered = true;
                halfTimePause = true;
                if (matchStatusText != null) matchStatusText.text = "DEVRE ARASI";
                PlayWhistle();
                StartCoroutine(ResumeSecondHalf());
            }
            if (timeRemaining <= 0f)
            {
                matchRunning = false;
                matchFinished = true;
                if (matchStatusText != null) matchStatusText.text = "MAÇ BİTTİ";
                PlayWhistle();
            }
        }

        public void RegisterGoal(int scoringTeam)
        {
            if (!matchRunning || goalSequenceRunning) return;
            if (scoringTeam == 0) homeScore++;
            else if (scoringTeam == 1) awayScore++;
            else return;

            goalSequenceRunning = true;
            UpdateUI();
            if (audioSource != null && goalAudio != null) audioSource.PlayOneShot(goalAudio);
            StartCoroutine(RestartAfterGoal());
        }

        public void StartMatch()
        {
            homeScore = 0;
            awayScore = 0;
            timeRemaining = Mathf.Max(1f, matchLengthSeconds);
            goalSequenceRunning = false;
            halfTimeTriggered = false;
            halfTimePause = false;
            matchFinished = false;
            matchRunning = true;
            if (matchStatusText != null) matchStatusText.text = "1. YARI";
            ResetKickoff();
            UpdateUI();
        }

        public void PauseMatch() { if (!matchFinished) matchRunning = false; }

        public void ResumeMatch() { if (!matchFinished && !halfTimePause) matchRunning = true; }

        private IEnumerator ResumeSecondHalf()
        {
            yield return new WaitForSeconds(halfTimePauseSeconds);
            if (matchFinished) yield break;
            halfTimePause = false;
            if (matchStatusText != null) matchStatusText.text = "2. YARI";
            PlayWhistle();
        }

        private IEnumerator RestartAfterGoal()
        {
            yield return new WaitForSeconds(restartDelay);
            ResetKickoff();
            goalSequenceRunning = false;
        }

        private void ResetKickoff()
        {
            if (ball != null)
            {
                Rigidbody ballBody = ball.Body;
                ballBody.velocity = Vector3.zero;
                ballBody.angularVelocity = Vector3.zero;
                if (ballKickoffPosition != null) ballBody.position = ballKickoffPosition.position;
            }
            ResetPlayers(homePlayers, homeKickoffPositions);
            ResetPlayers(awayPlayers, awayKickoffPositions);
        }

        private void ResetPlayers(Rigidbody[] players, Transform[] positions)
        {
            if (players == null || positions == null) return;
            int count = Mathf.Min(players.Length, positions.Length);
            for (int i = 0; i < count; i++)
            {
                if (players[i] == null || positions[i] == null) continue;
                players[i].velocity = Vector3.zero;
                players[i].angularVelocity = Vector3.zero;
                players[i].position = positions[i].position;
                players[i].rotation = positions[i].rotation;
            }
        }

        private void UpdateUI()
        {
            if (homeScoreText != null) homeScoreText.text = homeScore.ToString();
            if (awayScoreText != null) awayScoreText.text = awayScore.ToString();
            UpdateClock();
        }

        private void UpdateClock()
        {
            if (matchClockText == null) return;
            int totalSeconds = Mathf.CeilToInt(timeRemaining);
            matchClockText.text = (totalSeconds / 60).ToString("00") + ":" + (totalSeconds % 60).ToString("00");
        }

        private void PlayWhistle()
        {
            if (audioSource != null && whistleAudio != null) audioSource.PlayOneShot(whistleAudio);
        }
    }
}