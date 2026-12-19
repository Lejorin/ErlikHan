using Unity.Cinemachine;
using UnityEngine;

namespace Kibir
{
    /// <summary>
    /// CinemachinePixelPerfect kameranın büyüklüğünü piksele uydurur; bu extension da konumunu uydurur.
    /// Takip, oda sınırı ve sarsıntı hesaplandıktan sonra en son çalışır.
    /// </summary>
    public class PixelSnapExtension : CinemachineExtension
    {
        [Tooltip("Pixel Perfect Camera'daki Assets PPU ile aynı olmalı.")]
        [SerializeField] private float pixelsPerUnit = 32f;

        private PixelSnapAxis horizontal;
        private PixelSnapAxis vertical;

        protected override void PostPipelineStageCallback(
            CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
        {
            if (stage != CinemachineCore.Stage.Finalize || vcam.Follow == null) return;

            if (deltaTime < 0f || !vcam.PreviousStateIsValid)
            {
                horizontal = new PixelSnapAxis();
                vertical = new PixelSnapAxis();
            }

            Vector3 wanted = state.GetFinalPosition();
            Vector3 target = vcam.Follow.position;
            Vector3 snapped = new Vector3(
                horizontal.Snap(wanted.x, target.x, pixelsPerUnit),
                vertical.Snap(wanted.y, target.y, pixelsPerUnit),
                wanted.z);
            state.PositionCorrection += snapped - wanted;
        }
    }
}
