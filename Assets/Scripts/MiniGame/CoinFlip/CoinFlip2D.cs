using UnityEngine;
using System.Collections;

namespace MiniGame.CoinFlip
{
    public class CoinFlip2D : MonoBehaviour
    {
        [SerializeField] float radius = 2f;
        [SerializeField] float duration = 0.6f;
        [SerializeField] float height = 0.5f;
        [SerializeField] float maxHold = 0.8f;
        bool busy;
        Vector2 lastDir;
        bool hasDir;
        bool pressing;
        float pressStart;

        void OnMouseDown()
        {
            if (busy) return;
            var cam = Camera.main;
            if (cam != null)
            {
                var sp = Input.mousePosition;
                sp.z = cam.orthographic ? 0f : Mathf.Abs(transform.position.z - cam.transform.position.z);
                var wp = cam.ScreenToWorldPoint(sp);
                Vector2 d = (Vector2)wp - (Vector2)transform.position;
                if (d.sqrMagnitude > 1e-6f) lastDir = -d.normalized;
                else lastDir = (Random.insideUnitCircle.sqrMagnitude > 1e-6f ? Random.insideUnitCircle.normalized : Vector2.right);
                hasDir = true;
            }
            else
            {
                hasDir = false;
            }
            pressing = true;
            pressStart = Time.time;
        }

        void OnMouseUp()
        {
            if (busy) return;
            if (!pressing) return;
            pressing = false;
            float hold = Mathf.Clamp(Time.time - pressStart, 0f, maxHold);
            float factor = maxHold > 0f ? Mathf.Clamp01(hold / maxHold) : 1f;
            float dist = radius * factor;
            Vector2 s = transform.position;
            Vector2 dir = hasDir ? lastDir : (Random.insideUnitCircle.sqrMagnitude > 1e-6f ? Random.insideUnitCircle.normalized : Vector2.right);
            Vector2 e = s + dir * dist;
            StartCoroutine(ThrowTo(e));
        }

        IEnumerator ThrowTo(Vector2 e)
        {
            busy = true;
            Vector2 s = transform.position;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / duration;
                if (t > 1f) t = 1f;
                float ht = 4f * t * (1f - t);
                Vector2 p = Vector2.Lerp(s, e, t) + Vector2.up * (height * ht);
                transform.position = p;
                yield return null;
            }
            transform.position = e;
            busy = false;
        }

        public void SetRadius(float r) { radius = r; }
        public void SetDuration(float d) { duration = d; }
        public void SetHeight(float h) { height = h; }
    }
}
