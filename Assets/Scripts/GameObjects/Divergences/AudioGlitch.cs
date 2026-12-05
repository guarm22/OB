using UnityEngine;
using System.Collections;

public class AudioGlitch : CustomDivergence {

    private string roomName;
    private bool active = false;
    private float originalVolume; 
    [SerializeField]
    private bool louder = false;
    [SerializeField]
    private float timeForMaxEffect = 4f;

    void Awake() {
        originalVolume = AudioListener.volume; // Store original volume at the start
    }

    public override void DoDivergenceAction(bool enable, DynamicObject obj) {
        roomName = obj.Room;
        if(enable) {
            active = true;
            DivHelper();
        }
        else {
            StopAllCoroutines();
            active = false;
            AudioListener.volume = originalVolume; // Restore original volume
        }
    }

    private void DivHelper() {
        if(louder) {
            StartCoroutine(GlitchAudioLouder());
        }
        else {
            StartCoroutine(GlitchAudioQuieter());
        }
    }

    private IEnumerator GlitchAudioLouder() {
        while(true) {
            if(PlayerUI.paused) {
                yield return null;
                continue;
            }
            Debug.Log(AudioListener.volume);

            if(roomName != PlayerUI.Instance.GetCurrentRoom()) {
                //quickly restore the volume to original if player leaves the room
                AudioListener.volume = Mathf.Lerp(AudioListener.volume, originalVolume, Time.deltaTime / (timeForMaxEffect/3f));
                yield return null;
                continue;
            }
            //slowly increase the volume to 1
            AudioListener.volume = Mathf.Lerp(AudioListener.volume, originalVolume*2, Time.deltaTime / timeForMaxEffect);
            yield return null;
        }
    }

    private IEnumerator GlitchAudioQuieter() {
        while(true) {
            if(PlayerUI.paused) {
                yield return null;
                continue;
            }
            Debug.Log(AudioListener.volume);

            if(roomName != PlayerUI.Instance.GetCurrentRoom()) {
                //quickly restore the volume to original if player leaves the room
                AudioListener.volume = Mathf.Lerp(AudioListener.volume, originalVolume, Time.deltaTime / (timeForMaxEffect/3f));
                yield return null;
                continue;
            }
            //slowly decrease the volume to 0
            AudioListener.volume = Mathf.Lerp(AudioListener.volume, 0f, Time.deltaTime / timeForMaxEffect);
            yield return null;
        }
    }
}
