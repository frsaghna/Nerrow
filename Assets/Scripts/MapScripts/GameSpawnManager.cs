using UnityEngine;

public class GameSpawnManager : MonoBehaviour
{
    public PlayerPushPull player;
    public Checkpoint[] checkpoints;

    void Start()
    {
        if (!SaveManager.HasSave())
            return;

        int id = SaveManager.LoadCheckpoint();

        foreach (var cp in checkpoints)
        {
            if (cp.checkpointId == id)
            {
                player.transform.position = cp.transform.position;
                break;
            }
        }
    }
}
