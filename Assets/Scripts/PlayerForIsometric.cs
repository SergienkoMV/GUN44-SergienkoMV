using UnityEngine;

public class PlayerForIsometric : MonoBehaviour
{ 
    [SerializeField] private Transform _player;
    private Grid _grid;
    private Camera _camera;
    
    void Start()
    {
        _grid = GetComponent<Grid>();
        _camera = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 screenPos = Input.mousePosition;
            screenPos.z = 10f;
            Vector3 clickWorldPosition = _camera.ScreenToWorldPoint(screenPos);
            Vector3Int clickCellPosition = _grid.WorldToCell(clickWorldPosition);
            Vector3 cellCenterWorld = _grid.GetCellCenterWorld(clickCellPosition);
            _player.transform.position = cellCenterWorld;
        }
    }
}
