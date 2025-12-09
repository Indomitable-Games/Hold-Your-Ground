using System.Collections.Generic;

using Unity.Cinemachine;

using UnityEngine;
using UnityEngine.UI;


[System.Serializable]
public class CameraSettings
{
    public ZoomSettings zoomSettings;
    public PanningSettings panningSettings;
}

[System.Serializable]
public class ZoomSettings
{
    public float zoomSpeed;
    public float minZoom;
    public float maxZoom;
}

[System.Serializable]
public class PanningSettings
{
    public List<int> centerPos;   // Y positions of caves
    public float smoothVelocity;
    public float smoothTime;
    public float panSpeed;
    public float edgeSize;  // pixels from edge to trigger pan
    public float minX;
    public float maxX;
}



public class CameraController : MonoBehaviour
{
    private CinemachineCamera _virtualCamera;
    private CameraSettings _cameraSettings;

    private BackgroundController _backgroundController;

    private int CaveHeight = 12;

    public void Init(
        CinemachineCamera virtualCamera,
        CameraSettings settings,
        BackgroundController backgroundController
    )
    {
        _cameraSettings = settings;
        _virtualCamera = virtualCamera;
        _backgroundController = backgroundController;

    }

    private void Start()
    {
    }

    private void Update()
    {
        HandlePanning();
        HandleZoom();
        
    }


    private void HandlePanning()
    {
        Vector3 pos = _virtualCamera.transform.position;

        // Keyboard input
        float moveX = 0f;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            moveX = -1f;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            moveX = 1f;

        // Mouse edge input
        if (Input.mousePosition.x <= _cameraSettings.panningSettings.edgeSize)
            moveX = -1f;
        if (Input.mousePosition.x >= Screen.width - _cameraSettings.panningSettings.edgeSize)
            moveX = 1f;

        // Apply X panning
        pos.x += moveX * _cameraSettings.panningSettings.panSpeed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, _cameraSettings.panningSettings.minX, _cameraSettings.panningSettings.maxX);

        // Lookup Y from centerPos list
        int xIndex = (int)(pos.x + 0.5f);
        int len = _cameraSettings.panningSettings.centerPos.Count;
        int idx = xIndex + (len / 2);
        idx = Mathf.Clamp(idx, 0, len - 1);

        float targetY = _cameraSettings.panningSettings.centerPos[idx];

        // Smooth to targetY
        pos.y = Mathf.SmoothDamp(pos.y, targetY, ref _cameraSettings.panningSettings.smoothVelocity, _cameraSettings.panningSettings.smoothTime);

        _virtualCamera.transform.position = pos;
        _backgroundController.UpdateBacgrkound(pos);
    }

    private void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            float size = _virtualCamera.Lens.OrthographicSize;
            size -= scroll * _cameraSettings.zoomSettings.zoomSpeed;
            size = Mathf.Clamp(size, _cameraSettings.zoomSettings.minZoom, _cameraSettings.zoomSettings.maxZoom);
            _virtualCamera.Lens.OrthographicSize = size;
        }
    }


}
