using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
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

    public void Play(string key, ESound type = ESound.Effect, float pitch = 1.0f)
    {
        if (_audioClips.TryGetValue(key, out AudioClip cachedClip))
        {
            PlayClip(cachedClip, type, pitch);
            return;
        }

        Managers.Resource.LoadAsync<AudioClip>(key, (clip) =>
        {
            if (clip == null)
                return;

            _audioClips[key] = clip;
            PlayClip(clip, type, pitch);
        });
    }

    private void PlayClip(AudioClip clip, ESound type, float pitch)
    {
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
