using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;
using static UnityEngine.Rendering.DebugUI;

public class Click : MonoBehaviour
{
    [SerializeField] private GameObject sparkles;
    private GameObject spawnedSparkle;
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private TextMeshProUGUI chanceText;
    [SerializeField] private TextMeshProUGUI fireRateText;
    [SerializeField] private TextMeshProUGUI damageText;
    [SerializeField] private TextMeshProUGUI upgradeAcuracyBtnText;
    [SerializeField] private TextMeshProUGUI upgradeFireRateBtnText;
    [SerializeField] private TextMeshProUGUI upgradeDamageBtnText;
    [SerializeField] private TextMeshProUGUI rebirthBtnText;

    [Header("Balance")]
    [SerializeField] private int money = 0;
    [SerializeField] [Range(0f, 1f)] private float successHit = 0.2f;
    [SerializeField] private float fireRate = 2f;
    [SerializeField] private int damage = 30;
    [SerializeField] private int upgradeAccuracyCost = 50;
    [SerializeField] private int upgradeFireRateCost = 30;
    [SerializeField] private int upgradeDamageCost = 10;
    [SerializeField] private float chanceStep = 0.008f;
    [SerializeField] private float fireRateStep = 0.02f;
    [SerializeField] private float flashDuration = 0.2f;
    [SerializeField] private int rebirthCost = 10000;
    [SerializeField] private int rebirth = 1;
    [SerializeField] private Renderer objRenderer;
    [SerializeField] private Color originalColor;
    private Coroutine flashRoutine;

    private int damageCap = 100;
    private int damageNow = 0;

    private float nextFireTimer = 0;

    private bool shot = false;

    private Vector3 spawnPos = new Vector3(4.055f, 1.121f, -1.084f);
    public float value;

    private void Start()
    {
        UpdateUI();
    }

    private void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            PerformRayCast (mousePosition);
        }
    }

    private void PerformRayCast(Vector3 screenPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider.CompareTag("Player"))
            {
                
                if (Time.time < nextFireTimer)
                {
                    return;
                }
                spawnedSparkle = Instantiate(sparkles, spawnPos, Quaternion.identity);
                ExecutePlayerLogic(hit.collider.gameObject);
                nextFireTimer = Time.time + fireRate;
                shot = false;
            }
        }
    }

    void ExecutePlayerLogic(GameObject playerObject)
    {
        shot = true;
        if (Random.value < successHit)
        {
            money += damage;
            if (objRenderer == null) return;
            if (flashRoutine != null)
            {
                StopCoroutine(flashRoutine);
            }
            flashRoutine = StartCoroutine(FlashCoroutine());
        }

        UpdateUI();
    }
#region Damage
    public void BuyDamageUpgrade()
    {
        if (money >= upgradeDamageCost && damageNow < damageCap)
        {
            money -= upgradeDamageCost;
            damage += 5 * rebirth;

            damageNow++;

            upgradeDamageCost += 10;

            UpdateUI();
        }
    }
#endregion
#region FireRate
    public void BuyFireRateUpgrade()
    {
        if (money >= upgradeFireRateCost)
        {
            money -= upgradeFireRateCost;
            fireRate -= fireRateStep;

            if (fireRate <= 0.001f) fireRate = 0.001f;

            upgradeFireRateCost = Mathf.RoundToInt(upgradeFireRateCost * 1.1f);

            UpdateUI();
        }
    }
    #endregion
#region Accuracy
    public void BuyAccuracyUpgrade()
    {
        if (money >= upgradeAccuracyCost)
        {
            money -= upgradeAccuracyCost;
            successHit += chanceStep;

            if (successHit > 1f) successHit = 1f;

            upgradeAccuracyCost = Mathf.RoundToInt(upgradeAccuracyCost * 1.5f);

            UpdateUI();
        }
    }
    #endregion
#region UpdateUI
    void UpdateUI()
    {
        moneyText.text = $"Доллары: {money}";
        chanceText.text = $"Шанс попадания: {successHit:0.#}";
        fireRateText.text = $"Скорострельность: {fireRate:0.###} сек";
        damageText.text = $"Деньги за попадание: {damage}";
        if (successHit >= 1f) upgradeAcuracyBtnText.text = "Максимум";
        else upgradeAcuracyBtnText.text = $"увеличить шанс (-{upgradeAccuracyCost} долларов)";

        if (fireRate == 0.001f) upgradeFireRateBtnText.text = "Максимум";
        else upgradeFireRateBtnText.text = $"увеличить скорострельность (-{upgradeFireRateCost} долларов)";

        if (damageNow == damageCap) upgradeDamageBtnText.text = "Максимум";
        else upgradeDamageBtnText.text = $"увеличить урон (-{upgradeDamageCost} долларов)";

        if (rebirth == 6) rebirthBtnText.text = "Максимум";
        else rebirthBtnText.text = $"перерождение (-{rebirthCost} долларов)";
    }
    #endregion

    private IEnumerator FlashCoroutine()
    {
        objRenderer.material.color = Color.red;
        yield return new WaitForSeconds(flashDuration);
        objRenderer.material.color = originalColor;
        flashRoutine = null;
    }

    public void BuyRebirth()
    {
        if (money >= rebirthCost)
        {
            money = 0;
            rebirthCost = rebirthCost * 10;
            rebirth++;
            successHit = 0.2f;
            fireRate = 2f;
            damage = 30;
            damageNow = 0;
            upgradeAccuracyCost = 50;
            upgradeFireRateCost = 30;
            upgradeDamageCost = 10;
        }
        UpdateUI();
    }
}
