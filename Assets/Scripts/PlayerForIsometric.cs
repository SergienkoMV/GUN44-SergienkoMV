using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerForIsometric : MonoBehaviour
{
    /*[SerializeField]*/ private Grid _grid;
    [SerializeField] private Transform _player;
    private Camera _camera;
    
    // Start is called before the first frame update
    void Start()
    {
        _grid = GetComponent<Grid>();
        _camera = Camera.main;
    }

    // Update is called once per frame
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
