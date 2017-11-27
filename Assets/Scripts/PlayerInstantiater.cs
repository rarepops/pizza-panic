using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XInputDotNetPure; // Required in C#
using UnityEngine.UI;

public class PlayerInstantiater : MonoBehaviour {

	public GameObject playerPrefab;
    public GameObject cameraPrefab;
    public GameObject arrowPrefab;
	public GameObject playerCanvas;

	public Texture[] taxiTextures;

	public bool startedThroughMenu = false;

	// Use this for initialization
	void Start () {
        City city = FindObjectOfType<City>();
        CameraSplitter camSplit = GetComponent<CameraSplitter>();
        List<Camera> cams = new List<Camera>();

        int amount = 0;

		int amountOfPlayers = 4;
		if(startedThroughMenu){ amountOfPlayers = FindObjectOfType<PlayerOptIn> ().GetAmountOfPlayers (); Debug.Log ("Started through menu."); }

		for(int i = 0; i < amountOfPlayers ; i++){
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

				Canvas canvas = Instantiate(playerCanvas).GetComponent<Canvas>();
				canvas.worldCamera = cam.GetComponent<Camera>();
				canvas.planeDistance = 0.5f;
				obj.GetComponent<Vehicle>().fuelMeter = canvas.transform.Find("Fuelmeter").GetComponent<Image>();
                obj.GetComponent<Vehicle>().stripes = canvas.transform.Find("Stripes").GetComponent<Image>();

                amount++;
			}
		}

        camSplit.cameras = cams.ToArray();
        camSplit.ConfigureCameras(amount);
	}
}
