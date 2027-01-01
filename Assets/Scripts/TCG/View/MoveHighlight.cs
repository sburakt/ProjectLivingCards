using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TCG.View
{
    // The cards and cells lie on the board's XZ plane. Keep the clickable
    // outline aligned with the target as the hand fans out or the view resizes.
    public sealed class MoveHighlight : MaskableGraphic, IPointerEnterHandler,
        IPointerExitHandler, IPointerClickHandler
    {
        private Transform _target;
        private Camera _camera;
        private Vector2 _size;
        private Action _click;
        private bool _hovered;

        public static MoveHighlight Create(RectTransform parent, Camera camera, Transform target,
            Vector2 size, Color tint, Action click)
        {
            var obj = new GameObject("Highlight " + target.name, typeof(RectTransform),
                typeof(CanvasRenderer), typeof(MoveHighlight));
            obj.layer = parent.gameObject.layer;
            obj.transform.SetParent(parent, false);
            var highlight = obj.GetComponent<MoveHighlight>();
            highlight._target = target;
            highlight._camera = camera;
            highlight._size = size;
            highlight.color = tint;
            highlight._click = click;
            highlight.LateUpdate();
            return highlight;
        }

        private void LateUpdate()
        {
            if (!_target || !_camera.enabled) return;
            Vector2 center = _camera.WorldToScreenPoint(_target.position);
            Vector2 right = (Vector2)_camera.WorldToScreenPoint(_target.TransformPoint(Vector3.right)) - center;
            Vector2 forward = (Vector2)_camera.WorldToScreenPoint(_target.TransformPoint(Vector3.forward)) - center;
            var parent = (RectTransform)rectTransform.parent;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, center, _camera, out var local);
            rectTransform.localPosition = local;
            rectTransform.localRotation = Quaternion.Euler(0, 0, Vector2.SignedAngle(Vector2.right, right));
            rectTransform.sizeDelta = new Vector2(right.magnitude * _size.x, forward.magnitude * _size.y) / canvas.scaleFactor;
        }

        public void OnPointerEnter(PointerEventData data)
        {
            _hovered = true;
            SetVerticesDirty();
        }

        public void OnPointerExit(PointerEventData data)
        {
            _hovered = false;
            SetVerticesDirty();
        }

        public void OnPointerClick(PointerEventData data)
        {
            if (data.button == PointerEventData.InputButton.Left) _click();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect r = rectTransform.rect;
            float width = Mathf.Clamp(r.width * 0.04f, 2, 4);
            Color edge = _hovered ? new Color32(255, 145, 32, 255) : color;
            Color fill = color;
            fill.a *= _hovered ? 0.24f : 0.07f;
            Quad(r.xMin, r.yMin, r.xMax, r.yMax, fill);
            Quad(r.xMin, r.yMin, r.xMax, r.yMin + width, edge);
            Quad(r.xMin, r.yMax - width, r.xMax, r.yMax, edge);
            Quad(r.xMin, r.yMin, r.xMin + width, r.yMax, edge);
            Quad(r.xMax - width, r.yMin, r.xMax, r.yMax, edge);

            void Quad(float left, float bottom, float right, float top, Color tint)
            {
                int start = mesh.currentVertCount;
                mesh.AddVert(new Vector3(left, bottom), tint, Vector2.zero);
                mesh.AddVert(new Vector3(left, top), tint, Vector2.zero);
                mesh.AddVert(new Vector3(right, top), tint, Vector2.zero);
                mesh.AddVert(new Vector3(right, bottom), tint, Vector2.zero);
                mesh.AddTriangle(start, start + 1, start + 2);
                mesh.AddTriangle(start, start + 2, start + 3);
            }
        }
    }
}
