using Fusion;
using Fusion.Sockets;
using System.Collections.Generic;
using UnityEngine;
using System;

public class NetworkManager : MonoBehaviour, INetworkRunnerCallbacks
{
    public NetworkRunner runnerPrefab;
    public NetworkObject playerPrefab;

    private NetworkRunner runner;
    private int _spawnIndex = 0;
private Vector3[] _spawnPoints = {
    new Vector3(10f, 1f, 10f),
    new Vector3(-10f, 1f, 10f),
    new Vector3(10f, 1f, -10f),
    new Vector3(-10f, 1f, -10f)
};  
    void OnGUI()
    {
        if (runner != null) return;

        if (GUI.Button(new Rect(10, 10, 200, 50), "Host Game"))
            StartGame(GameMode.Host);

        if (GUI.Button(new Rect(10, 70, 200, 50), "Join Game"))
            StartGame(GameMode.Client);
    }

async void StartGame(GameMode mode)
{
    runner = gameObject.AddComponent<NetworkRunner>();
    runner.ProvideInput = true;

#if UNITY_WEBGL
    mode = GameMode.Shared;
#endif

    var result = await runner.StartGame(new StartGameArgs()
    {
        GameMode = mode,
        SessionName = "GorillRush",
        Scene = SceneRef.FromIndex(0),
        SceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>()
    });

    if (result.Ok)
        Debug.Log("Game started OK");
    else
        Debug.LogError($"StartGame failed: {result.ShutdownReason}");
}

    // public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    // {
    //     if (runner.IsServer)
    //     {
    //         // Vector3 spawnPos = new Vector3(Random.Range(-3f, 3f), 2f, Random.Range(-3f, 3f));
    //         // Vector3 spawnPos = new Vector3(UnityEngine.Random.Range(-3f, 3f), 2f, UnityEngine.Random.Range(-3f, 3f));
    //         Vector3 spawnPos = new Vector3(UnityEngine.Random.Range(-15f, 15f), 2f, UnityEngine.Random.Range(-15f, 15f));
    //         runner.Spawn(playerPrefab, spawnPos, Quaternion.identity, player);
    //     }
    // }
public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
{
    if (player == runner.LocalPlayer) // spawn only yourself
    {
        Vector3 spawnPos = _spawnPoints[UnityEngine.Random.Range(0, _spawnPoints.Length)];
        var netObj = runner.Spawn(playerPrefab, spawnPos, Quaternion.identity, player);

        if (runner.IsSharedModeMasterClient)
        {
            netObj.GetComponent<PlayerTag>().IsIt = true;
        }
    }
}
    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player) { }
    // public void OnInput(NetworkRunner runner, NetworkInput input) { }
public void OnInput(NetworkRunner runner, NetworkInput input)
{
    Camera cam = Camera.main;
    Vector3 forward = cam.transform.forward;
    Vector3 right = cam.transform.right;
    forward.y = 0f; right.y = 0f;
    forward.Normalize(); right.Normalize();

    input.Set(new NetworkInputData
    {
        moveInput  = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")),
        pushLeft   = Input.GetKeyDown(KeyCode.Q),
        pushRight  = Input.GetKeyDown(KeyCode.E),
        camForward = forward,
        camRight   = right
    });
}
    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
    public void OnShutdown(NetworkRunner runner, ShutdownReason reason) { }
    public void OnConnectedToServer(NetworkRunner runner) { }
    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }
    public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
    public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }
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