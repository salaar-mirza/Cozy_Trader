using System;
using System.Collections.Generic;
using UnityEngine;
using Core.Data;

namespace Modules.Audio
{
    [Serializable]
    public class AudioData
    {
        public SoundID ID;
        public AudioClip Clip;
        [Range(0f, 1f)] public float Volume = 1f;
        [Range(0.5f, 1.5f)] public float PitchRandomness = 0f;
    }

    [CreateAssetMenu(fileName = "AudioConfig", menuName = "ShopInventory/Audio/Audio Config")]
    public class AudioConfigSO : ScriptableObject
    {
        [SerializeField] private List<AudioData> _audioList;

        public AudioData GetData(SoundID id)
        {
            return _audioList.Find(x => x.ID == id);
        }
    }
}