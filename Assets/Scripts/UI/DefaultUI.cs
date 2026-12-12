using System.Collections;
using TMPro;
using UnityEngine;
using DG.Tweening;
using System;
using System.Linq;
using UnityEngine.SceneManagement;


public class DefaultUI : MonoBehaviour {
    public TMP_Text label;
    public TMP_Text flashlight;
    
    public GameObject timer;
    public GameObject crosshair;

    public AudioClip writeBoop;

    public TMP_Text startingText;

    private AudioSource audioSource;
    private String originalText;
    public bool isTimerAnimFinished = false;

    public TMP_Text prevReport;

    public GameObject reportButtonPrompt;

    Vector3 originalPos;
    Vector3 originalScale;

    public GameObject verifyingBar;

    public GameObject collectibleNearby;

    private Coroutine timerCoroutine;

    void Start() {
        originalText = startingText.text;
        originalPos = timer.transform.position;
        originalScale = timer.transform.localScale;
        startingText.text = "";
        audioSource = this.gameObject.AddComponent<AudioSource>();
        timerCoroutine = StartCoroutine(TimerAnimation());
    }

    public IEnumerator TimerAnimation() {
        if(SceneManager.GetActiveScene().name == "Tutorial") {
            forceFinishAnim();
            yield break;
        }
        //increase timer size
        timer.transform.localScale = new Vector3(originalScale.x * 2.5f, originalScale.y * 2.5f, originalScale.z * 2.5f);
        //move timer to the center of the screen
        timer.transform.position = crosshair.transform.position + new Vector3(0, 50, 0);

        String text = originalText;
        startingText.text = "";
        yield return new WaitForSeconds(1.2f);
        //have text appear in typewriter animation
        int element = 0;
        while(startingText.text.Equals(text) == false) {
            startingText.text += text[element];
            if(char.IsLetterOrDigit(text[element])) {
                audioSource.pitch = UnityEngine.Random.Range(0.8f, 1.2f);
                audioSource.PlayOneShot(writeBoop);
            }
            element += 1;
            yield return new WaitForSeconds(0.15f);
        }

        //starting animations completed, now linger in center for a few seconds
        yield return new WaitForSeconds(3.5f);
        //slowly move timer back to normal position and normal size
        timer.transform.DOMove(originalPos, 3f);
        timer.transform.DOScale(originalScale, 2.5f);

        //remove text
        startingText.transform.DOScale(Vector3.zero, 0.75f);

        yield return new WaitForSeconds(3f);
        isTimerAnimFinished = true;
    }

    private void forceFinishAnim() {
        if(isTimerAnimFinished || SceneManager.GetActiveScene().name == "Tutorial") {
            return;
        }
        StopCoroutine(timerCoroutine);
        timer.transform.DOMove(originalPos, 0.1f);
        timer.transform.DOScale(originalScale, 0.1f);
        //remove text
        startingText.transform.DOScale(Vector3.zero, 0.1f);
        isTimerAnimFinished = true;
    }

    void SetText() {
        float reportTime = DivergenceControl.Instance.TimeOfLastreport;
        float lockout = DivergenceControl.Instance.ReportLockout;
        Report lastReport = DivergenceControl.Instance.reports.LastOrDefault();

        //If in the first 5 seconds of the level, none of the if statements will be true
        //this causes the report text to be stuck on "Verifying..." if a report was made right at the start
        if(lastReport == null)
        {
            return;
        }

        if(!DivergenceControl.Instance.PendingReport && Time.time - reportTime > lockout+5) {
            prevReport.text = "";
            label.color = Color.white;
            label.text = "Report";
            verifyingBar.SetActive(false);
            reportButtonPrompt.SetActive(true);
        }
        else if(Time.time - reportTime < lockout && DivergenceControl.Instance.PendingReport) {
            label.text = "Verifying...";
            verifyingBar.SetActive(true);
            verifyingBar.GetComponent<FillBar>().SetPercent((Time.time - reportTime) / lockout);
            reportButtonPrompt.SetActive(false);

            String types = "";
            foreach(String type in lastReport.reportTypes) {
                types += type;
                if(type != lastReport.reportTypes.Last()) {
                    types += ", ";
                }
            }

            prevReport.text = "Reported " + types + " at " + lastReport.room;
        }
        else if(Time.time - reportTime > lockout && DivergenceControl.Instance.WasMostRecentReportCorrect && !DivergenceControl.Instance.PendingReport) {
            label.color = Color.green;
            label.text = "CORRECT";
            verifyingBar.SetActive(false);
            reportButtonPrompt.SetActive(true);
        }
        else if(Time.time - reportTime > lockout && !DivergenceControl.Instance.WasMostRecentReportCorrect && !DivergenceControl.Instance.PendingReport) {
            label.text = "WRONG";
            label.color = Color.red;
            verifyingBar.SetActive(false);
            reportButtonPrompt.SetActive(true);
        }

        if(Flashlight.Instance.beam.enabled) {
            flashlight.text = "Flashlight: ON";
        }
        else {
            flashlight.text = "Flashlight: OFF";
        }
    }

    private void CollectibleUpdate() {
        string targetTag = "Collectible";
        // Check for objects with the specified tag within the detection radius
        Collider[] hitColliders = Physics.OverlapSphere(SC_FPSController.Instance.gameObject.transform.position, 2.2f);
        // Iterate through the results
        foreach (var hitCollider in hitColliders) {
            // Check if the hit object has the desired tag
            if (hitCollider.CompareTag(targetTag)) {
                // Found an object with the tag within range
                collectibleNearby.SetActive(true);
                return;
            }
        }
        collectibleNearby.SetActive(false);
        
    }

    // Update is called once per frame
    void Update() {
        if(PlayerUI.paused || GameSystem.Instance.GameOver) {
            return;
        }
        if((PlayerUI.Instance.havePausedAtleastOnce || PlayerUI.Instance.reportDeviceUp) && isTimerAnimFinished==false) {
            forceFinishAnim();
        }
        SetText();
        CollectibleUpdate();
    }
}
