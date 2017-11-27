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
				obj.transform.LookAt(new Vector3(0, obj.transform.position.y, 0));
				
				//.GetComponent<MeshRenderer>().material.SetTexture(0, taxiTextures[i]);
                city.players.Add(obj.transform);

				// Pointer
                GameObject arrow = Instantiate(arrowPrefab, city.spawnPositions[i], Quaternion.identity);
				arrow.layer = LayerMask.NameToLayer("Camera " + (i+1).ToString());
                arrow.GetComponent<PointAt>().parent = obj.transform;
                obj.GetComponent<Objective>().arrow = arrow.GetComponent<PointAt>();
                arrow.GetComponent<PointAt>().objective = obj.GetComponent<Objective>();

				// Camera
                GameObject cam = Instantiate(cameraPrefab, city.spawnPositions[i] + (Vector3.back * 2), Quaternion.identity);
				Camera camera = cam.GetComponent<Camera>();
                cams.Add(camera);
				RPGCamera rpg = cam.GetComponent<RPGCamera>();
				rpg.Target = obj.transform;
				switch(i){
					case 0:
						camera.cullingMask = LayerMask.GetMask("Default", "Camera 1", "UI", "Water", "TransparentFX", "Ignore Raycast");
						break;
					case 1:
						camera.cullingMask = LayerMask.GetMask("Default", "Camera 2", "UI", "Water", "TransparentFX", "Ignore Raycast");
						break;
					case 2:
						camera.cullingMask = LayerMask.GetMask("Default", "Camera 3", "UI", "Water", "TransparentFX", "Ignore Raycast");
						break;
					case 3:
						camera.cullingMask = LayerMask.GetMask("Default", "Camera 4", "UI", "Water", "TransparentFX", "Ignore Raycast");
						break;
				}

				// Fuel and player canvas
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
