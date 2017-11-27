using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XInputDotNetPure; // Required in C#

public class PlayerInstantiaterForMenu : MonoBehaviour {

	public GameObject playerPrefab;
    public GameObject cameraPrefab;
    public GameObject arrowPrefab;

	public Texture[] taxiTextures;

	private PlayerOptIn playersOptedIn;

	// Use this for initialization
	void Start () {
		playersOptedIn = FindObjectOfType<PlayerOptIn> ();
        City city = FindObjectOfType<City>();
        CameraSplitter camSplit = GetComponent<CameraSplitter>();
        List<Camera> cams = new List<Camera>();

        int amount = 0;

		Debug.Log (playersOptedIn.GetAmountOfPlayers ());

		for(int i = 0; i < playersOptedIn.GetAmountOfPlayers () ; i++){
			GamePadState state = GamePad.GetState((PlayerIndex)i);

			if(state.IsConnected || i==0)
            {
                GameObject obj = Instantiate(playerPrefab, city.spawnPositions[i], Quaternion.identity);
				obj.GetComponent<PlayerInput>().playerIndex = (PlayerIndex)i;
				obj.transform.GetChild(0).GetComponent<MeshRenderer>().material.SetTexture("_MainTex", taxiTextures[i]);
				
				//.GetComponent<MeshRenderer>().material.SetTexture(0, taxiTextures[i]);
                city.players.Add(obj.transform);

                GameObject arw = Instantiate(arrowPrefab, city.spawnPositions[i], Quaternion.identity);
                arw.GetComponent<PointAt>().parent = obj.transform;
                obj.GetComponent<Objective>().arrow = arw.GetComponent<PointAt>();
                arw.GetComponent<PointAt>().objective = obj.GetComponent<Objective>();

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
