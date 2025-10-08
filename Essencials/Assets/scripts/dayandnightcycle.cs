using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Configurações do Ciclo")]
    [Tooltip("Velocidade do ciclo. 1.0 = um dia por segundo.")]
    public float cycleSpeed = 0.5f;

    [Header("Luz Solar")]
    [Tooltip("A luz direcional que representa o sol.")]
    public Light directionalLight;
    public float dayIntensity = 1.0f;
    public float nightIntensity = 0.2f;

    [Header("Cores do Céu (RenderSettings)")]
    public Color daySkyColor = new Color(0.7f, 0.8f, 1.0f); // Azul claro
    public Color nightSkyColor = new Color(0.05f, 0.05f, 0.1f); // Azul escuro
    public Color ambientColorNight = new Color(0.1f, 0.1f, 0.2f);
    public Color ambientColorDay = new Color(0.4f, 0.4f, 0.4f);

    private float currentTime = 0f;

    void Awake()
    {
        if (directionalLight == null)
        {
            Debug.LogError("O 'Directional Light' não foi atribuído no Inspector!");
        }
    }

    void Update()
    {
        // 1. Mover o tempo para frente
        currentTime += Time.deltaTime * cycleSpeed;
        currentTime %= 24.0f; // Garante que o tempo fique entre 0 e 24

        // 2. Rotacionar a luz direcional para simular o movimento do sol
        float sunRotation = (currentTime / 24.0f) * 360.0f;
        directionalLight.transform.rotation = Quaternion.Euler(sunRotation, 0, 0);

        // 3. Atualizar a cor e intensidade da luz e do céu
        UpdateLighting();
    }

    private void UpdateLighting()
    {
        // Mapeia o tempo de 24h para um valor de 0 a 1
        float timeNormalized = currentTime / 24.0f;

        // Baseia a intensidade da luz na posição do sol
        float lightFactor = 1.0f;
        
        // Simula o amanhecer e anoitecer
        if (timeNormalized < 0.25f) // Noite para Amanhecer
        {
            lightFactor = Mathf.Lerp(nightIntensity, dayIntensity, timeNormalized * 4);
        }
        else if (timeNormalized < 0.75f) // Dia
        {
            lightFactor = dayIntensity;
        }
        else // Anoitecer para Noite
        {
            lightFactor = Mathf.Lerp(dayIntensity, nightIntensity, (timeNormalized - 0.75f) * 4);
        }

        // Atualiza a cor e intensidade da luz
        directionalLight.intensity = lightFactor;
        
        // Atualiza a cor do céu e luz ambiente
        RenderSettings.ambientLight = Color.Lerp(ambientColorNight, ambientColorDay, lightFactor);
        RenderSettings.skybox.SetColor("_Tint", Color.Lerp(nightSkyColor, daySkyColor, lightFactor));
    }
}