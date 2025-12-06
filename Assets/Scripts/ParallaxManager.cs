using System;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxManager : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private GameObject[] backgrounds;
    [SerializeField] private float[] panScales;
    [SerializeField] private float[] startYOffsets;
    [SerializeField] private float uvPanSpeed = 0.05f;
    private List<Material> materials = new List<Material>();
    private float cameraStartY;
    private int panScaleID;
    private int cameraPosID;

    private void Start()
    {
        panScaleID = Shader.PropertyToID("_PanScale");
        cameraPosID = Shader.PropertyToID("_CameraXPos");
        
        cameraStartY = mainCamera.transform.position.y;

        foreach (GameObject background in backgrounds)
            materials.Add(background.GetComponent<SpriteRenderer>().material);
        
        for (int i = 0; i < materials.Count; i++)
            materials[i].SetFloat(panScaleID, panScales[i]);
    }
    
    private void Update()
    {
        for (int i = 0; i < materials.Count; i++)
        {
            materials[i].SetFloat(cameraPosID, mainCamera.transform.position.x * uvPanSpeed);
            float yPos = mainCamera.transform.position.y - cameraStartY - startYOffsets[i];
            backgrounds[i].transform.localPosition = new Vector3(0, -yPos * panScales[i], 0);
        }
    }
    
    
}


