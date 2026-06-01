using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace RankingDot.Games
{
    /// <summary>
    /// 1부터 maxNumber까지 숫자 버튼을 무작위 배치하고, 순서대로 누르는 시간을 측정합니다.
    /// </summary>
    public sealed class NumberSequenceMiniGame : MonoBehaviour
    {
        [Header("Layout")]
        [SerializeField] private Transform gridParent;
        [SerializeField] private GridLayoutGroup gridLayout;
        [SerializeField] private GameObject numberButtonPrefab;

        [Header("Game")]
        [SerializeField] private int maxNumber = 50;
        [SerializeField] private Text progressText;
        [SerializeField] private Text timerText;
        [SerializeField] private Button restartButton;

        [Header("Events")]
        [SerializeField] private UnityEvent<float> onFinishedSeconds;

        private int _nextExpected = 1;
        private float _startTime;
        private bool _running;
        private readonly List<GameObject> _spawned = new List<GameObject>();

        private void Awake()
        {
            if (restartButton != null)
                restartButton.onClick.AddListener(Restart);
        }

        private void OnDestroy()
        {
            if (restartButton != null)
                restartButton.onClick.RemoveListener(Restart);
        }

        private void OnEnable()
        {
            Restart();
        }

        private void Update()
        {
            if (!_running || timerText == null)
                return;

            float elapsed = Time.realtimeSinceStartup - _startTime;
            timerText.text = $"{elapsed:F2}s";
        }

        /// <summary>판을 새로 깔고 타이머를 시작합니다.</summary>
        public void Restart()
        {
            ClearGrid();
            _nextExpected = 1;
            _running = false;

            if (progressText != null)
                progressText.text = $"다음: {_nextExpected}";

            if (timerText != null)
                timerText.text = "0.00s";

            if (maxNumber < 1)
                maxNumber = 1;

            var values = new List<int>(maxNumber);
            for (int i = 1; i <= maxNumber; i++)
                values.Add(i);

            Shuffle(values);

            foreach (int value in values)
            {
                GameObject instance = Instantiate(numberButtonPrefab, gridParent);
                _spawned.Add(instance);

                var btn = instance.GetComponent<Button>();
                var label = instance.GetComponentInChildren<Text>();
                if (label != null)
                    label.text = value.ToString();

                int captured = value;
                if (btn != null)
                {
                    btn.onClick.RemoveAllListeners();
                    btn.onClick.AddListener(() => OnNumberClicked(captured, btn));
                }
            }

            ApplyGridSizingIfPossible();
        }

        private void OnNumberClicked(int value, Button btn)
        {
            if (!_running)
            {
                _running = true;
                _startTime = Time.realtimeSinceStartup;
            }

            if (value != _nextExpected)
                return;

            if (btn != null)
                btn.interactable = false;

            _nextExpected++;

            if (progressText != null)
                progressText.text = _nextExpected <= maxNumber ? $"다음: {_nextExpected}" : "완료!";

            if (_nextExpected > maxNumber)
                Finish();
        }

        private void Finish()
        {
            _running = false;
            float total = Time.realtimeSinceStartup - _startTime;
            if (timerText != null)
                timerText.text = $"{total:F2}s";

            onFinishedSeconds?.Invoke(total);
        }

        private void ClearGrid()
        {
            foreach (GameObject go in _spawned)
            {
                if (go != null)
                    Destroy(go);
            }

            _spawned.Clear();
        }

        private static void Shuffle(IList<int> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        /// <summary>버튼 개수에 맞춰 셀 크기를 대략 맞춥니다(선택).</summary>
        private void ApplyGridSizingIfPossible()
        {
            if (gridLayout == null || gridParent is not RectTransform rect)
                return;

            float w = rect.rect.width;
            float h = rect.rect.height;
            if (w <= 1f || h <= 1f)
                return;

            int columns = Mathf.Clamp(Mathf.CeilToInt(Mathf.Sqrt(maxNumber)), 1, maxNumber);
            int rows = Mathf.CeilToInt(maxNumber / (float)columns);

            float cellW = (w - gridLayout.padding.horizontal - gridLayout.spacing.x * (columns - 1)) / columns;
            float cellH = (h - gridLayout.padding.vertical - gridLayout.spacing.y * (rows - 1)) / rows;
            float side = Mathf.Max(24f, Mathf.Floor(Mathf.Min(cellW, cellH)));
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = columns;
            gridLayout.cellSize = new Vector2(side, side);
        }
    }
}
