using UnityEngine;
using Unity.Cinemachine;

public class CameraScript : Player
{
    private CinemachineCamera Camera;

    public override void OnStart()
    {
        base.OnStart();
        Camera = GetComponent<CinemachineCamera>();
    }

    void Update()
    {
        if (guyState != GuyState.Dead)
        {
            Camera.Target.TrackingTarget = GetGuyOrGhostTransform(1);
        }
        else if (guyState == GuyState.Dead)
        {
            Camera.Target.TrackingTarget = GetGuyOrGhostTransform(2);
        }
    }
}
