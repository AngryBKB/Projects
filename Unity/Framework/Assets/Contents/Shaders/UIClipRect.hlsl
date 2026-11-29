// 公共矩形裁剪函数：Capture.shader 与 UI-Capture.shader 共用。
#ifndef UI_CLIP_RECT_INCLUDED
#define UI_CLIP_RECT_INCLUDED

// Unity RectMask2D 约定：clipRect = (minX, minY, maxX, maxY)。
// 边界上的像素算矩形内部；返回 1 表示可见，0 表示裁剪掉。
float UIClipRect2D(float2 position, float4 clipRect)
{
    float2 inside = step(clipRect.xy, position) * step(position, clipRect.zw);
    return inside.x * inside.y;
}

// Capture.shader 的 _Rect 布局是 (left, right, top, bottom)，
// 先转成 Unity 的 (minX, minY, maxX, maxY) 顺序再调用公共函数。
float UIClipCaptureRect(float2 uv, float4 captureRect)
{
    return UIClipRect2D(uv, float4(captureRect.x, captureRect.w, captureRect.y, captureRect.z));
}

#endif // UI_CLIP_RECT_INCLUDED
