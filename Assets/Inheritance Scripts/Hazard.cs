using UnityEngine;

public class Hazard : BaseScript
{
    void Start()
    {
        OnStart();
    }

    public virtual void OnStart()
    {
        Debug.Log("Hazard here");
    }

}
