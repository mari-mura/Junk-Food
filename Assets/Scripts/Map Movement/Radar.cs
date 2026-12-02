using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class Radar : MonoBehaviour
{
    [SerializeField] private string worldMapId = "WorldMap";
    [SerializeField] private InputActionReference holdButton;
    [SerializeField] private Transform radarCircle;
    [SerializeField] private SpriteRenderer radarSprite;

    [SerializeField] private float growSpeed = 6f;
    [SerializeField] private float maxRange = 10f;

    private class Level
    {
        public string LevelId;
        public int Difficulty;
        public Vector2 Position;
        public bool IsRevealed;
    }

    public event Action<string, int, Vector2> OnReveal;
    public event Action OnReleased;

    private List<Level> levels = new List<Level>();
    private float currentRadius;
    private bool isHolding;

    private void Start()
    {
        BuildLevels();
        radarCircle.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        holdButton.action.started += HandleButtonPressed;
        holdButton.action.canceled += HandleButtonReleased;
        holdButton.action.Enable();
    }

    private void OnDisable()
    {
        holdButton.action.started -= HandleButtonPressed;
        holdButton.action.canceled -= HandleButtonReleased;
    }

    private void BuildLevels()
    {
        levels.Clear();
        WorldMapData worldMap = Maps.GetWorldMapData(worldMapId);

        if (worldMap == null)
        {
            return;
        }

        Dictionary<string, Vector2> positionByNodeId = new Dictionary<string, Vector2>();
        foreach (WorldNodeData node in worldMap.Nodes)
        {
            positionByNodeId[node.NodeId] = node.Position;
        }

        foreach (WorldNodeData node in worldMap.Nodes)
        {
            foreach (WorldEdgeData edge in node.Edges)
            {
                if (string.IsNullOrEmpty(edge.LevelId)) continue;

                Vector2 endPosition;
                if (positionByNodeId.TryGetValue(edge.TargetNodeId, out endPosition) == false) continue;

                Level spot = new Level();
                spot.LevelId = edge.LevelId;
                spot.Difficulty = edge.Difficulty;
                spot.Position = (node.Position + endPosition) * 0.5f; // midpoint of the path
                levels.Add(spot);
            }
        }
    }
    
    private void HandleButtonPressed(InputAction.CallbackContext context)
    {
        isHolding = true;
        currentRadius = 0f;

        radarCircle.localScale = Vector3.zero;
        radarCircle.gameObject.SetActive(true);
    }

    private void HandleButtonReleased(InputAction.CallbackContext context)
    {
        isHolding = false;
        currentRadius = 0f;

        radarCircle.gameObject.SetActive(false);

        foreach (Level spot in levels)
        {
            spot.IsRevealed = false;
        }

        OnReleased?.Invoke();
    }

    private void Update()
    {
        if (isHolding == false) return;

        currentRadius = Mathf.Min(currentRadius + growSpeed * Time.deltaTime, maxRange);
        Vector2 playerPosition = transform.position;

        foreach (Level spot in levels)
        {
            if (spot.IsRevealed) continue;

            if (Vector2.Distance(playerPosition, spot.Position) <= currentRadius)
            {
                spot.IsRevealed = true;
                OnReveal?.Invoke(spot.LevelId, spot.Difficulty, spot.Position);
            }
        }

        float scale = (currentRadius * 2f);
        radarCircle.localScale = new Vector3(scale, scale, 1f);
    }
}
