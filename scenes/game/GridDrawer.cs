using Godot;
using System.Collections.Generic;
using SunriseSunset;

namespace SunriseSunset
{
    public partial class GridDrawer : Node2D
{
    [Export] public float GridWidth = 128.0f;
    [Export] public float LineWidth = 1.5f;
    [Export] public Color LineColor = new Color(0.1608f, 0.1608f, 0.1608f, 1.0f);

    private Vector2 CameraPosition
    {
        get => _cameraPosition;
        set
        {
            _cameraPosition = value;
            QueueRedraw();
        }
    }

    private Vector2 _cameraPosition = new Vector2();

    private Vector2 CameraZoom
    {
        get => _cameraZoom;
        set
        {
            _cameraZoom = value;
            QueueRedraw();
        }
    }

    private Vector2 _cameraZoom = Vector2.One;

    public Vector2 CameraOffset
    {
        get => _cameraOffset;
        set
        {
            _cameraOffset = value;
            QueueRedraw();
        }
    }

    private Vector2 _cameraOffset = Vector2.Zero;

    private float CameraRotation
    {
        get => _cameraRotation;
        set
        {
            _cameraRotation = value;
            QueueRedraw();
        }
    }

    private float _cameraRotation = 0.0f;

    private Camera _camera;

    public void OnCameraPositionChanged(Vector2 position) => CameraPosition = position;

    public void OnCameraZoomChanged(Vector2 zoom) => CameraZoom = zoom;

    public void OnCameraRotationChanged(float rotation) => CameraRotation = rotation;

    public void OnCameraOffsetChanged(Vector2 offset) => CameraOffset = offset;

    public override void _Ready()
    {
        _camera = GetNode<Camera>("../Camera2D");
        _camera.Connect("PositionChanged", Callable.From<Vector2>(OnCameraPositionChanged));
        _camera.Connect("ZoomChanged", Callable.From<Vector2>(OnCameraZoomChanged));
        _camera.Connect("RotationChanged", Callable.From<float>(OnCameraRotationChanged));
    }

    public override void _Draw()
    {
        Vector2 screenSize = GetViewportRect().Size / CameraZoom * 2;
        Vector2 start = CameraPosition + CameraOffset - screenSize / 2;
        Vector2 end = CameraPosition + CameraOffset + screenSize / 2;

        List<Vector2> points = new();

        float minX = Mathf.Ceil(start.X / GridWidth) * GridWidth;
        for (float x = minX; x <= end.X; x += GridWidth)
        {
            Vector2 lineStart = new Vector2(x, start.Y);
            Vector2 lineEnd = new Vector2(x, end.Y);
            
            if (Mathf.Abs(CameraRotation) > 0.001f)
            {
                lineStart = RotatePoint(lineStart, CameraPosition + CameraOffset, CameraRotation);
                lineEnd = RotatePoint(lineEnd, CameraPosition + CameraOffset, CameraRotation);
            }

            points.Add(lineStart);
            points.Add(lineEnd);
        }

        float minY = Mathf.Ceil(start.Y / GridWidth) * GridWidth;
        for (float y = minY; y <= end.Y; y += GridWidth)
        {
            Vector2 lineStart = new Vector2(start.X, y);
            Vector2 lineEnd = new Vector2(end.X, y);
            
            if (Mathf.Abs(CameraRotation) > 0.001f)
            {
                lineStart = RotatePoint(lineStart, CameraPosition + CameraOffset, CameraRotation);
                lineEnd = RotatePoint(lineEnd, CameraPosition + CameraOffset, CameraRotation);
            }

            points.Add(lineStart);
            points.Add(lineEnd);
        }

        DrawMultiline(points.ToArray(), LineColor, LineWidth / CameraZoom.X);
    }

    private Vector2 RotatePoint(Vector2 point, Vector2 center, float rotation)
    {
        Vector2 relative = point - center;
        float cos = Mathf.Cos(rotation);
        float sin = Mathf.Sin(rotation);
        
        return new Vector2(
            relative.X * cos - relative.Y * sin + center.X,
            relative.X * sin + relative.Y * cos + center.Y
        );
    }
}
}