using System.Collections;
using Unity.VisualScripting;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameplayManager : MonoBehaviour
{
    [SerializeField] CharacterScript player;
    private bool playerDied;
    [SerializeField] float cameraZoom;
    [SerializeField] float deathZoomMult = 0.5f;
    [SerializeField, Range(0.01f, 9999)] float deathZoomDuration = 1.5f;
    private void Awake()
    {
        playerDied = false;
    }
    public void ReloadScene()
    {
        UnityEngine.SceneManagement.Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.path);
    }
    public void OnPlayerDeath()
    {
        if (!playerDied) // prevent running multiple coroutines there should only be one active instance of
        {
            playerDied = true;
            StartCoroutine(PlayerDeath());
        }
    }
    private IEnumerator PlayerDeath()
    {
        StartCoroutine(CameraZoomLerp());
        yield return new WaitForSeconds(deathZoomDuration+1);
        ReloadScene();
    }
    private IEnumerator CameraZoomLerp()
    {
        float perc = 0f;
        float time = 0f;
        while (true)
        {
            time += Time.deltaTime / deathZoomDuration;
            perc = Easings.EaseInOutQuad(time);
            player.cameraRef.Lens.OrthographicSize = Mathf.Lerp(cameraZoom, cameraZoom * deathZoomMult, perc);
            if (time >= 1)
            {
                break;
            }
            yield return null;
        }
    }
}
