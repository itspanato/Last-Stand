using UnityEditor;
using UnityEngine;

// Ustawienia importu dźwięku: muzyka płynie z dysku, krótkie odgłosy siedzą w pamięci gotowe do zagrania.
public sealed class SoundImport : AssetPostprocessor
{
    void OnPreprocessAudio()
    {
        if(!assetPath.StartsWith("Assets/Resources/Dzwieki/")) return;
        var i=(AudioImporter)assetImporter;
        bool music=assetPath.Contains("/Muzyka/");
        i.forceToMono=!music;
        i.loadInBackground=true;
        var s=i.defaultSampleSettings;
        s.compressionFormat=AudioCompressionFormat.Vorbis;
        s.quality=music ? .4f : .55f;
        s.loadType=music ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
        s.preloadAudioData=!music;
        s.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;
        i.defaultSampleSettings=s;
    }
}
