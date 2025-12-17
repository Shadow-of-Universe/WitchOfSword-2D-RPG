using UnityEngine;
using Newtonsoft.Json;
public class KillCount
{
    [JsonIgnore]

    public static int Counter { get; set; }

    [JsonProperty("Counter")]

    public int NonStaticCounter
    {
        get { return Counter; }
        set { Counter = value; }
    }

    public KillCount()
    {
        Counter = 0;
    }
}
