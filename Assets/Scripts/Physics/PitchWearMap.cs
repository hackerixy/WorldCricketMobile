using UnityEngine;
namespace WorldCricket
{
    /// <summary>Localized wear grid: repeated landing impacts create local rough patches.</summary>
    public sealed class PitchWearMap : MonoBehaviour
    {
        [SerializeField] private Vector2 pitchSize = new Vector2(3.05f, 20.12f);
        [SerializeField, Range(4, 64)] private int columns = 12;
        [SerializeField, Range(8, 128)] private int rows = 40;
        [SerializeField, Min(0f)] private float wearPerImpact = 0.012f;
        [SerializeField, Range(0f, 1f)] private float spreadToNeighbours = 0.2f;

        private float[,] cells;
        public float AverageWear { get; private set; }

        private void Awake() { Initialize(); }

        public void Initialize()
        {
            columns = Mathf.Max(1, columns);
            rows = Mathf.Max(1, rows);
            cells = new float[columns, rows];
            AverageWear = 0f;
        }

        public float RegisterImpact(Vector3 worldPoint, float intensity = 1f)
        {
            if (cells == null) Initialize();
            Vector3 local = transform.InverseTransformPoint(worldPoint);
            float u = Mathf.InverseLerp(-pitchSize.x * 0.5f, pitchSize.x * 0.5f, local.x);
            float v = Mathf.InverseLerp(-pitchSize.y * 0.5f, pitchSize.y * 0.5f, local.z);
            int x = Mathf.Clamp(Mathf.RoundToInt(u * (columns - 1)), 0, columns - 1);
            int y = Mathf.Clamp(Mathf.RoundToInt(v * (rows - 1)), 0, rows - 1);
            float amount = wearPerImpact * Mathf.Max(0f, intensity);

            AddWear(x, y, amount);
            AddWear(x - 1, y, amount * spreadToNeighbours);
            AddWear(x + 1, y, amount * spreadToNeighbours);
            AddWear(x, y - 1, amount * spreadToNeighbours);
            AddWear(x, y + 1, amount * spreadToNeighbours);
            RecalculateAverage();
            return cells[x, y];
        }

        public float GetWear(Vector3 worldPoint)
        {
            if (cells == null) return 0f;
            Vector3 local = transform.InverseTransformPoint(worldPoint);
            float u = Mathf.InverseLerp(-pitchSize.x * 0.5f, pitchSize.x * 0.5f, local.x);
            float v = Mathf.InverseLerp(-pitchSize.y * 0.5f, pitchSize.y * 0.5f, local.z);
            int x = Mathf.Clamp(Mathf.RoundToInt(u * (columns - 1)), 0, columns - 1);
            int y = Mathf.Clamp(Mathf.RoundToInt(v * (rows - 1)), 0, rows - 1);
            return cells[x, y];
        }

        public void ClearWear()
        {
            if (cells == null) Initialize();
            System.Array.Clear(cells, 0, cells.Length);
            AverageWear = 0f;
        }

        private void AddWear(int x, int y, float amount)
        {
            if (x < 0 || x >= columns || y < 0 || y >= rows) return;
            cells[x, y] = Mathf.Clamp01(cells[x, y] + amount);
        }

        private void RecalculateAverage()
        {
            float sum = 0f;
            for (int x = 0; x < columns; x++)
                for (int y = 0; y < rows; y++) sum += cells[x, y];
            AverageWear = sum / (columns * rows);
        }
    }
}