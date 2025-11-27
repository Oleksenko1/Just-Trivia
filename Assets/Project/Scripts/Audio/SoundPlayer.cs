using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

public class SoundPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [Inject] private SFXManager sfxManager;
    void Awake()
    {
        EventBus.Subscribe<PlaySFX_event>(PlaySfx);
    }
    private async void PlaySfx(PlaySFX_event e)
    {
        await PlaySfxAsync(e);
    }
    private async UniTask PlaySfxAsync(PlaySFX_event e)
    {
        AudioClip audioClip = await sfxManager.GetClipAsync(e.sfxType);
        audioSource.PlayOneShot(audioClip);
    }
    void OnDestroy()
    {
        EventBus.Unsubscribe<PlaySFX_event>(PlaySfx);
    }
}
