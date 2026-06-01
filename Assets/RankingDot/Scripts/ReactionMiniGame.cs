using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace RankingDot.Games
{
    /// <summary>
    /// 초록 신호가 뜬 뒤 가능한 빨리 탭했을 때까지의 반응 시간(밀리초)을 측정합니다.
    /// 대기 중 조기 입력 시 해당 라운드는 무효 처리 후 다시 시작합니다.
    /// </summary>
    public sealed class ReactionMiniGame : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private Image signalLight;
        [SerializeField] private Button tapButton;
        [SerializeField] private Text statusText;
        [SerializeField] private Text lastResultText;

        [Header("Timing")]
        [SerializeField] private float waitDelayMinSeconds = 1.5f;
        [SerializeField] private float waitDelayMaxSeconds = 4f;
        [SerializeField] private Color idleColor = new Color(0.25f, 0.25f, 0.25f);
        [SerializeField] private Color goColor = new Color(0.2f, 0.85f, 0.35f);

        [Header("Events")]
        [SerializeField] private UnityEvent<float> onRoundFinishedMs;

        private Coroutine _routine;
        private bool _waitingForGreen;
        private bool _roundComplete;
        private float _greenShownAt;

        private void Awake()
        {
            if (tapButton != null)
                tapButton.onClick.AddListener(OnTap);
        }

        private void OnDestroy()
        {
            if (tapButton != null)
                tapButton.onClick.RemoveListener(OnTap);
        }

        private void OnEnable()
        {
            BeginRound();
        }

        private void OnDisable()
        {
            StopRoutine();
        }

        /// <summary>외부에서 라운드를 다시 시작할 때 호출합니다.</summary>
        public void BeginRound()
        {
            StopRoutine();
            _waitingForGreen = false;
            _roundComplete = false;
            SetLight(idleColor);
            SetStatus("잠시 후 초록색이 됩니다.\n그때 바로 누르세요.");
            ClearLastResult();
            _routine = StartCoroutine(RoundRoutine());
        }

        private IEnumerator RoundRoutine()
        {
            yield return new WaitForSeconds(Random.Range(waitDelayMinSeconds, waitDelayMaxSeconds));

            _waitingForGreen = true;
            SetLight(goColor);
            SetStatus("지금!");
            _greenShownAt = Time.realtimeSinceStartup;

            _routine = null;
        }

        private void OnTap()
        {
            if (_roundComplete)
            {
                BeginRound();
                return;
            }

            if (_routine != null)
            {
                StopCoroutine(_routine);
                _routine = null;
            }

            if (!_waitingForGreen)
            {
                SetStatus("너무 빨랐습니다.\n다시 시작합니다.");
                SetLight(idleColor);
                _routine = StartCoroutine(RestartAfterDelay(0.8f));
                return;
            }

            float elapsedMs = (Time.realtimeSinceStartup - _greenShownAt) * 1000f;
            _waitingForGreen = false;
            _roundComplete = true;
            SetLight(idleColor);

            string msg = $"반응 시간: {elapsedMs:F1} ms";
            if (lastResultText != null)
                lastResultText.text = msg;

            SetStatus("라운드 종료.\n다시 하려면 버튼을 누르세요.");
            onRoundFinishedMs?.Invoke(elapsedMs);
        }

        private IEnumerator RestartAfterDelay(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            BeginRound();
        }

        private void StopRoutine()
        {
            if (_routine != null)
            {
                StopCoroutine(_routine);
                _routine = null;
            }
        }

        private void SetLight(Color c)
        {
            if (signalLight != null)
                signalLight.color = c;
        }

        private void SetStatus(string msg)
        {
            if (statusText != null)
                statusText.text = msg;
        }

        private void ClearLastResult()
        {
            if (lastResultText != null)
                lastResultText.text = string.Empty;
        }
    }
}
