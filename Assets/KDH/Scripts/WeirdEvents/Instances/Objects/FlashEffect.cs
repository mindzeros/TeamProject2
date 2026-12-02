using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace KDH.Scripts.WeirdEvents
{
    public class FlashEffect : MonoBehaviour
    {
        [SerializeField] private Light2D light2DCompo;
        [SerializeField] private Color lightColor;
        [SerializeField, Min(0)] private float speedIntensity;
        [SerializeField, Min(0)] private float endLightValue;
        [SerializeField, Min(0)] private float endRadius;
        [SerializeField, Min(0)] private float distance;

        private void Start()
        {
            Init();
        }

        private void Init()
        {
            light2DCompo.intensity = 0;
            light2DCompo.pointLightInnerRadius = 0;
            light2DCompo.pointLightOuterRadius = 0;
            light2DCompo.color = lightColor;
        }

        private void Update()
        {
            if (Keyboard.current.tKey.wasPressedThisFrame)
            {
                Flash(2);
            }
        }

        public IEnumerator Flash(float time)
        {
            float elapsed = 0;

            while (elapsed < time)
            {
                elapsed += speedIntensity * Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / time);
                light2DCompo.intensity = Mathf.Lerp(0, endLightValue, t);
                light2DCompo.pointLightInnerRadius = Mathf.Lerp(0, endRadius, t);
                light2DCompo.pointLightOuterRadius = Mathf.Lerp(0, endRadius + distance, t);
                yield return null;
            }
        }
    }
}
