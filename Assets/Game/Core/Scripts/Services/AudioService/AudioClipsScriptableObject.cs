using Core.Helpers.SerializableDictionary;
using UnityEngine;

namespace Core.Services.AudioService
{
    public abstract class AudioClipsScriptableObject : ScriptableObject
    {
        public SerializableDictionary<AudioClipType, AudioClip> AudioClips;
    }
}