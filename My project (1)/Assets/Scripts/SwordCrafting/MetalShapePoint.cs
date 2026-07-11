using System;
using UnityEngine;

namespace BlacksmithStory.SwordCrafting
{
    [Serializable]
    public class MetalShapePoint
    {
        [SerializeField] private Vector3 localPosition;
        [SerializeField] private float thickness = 1f;
        [SerializeField] private float smoothness;
        [SerializeField] private float sharpness;

        public Vector3 LocalPosition
        {
            get { return localPosition; }
            set { localPosition = value; }
        }

        public float Thickness
        {
            get { return thickness; }
            set { thickness = Mathf.Max(0f, value); }
        }

        public float Smoothness
        {
            get { return smoothness; }
            set { smoothness = Mathf.Clamp01(value); }
        }

        public float Sharpness
        {
            get { return sharpness; }
            set { sharpness = Mathf.Clamp01(value); }
        }
    }
}
