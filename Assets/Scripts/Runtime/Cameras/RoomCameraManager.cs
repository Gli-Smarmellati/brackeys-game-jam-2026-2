using Unity.Cinemachine;
using UnityEngine;

namespace Runtime.Cameras
{
    // the cameras sit under a Mixing Camera, so this drives weights not priorities
    public static class RoomCameraManager
    {
        #region Private Variables
        private static CinemachineMixingCamera _mixer;
        #endregion

        public static event System.Action<CinemachineCamera> OnCameraChanging;

        #region Public Methods
        public static void SetActiveCamera(CinemachineCamera camera)
        {
            if (!camera)
                return;

            OnCameraChanging?.Invoke(camera);

            if (!_mixer)
                _mixer = camera.GetComponentInParent<CinemachineMixingCamera>();

            var children = _mixer.ChildCameras;

            for (var i = 0; i < children.Count; i++)
                _mixer.SetWeight(i, children[i] == (CinemachineVirtualCameraBase)camera ? 1f : 0f);
        }
        #endregion
    }
}