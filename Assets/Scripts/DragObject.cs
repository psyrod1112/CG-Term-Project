using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Jobs;

using System.Collections;
using System.Collections.Generic;


namespace UnityStudy.DragDrop
{
    public class DragObject : MonoBehaviour
    {
        [Header("Cake & Topping Settings")]
        public LayerMask CakeTopLayer;
        public float yOffset = 0.5f;
        public Vector3 toppingScale = new Vector3(1f, 1f, 1f);
        public float dragDistance = 6f;
        public float moveSpeed = 20f;

        private Camera cam;
        private Transform currentCake;
        private bool isDrag = false;
        private bool isOnCake = false;
        private Vector3 lastLocalPos;

        private void Start()
        {
            cam = Camera.main;
        }

        private void Update()
        {
#if UNITY_EDITOR
            // --- 마우스 기반 입력 처리 ---
            if (Input.GetMouseButtonDown(0)) TouchBegan(Input.mousePosition);
            if (Input.GetMouseButton(0)) TouchMoved(Input.mousePosition);
            if (Input.GetMouseButtonUp(0)) TouchEnded(Input.mousePosition);
#else
            // --- 터치 입력 처리 ---
            if (Input.touchCount <= 0) return;

            Touch touch = Input.GetTouch(0);
            switch (touch.phase)
            {
                case TouchPhase.Began:
                    TouchBegan(touch.position);
                    break;
                case TouchPhase.Moved:
                case TouchPhase.Stationary:
                    TouchMoved(touch.position);
                    break;
                case TouchPhase.Ended:
                    TouchEnded(touch.position);
                    break;
            }
#endif
        }

        // -----------------------------
        // 터치 시작
        // -----------------------------
        private void TouchBegan(Vector3 inputPos)
        {
            Ray ray = cam.ScreenPointToRay(inputPos);
            RaycastHit hit;

            // 드래그할 수 있는 오브젝트인지 확인
            if (Physics.Raycast(ray, out hit, 100f))
            {
                if (hit.collider.gameObject == this.gameObject)
                {
                    isDrag = true;
                    isOnCake = false;
                    currentCake = null;

                    gameObject.layer = LayerMask.NameToLayer("DragObject");
                    transform.SetParent(null);
                    transform.localScale = toppingScale;
                    lastLocalPos = transform.position;

                    Debug.Log("🍓 드래그 시작");
                }
            }
        }

        // -----------------------------
        // 터치 이동 중
        // -----------------------------
        private void TouchMoved(Vector3 inputPos)
        {
            if (!isDrag) return;

            Ray ray = cam.ScreenPointToRay(inputPos);
            RaycastHit hit;

            // 케이크 위 감지
            if (Physics.Raycast(ray, out hit, 100f, CakeTopLayer))
            {
                if (hit.collider.CompareTag("CakeTop"))
                {
                    if (!isOnCake)
                    {
                        isOnCake = true;
                        currentCake = hit.collider.transform.parent;
                        transform.SetParent(currentCake, true);
                        transform.localScale = toppingScale;
                        Debug.Log("케이크 위로 이동");
                    }

                    Vector3 localHit = currentCake.InverseTransformPoint(hit.point);
                    Vector3 targetLocal = new Vector3(localHit.x, localHit.y + yOffset, localHit.z);

                    transform.localPosition = Vector3.MoveTowards(transform.localPosition, targetLocal, Time.deltaTime * moveSpeed);
                    lastLocalPos = transform.localPosition;
                    return;
                }
            }

            // 케이크 위가 아닐 경우
            GoToWorldSpace(ray);
        }

        // -----------------------------
        // 터치 끝
        // -----------------------------
        private void TouchEnded(Vector3 inputPos)
        {
            if (!isDrag) return;

            isDrag = false;
            gameObject.layer = LayerMask.NameToLayer("Default");

            if (isOnCake)
            {
                Debug.Log("✅ 케이크 위에 놓임");
                transform.localPosition = lastLocalPos;
            }
            else
            {
                Debug.Log("❌ 케이크 밖 → 삭제");
                Destroy(gameObject);
            }
        }

        // -----------------------------
        // 케이크 밖에서 드래그 중
        // -----------------------------
        private void GoToWorldSpace(Ray ray)
        {
            if (isOnCake)
            {
                isOnCake = false;
                transform.SetParent(null);
                transform.localScale = toppingScale;
                currentCake = null;
            }

            Vector3 fallback = ray.origin + ray.direction * dragDistance;
            transform.position = Vector3.MoveTowards(transform.position, fallback, Time.deltaTime * moveSpeed);
            lastLocalPos = transform.position;
        }
    }
}
