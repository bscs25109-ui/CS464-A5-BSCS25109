
using System.Collections;
using UnityEngine;

public class LevelIntro : MonoBehaviour
{
    [SerializeField] DoorController door;
    [SerializeField] float doorAtSeconds = 0.9f;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(doorAtSeconds);

        door.SetOpen(true);
    }
}
