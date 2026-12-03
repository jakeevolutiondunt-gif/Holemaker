using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class Passing : MonoBehaviour
{
    [SerializeField] private CinemachineCamera menuCamera;
    [SerializeField] private CinemachineCamera gameplayCamera;
    [SerializeField] private GameObject menuCanvas;
    [SerializeField] private GameObject gameCanvas;
    [SerializeField] private MonoBehaviour playerMovement;
    [SerializeField] private float blendDuration = 2f;

    [Header("priorities")]
    [SerializeField] private int activePriority = 20;
    [SerializeField] private int inactivePriority = 10;

    private void Start()
    {
        menuCamera.Priority = activePriority;
        gameplayCamera.Priority = inactivePriority;

        playerMovement.enabled = false;
        gameCanvas.SetActive(false);
    }

    public void StartGame()
    {
        menuCanvas.SetActive(false);
        gameplayCamera.Priority = activePriority;
        menuCamera.Priority = inactivePriority;
        StartCoroutine(EnableGameplayAfterBlend());
    }
    public void BackToMenu()
    {
        gameCanvas.SetActive(false);
        gameplayCamera.Priority = inactivePriority;
        menuCamera.Priority = activePriority;
        StartCoroutine(EnableMenuAfterBlend());
    }

    private IEnumerator EnableGameplayAfterBlend()
    {
        yield return new WaitForSeconds(blendDuration);
        playerMovement.enabled = true;
        gameCanvas.SetActive(true);
    }
    private IEnumerator EnableMenuAfterBlend()
    {
        yield return new WaitForSeconds(blendDuration);
        playerMovement.enabled = false;
        menuCanvas.SetActive(true);
    }
}
