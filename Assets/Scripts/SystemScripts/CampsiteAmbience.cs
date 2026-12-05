using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CampsiteAmbience : MonoBehaviour
{
    
    public float ambienceReplayDelay = 42f;
    public float ambienceReplayRandomOffset = 6.5f;
    private float ambienceTimer = 0f;

    private Vector3 originalPosition;

    public AudioSource audioPlayer;

    public List<AudioClip> ambienceClips;
    public AudioSource backgroundNoise;

    public GameObject Player;

    [SerializeField]
    private AudioSource waterAudio;

    [SerializeField]
    private AudioSource fireAudio;

    [SerializeField]
    private ParticleSystem fireParticles;
    [SerializeField]
    private Light fireLight;

    private Coroutine soundCoroutine;

    void Start() {
        Player = GameObject.Find("Player");
        originalPosition = audioPlayer.transform.localPosition;
        ambienceTimer = ambienceReplayDelay - 8f;
        audioPlayer.volume = PlayerPrefs.GetInt("AmbienceVolume") / 100f;
        waterAudio.volume = PlayerPrefs.GetInt("AmbienceVolume") / 150f;
        fireAudio.volume = PlayerPrefs.GetInt("AmbienceVolume") / 50f;
        backgroundNoise.volume = PlayerPrefs.GetInt("AmbienceVolume") / 1000f;
        StartCoroutine(FireLightFlicker());
    }

    private IEnumerator FireLightFlicker() {
        float originalIntensity = fireLight.intensity;
        float originalRange = fireLight.range;
        while(true) {
            if(PlayerUI.paused) {
                yield return null;
                continue;
            }

            fireLight.intensity = originalIntensity + Random.Range(-4f, 3f);
            fireLight.range = originalRange + Random.Range(-2f, 2f);
            yield return new WaitForSeconds(Random.Range(0.075f, 0.2f));
        }
    }

    private void ChangeAudioDirection() {
        GameObject a = audioPlayer.gameObject;
        a.transform.localPosition = new Vector3(
            Random.Range(-25f, 20f),
            Random.Range(1f, 4f),
            Random.Range(-20f, 25f)
        );
        a.gameObject.transform.parent = null;
    }

    private IEnumerator PlayRandomSound() {
        audioPlayer.Stop();
        AudioClip c = ambienceClips[Random.Range(0, ambienceClips.Count)];
        audioPlayer.PlayOneShot(c);
        ambienceTimer = 0f - c.length + Random.Range(-ambienceReplayRandomOffset, ambienceReplayRandomOffset);
        yield return new WaitForSeconds(c.length);

        audioPlayer.gameObject.transform.parent = Player.transform;
        audioPlayer.gameObject.transform.localPosition = originalPosition;
    }

    // Update is called once per frame
    void Update() {
        if(PlayerUI.paused) {
            fireParticles.Pause();
            return;
        }
        if(!fireParticles.isPlaying) {
            fireParticles.Play();
        }

        if(ambienceTimer >= ambienceReplayDelay) {
            if(soundCoroutine != null) {
                StopCoroutine(soundCoroutine);
            }
            ChangeAudioDirection();
            soundCoroutine = StartCoroutine(PlayRandomSound());
        } else {
            ambienceTimer += Time.deltaTime;
        }
    }
}
