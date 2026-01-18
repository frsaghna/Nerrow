using UnityEngine;

public static class SaveManager
{
    const string CHECKPOINT_KEY = "CheckpointId";

    public static void SaveCheckpoint(int id)
    {
        PlayerPrefs.SetInt(CHECKPOINT_KEY, id);
        PlayerPrefs.Save();
    }

    public static bool HasSave()
    {
        return PlayerPrefs.HasKey(CHECKPOINT_KEY);
    }

    public static int LoadCheckpoint()
    {
        return PlayerPrefs.GetInt(CHECKPOINT_KEY, 0);
    }

    public static void Clear()
    {
        PlayerPrefs.DeleteKey(CHECKPOINT_KEY);
    }
}
