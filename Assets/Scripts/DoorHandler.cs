using System.Collections.Generic;
using UnityEngine;

public class DoorHandler : MonoBehaviour
{
    public SceneData sceneData;
    public Dictionary<string, Door> doors = new Dictionary<string, Door>();
    public SceneHandler sceneHandler;
    public CharacterController playerController;
    public ZombieHandler zombies;
    public ItemHandler items;

    private bool changingScene = false;
    private string destination;
    private float startedTransition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (Transform t in transform)
        {
            doors.Add(t.GetComponent<Door>().Destination, t.GetComponent<Door>());
        }

        if (!sceneHandler.lastScene.Equals(sceneHandler.currentScene) && doors.ContainsKey(sceneHandler.lastScene)) {
            playerController.transform.position = doors[sceneHandler.lastScene].transform.position;
            playerController.SetCameraPosition(playerController.transform.position);
        }
    }

    public void Enter(string destination)
    {
        this.destination = destination;
        changingScene = true;
        startedTransition = Time.time;
        zombies.SaveToScene();
        items.SaveToScene();
        playerController.ChangeScene();
    }

    // Update is called once per frame
    void Update()
    {
        if (changingScene && Time.time - startedTransition > 1)
        {
            sceneHandler.lastScene = sceneHandler.currentScene;
            sceneHandler.currentScene = destination;
            sceneHandler.ChangeScene(destination);
        }
    }
}