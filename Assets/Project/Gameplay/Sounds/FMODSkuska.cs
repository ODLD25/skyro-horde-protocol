using UnityEngine;
using FMOD;
using FMODUnity;

public class FMODSkuska : MonoBehaviour
{
    [SerializeField]private StudioEventEmitter studioEventEmitter;
    [SerializeField]private EventReference eventReference;

    void Awake()
    {
        RuntimeManager.PlayOneShot(eventReference);
    }
}
