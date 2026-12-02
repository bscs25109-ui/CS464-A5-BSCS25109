
using UnityEngine;

public class DoorSound : MonoBehaviour
{
    [SerializeField] AudioClip latch;
    [SerializeField] AudioClip thud;

    public void OnDoorEvent(string id)
    {
        if (SfxPlayer.Instance == null)
        {
            return;
        }

        if (id == "door-open")
        {
            SfxPlayer.Instance.Play(latch);
        }
        else if (id == "door-shut")
        {
            SfxPlayer.Instance.Play(thud);
        }
    }
}
