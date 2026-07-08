using System;
using System.Collections.Generic;
using Fusion;
using Fusion.Sockets;
using UnityEngine;

/// <summary>
/// Phase 1.2/1.3: production NetworkRunner bootstrap for the AsymGame scene.
/// Starts (or joins) a 2-player Fusion session and stamps a session property
/// identifying the study condition (A = remote, C = co-located).
/// </summary>
public class NetworkManager : MonoBehaviour, INetworkRunnerCallbacks
{
    /// <summary>Study condition: A = remote (players in separate physical spaces), C = co-located (same room).</summary>
    public enum StudyCondition
    {
        A_Remote,
        C_CoLocated,
    }

    [SerializeField] private GameMode gameMode = GameMode.AutoHostOrClient;
    [SerializeField] private string sessionName = "asym-game";
    [SerializeField] private StudyCondition studyCondition = StudyCondition.A_Remote;

    private const string ConditionPropertyKey = "condition";

    private NetworkRunner _runner;

    private async void Start()
    {
        _runner = gameObject.AddComponent<NetworkRunner>();
        _runner.ProvideInput = false;
        _runner.AddCallbacks(this);

        var sceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>();

        var conditionValue = studyCondition == StudyCondition.A_Remote ? "A" : "C";

        var result = await _runner.StartGame(new StartGameArgs
        {
            GameMode = gameMode,
            SessionName = sessionName,
            SceneManager = sceneManager,
            PlayerCount = 2,
            SessionProperties = new Dictionary<string, SessionProperty>
            {
                { ConditionPropertyKey, conditionValue },
            },
        });

        if (result.Ok)
        {
            Debug.Log($"[NetworkManager] StartGame OK. Mode={_runner.Mode}, Session={_runner.SessionInfo.Name}");

            if (_runner.SessionInfo.Properties.TryGetValue(ConditionPropertyKey, out var conditionProperty))
            {
                Debug.Log($"[NetworkManager] Session property set: {ConditionPropertyKey}={conditionProperty}");
            }
            else
            {
                Debug.LogWarning("[NetworkManager] Session property 'condition' was not found after StartGame.");
            }
        }
        else
        {
            Debug.LogError($"[NetworkManager] StartGame FAILED: {result.ShutdownReason}");
        }
    }

    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        Debug.Log($"[NetworkManager] OnPlayerJoined: {player} (local={player == runner.LocalPlayer})");
    }

    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
    {
        Debug.Log($"[NetworkManager] OnPlayerLeft: {player}");
    }

    public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
    {
        Debug.Log($"[NetworkManager] OnShutdown: {shutdownReason}");
    }

    public void OnConnectedToServer(NetworkRunner runner)
    {
        Debug.Log("[NetworkManager] OnConnectedToServer");
    }

    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
    {
        Debug.Log($"[NetworkManager] OnDisconnectedFromServer: {reason}");
    }

    public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
    {
        Debug.LogError($"[NetworkManager] OnConnectFailed: {reason}");
    }

    // Unused callbacks required by the interface — no-ops.
    public void OnInput(NetworkRunner runner, NetworkInput input) { }
    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
    public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
    public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }
    public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
    public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }
    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data) { }
    public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }
    public void OnSceneLoadDone(NetworkRunner runner) { }
    public void OnSceneLoadStart(NetworkRunner runner) { }
    public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
}
