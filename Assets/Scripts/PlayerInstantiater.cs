using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XInputDotNetPure; // Required in C#

public class PlayerInstantiater : MonoBehaviour {

	public GameObject playerPrefab;
    public GameObject cameraPrefab;

	// Use this for initialization
	void Start () {
        City city = FindObjectOfType<City>();
        CameraSplitter camSplit = GetComponent<CameraSplitter>();

        List<Camera> cams = new List<Camera>();

        int amount = 0;
		for(int i = 0; i < 4; i++){
			GamePadState state = GamePad.GetState((PlayerIndex)i);

			if(state.IsConnected || i==0)
            {
                GameObject obj = Instantiate(playerPrefab, city.spawnPositions[i], Quaternion.identity);
				obj.GetComponent<PlayerInput>().playerIndex = (PlayerIndex)i;
                city.players.Add(obj.transform);

                GameObject cam = Instantiate(cameraPrefab, city.spawnPositions[i] + (Vector3.back * 2), Quaternion.identity);
                cams.Add(cam.GetComponent<Camera>());
				RPGCamera rpg = cam.GetComponent<RPGCamera>();
				rpg.Target = obj.transform;

                amount++;
			}
		}

        camSplit.cameras = cams.ToArray();
        camSplit.ConfigureCameras(amount);
	}
}
