using Newtonsoft.Json;

namespace Dazed.Vitals.VideoPlay;

public readonly struct DazedVideo
{
    [JsonProperty("W")]
    public readonly uint Width;
    [JsonProperty("H")]
    public readonly uint Height;
    [JsonProperty("P")]
    public readonly uint FramesPerSecond;

    [JsonProperty("F")]
    public readonly string[] FramesSource;
    [JsonProperty("A")]
    public readonly string AudioSource;

    [JsonConstructor]
    public DazedVideo(uint width, uint height, uint fps, string audioSource, string[] framesSource)
    {
        Width = width;
        Height = height;
        FramesPerSecond = fps;
        AudioSource = audioSource;
        FramesSource = framesSource;
    }
}