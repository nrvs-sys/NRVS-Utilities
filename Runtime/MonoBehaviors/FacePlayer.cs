using System.Collections;
using System.Collections.Generic;
using UnityEngine;


    public class FacePlayer : MonoBehaviour
    {
        private new Camera camera;

        [Tooltip("If true, GameObject will be scaled s.t. it maintains the viewport size it has when viewed from 100m and 1.0 scale")]
        public bool scaleRelativeToCamera = false;
        public float objectScale = 1.0f;
        [Tooltip("If true, GameObject will not be scaled below the set Minimum Scale")]
        public bool useMinimumScale = false;
        public float minimimScale = 1.0f;
        private Vector3 initialScale;

        private void Start()
        {
            initialScale = transform.localScale;
        }

        void LateUpdate()
        {
            if (camera == null)
                camera = Camera.main;


            if (camera != null)
            {
                transform.LookAt(camera.transform.position);

                if (scaleRelativeToCamera)
                {
                    Plane plane = new Plane(camera.transform.forward, camera.transform.position);
                    float dist = plane.GetDistanceToPoint(transform.position);
                    float scaleFactor = dist * objectScale;

                    transform.localScale = initialScale * (useMinimumScale ? Mathf.Max(minimimScale, scaleFactor) : scaleFactor);
                }
            }
        }
    }
