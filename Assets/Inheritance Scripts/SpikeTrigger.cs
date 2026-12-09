using UnityEngine;

public class SpikeTrigger : Hazard
{
    private SpikeTrigger ST;
    private SpriteRenderer STSR;

    private void Awake()
    {
        ST = this;
        STSR = ST.GetComponent<SpriteRenderer>();
        STSR.enabled = false;
    }
}
