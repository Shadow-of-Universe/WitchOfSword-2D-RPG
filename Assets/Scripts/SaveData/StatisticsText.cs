using TMPro;
using UnityEngine;
using System.IO;
using Newtonsoft.Json;

public class StatisticsText : MonoBehaviour
{
    KillCount killCount;
    public TextMeshProUGUI text;

    private void Awake()
    {
        string path = Path.Combine(Application.persistentDataPath, "Save.json");
        string json = File.ReadAllText(path);
        killCount = JsonConvert.DeserializeObject<KillCount>(json);
        text.text = "Kills: " + KillCount.Counter.ToString();
    }

    public void SaveReset()
    {
        KillCount.Counter = 0;
    }
}
