using Unity.Netcode;
using UnityEngine;
using TMPro;

public class MatchTimer : NetworkBehaviour
{
    [SerializeField] private TMP_Text timerText;

    // Todos pueden leer el tiempo, pero solo el servidor
    // puede modificarlo.
    private NetworkVariable<int> elapsedSeconds = new(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private double startTime;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            startTime = NetworkManager.ServerTime.Time;
            elapsedSeconds.Value = 0;
        }

        elapsedSeconds.OnValueChanged += OnTimeChanged;

        UpdateText(elapsedSeconds.Value);
    }

    private void Update()
    {
        if (!IsSpawned || !IsServer) return;

        int seconds = Mathf.FloorToInt(
            (float)(NetworkManager.ServerTime.Time - startTime)
        );

        if (seconds != elapsedSeconds.Value)
        {
            elapsedSeconds.Value = seconds;
        }
    }

    private void OnTimeChanged(int oldValue, int newValue)
    {
        UpdateText(newValue);
    }

    private void UpdateText(int seconds)
    {
        if (timerText == null) return;

        int minutes = seconds / 60;
        int remainingSeconds = seconds % 60;

        timerText.text =
            $"Tiempo: {minutes:00}:{remainingSeconds:00}";
    }

    public override void OnNetworkDespawn()
    {
        elapsedSeconds.OnValueChanged -= OnTimeChanged;
    }
}