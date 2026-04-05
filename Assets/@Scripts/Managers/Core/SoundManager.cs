using System.Collections.Generic;
using UnityEngine;
using static Define;

public class SoundManager
{
    private AudioSource[] _audioSources = new AudioSource[(int)ESound.Max];
    private Dictionary<string, AudioClip> _audioClips = new Dictionary<string, AudioClip>();
    private GameObject _soundRoot;

    public void Init()
    {
        if (_soundRoot == null)
        {
            _soundRoot = new GameObject("@SoundRoot");
            Object.DontDestroyOnLoad(_soundRoot);

            string[] soundNames = System.Enum.GetNames(typeof(ESound));
            for (int i = 0; i < (int)ESound.Max; i++)
            {
                GameObject go = new GameObject(soundNames[i]);
                go.transform.SetParent(_soundRoot.transform);
                _audioSources[i] = go.AddComponent<AudioSource>();
            }

            _audioSources[(int)ESound.Bgm].loop = true;
        }
    }

    public void Play(string path, ESound type = ESound.Effect, float pitch = 1.0f)
    {
        AudioClip clip = GetOrLoadAudioClip(path, type);
        if (clip == null)
            return;

        AudioSource source = _audioSources[(int)type];

        if (type == ESound.Bgm)
        {
            if (source.clip == clip)
                return;
            source.clip = clip;
            source.pitch = pitch;
            source.Play();
        }
        else
        {
            source.pitch = pitch;
            source.PlayOneShot(clip);
        }
    }

    public void Stop(ESound type)
    {
        _audioSources[(int)type].Stop();
    }

    public void SetVolume(ESound type, float volume)
    {
        _audioSources[(int)type].volume = Mathf.Clamp01(volume);
    }

    private AudioClip GetOrLoadAudioClip(string path, ESound type)
    {
        if (_audioClips.TryGetValue(path, out AudioClip clip))
            return clip;

        string folder = type == ESound.Bgm ? "BGM" : "SFX";
        clip = Managers.Resource.Load<AudioClip>($"Sounds/{folder}/{path}");

        if (clip != null)
            _audioClips[path] = clip;

        return clip;
    }

    public void Clear()
    {
        foreach (var source in _audioSources)
        {
            if (source != null)
            {
                source.clip = null;
                source.Stop();
            }
        }

        _audioClips.Clear();
    }
}
