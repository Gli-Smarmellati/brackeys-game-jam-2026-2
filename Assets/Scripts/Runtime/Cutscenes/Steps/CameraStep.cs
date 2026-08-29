using System.Collections;
using Izinspector.Runtime.PropertyAttributes;
using Runtime.Cutscenes;
using Unity.Cinemachine;
using UnityEngine;

[RequireBaseComponent(typeof(CinemachineVirtualCameraBase))]
public class CameraStep : CutsceneStep
{
    [SerializeField] private CinemachineVirtualCameraBase m_camera;

    private void OnValidate() => m_camera ??= GetComponent<CinemachineVirtualCameraBase>();

    private void Awake() => m_camera.enabled = false;

    public override IEnumerator Execute()
    {
        m_camera.enabled = true;
        yield return null;
    }
}