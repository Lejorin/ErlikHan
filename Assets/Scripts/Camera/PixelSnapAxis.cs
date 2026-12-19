using UnityEngine;

namespace Kibir
{
    /// <summary>
    /// Kameranın tek ekseni için piksel yuvarlama. Kamera ve oyuncu ayrı ayrı yuvarlanırsa aralarındaki
    /// mesafe her karede 1 piksel oynar ve oyuncu titrer. Burada ikisi aynı ızgarada birlikte yuvarlanır.
    /// Bütün değerler piksel cinsindendir.
    /// </summary>
    public struct PixelSnapAxis
    {
        private const float HoldTolerance = 0.5f;
        // Yarım pikselden büyük olmalı; aradaki fark, sınırda gidip gelmeyi önler.
        private const float OffsetTolerance = 0.75f;
        // Aynı yönde bu kadar yol alan kamera "hareket ediyor" sayılır.
        private const float MovingDistance = 1f;
        private const float StillStep = 0.01f;

        private bool hasPrevious;
        private float previousCamera;
        private float travelled;
        private float output;
        private float offset;

        /// <param name="camera">Kameranın istenen konumu (birim).</param>
        /// <param name="target">Takip edilen objenin konumu (birim).</param>
        /// <returns>Piksel ızgarasına oturmuş kamera konumu (birim).</returns>
        public float Snap(float camera, float target, float pixelsPerUnit)
        {
            float cameraPixels = camera * pixelsPerUnit;
            float targetPixels = target * pixelsPerUnit;
            float roundedTarget = Mathf.Round(targetPixels);
            TrackTravel(cameraPixels);

            if (Mathf.Abs(travelled) > MovingDistance)
            {
                // Takip: oyuncuyla aradaki mesafe tam piksel olarak sabit tutulur.
                float distance = cameraPixels - targetPixels;
                if (Mathf.Abs(distance - offset) > OffsetTolerance) offset = Mathf.Round(distance);
                output = roundedTarget + offset;
            }
            else
            {
                // Duran kamera (dead zone, oda kenarı) oyuncunun hareketinden etkilenmez.
                if (!hasPrevious || Mathf.Abs(cameraPixels - output) > HoldTolerance) output = Mathf.Round(cameraPixels);
                offset = output - roundedTarget;
            }

            hasPrevious = true;
            return output / pixelsPerUnit;
        }
        private void TrackTravel(float cameraPixels)
        {
            float step = hasPrevious ? cameraPixels - previousCamera : 0f;
            previousCamera = cameraPixels;

            bool sameDirection = step * travelled >= 0f;
            travelled = Mathf.Abs(step) < StillStep ? 0f : sameDirection ? travelled + step : step;
        }
    }
}
