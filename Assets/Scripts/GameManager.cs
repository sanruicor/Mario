using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.ReorderableList.Element_Adder_Menu;
using UnityEditor.Timeline;
using UnityEngine;

public class GameManager : MonoBehaviour {
    public static GameManager instance;
    [SerializeField]private Transform leftSpawnPoint;
    [SerializeField]private Transform rightSpawnPoint;
    [SerializeField]private GameObject turtlePrefab;
    [SerializeField]private GameObject marioPrefab;
    private int lifesLeft = 3;
    private List<SpawnData> spawnPlan = new List<SpawnData>();

    void Awake() {
        instance = this;
    }

    
    void Start() {
        // Definimos el plan de spawn de las tortugas, indicando el lado por el que aparecerán y el intervalo de tiempo entre cada spawn
        spawnPlan.Add(new SpawnData(SpawnPosition.Right, 1.5f));
        spawnPlan.Add(new SpawnData(SpawnPosition.Left, 2f));
        spawnPlan.Add(new SpawnData(SpawnPosition.Right, 2.5f));
        spawnPlan.Add(new SpawnData(SpawnPosition.Left, 2f));

        StartCoroutine(SpawnTurtleCorrutine());
    }

    void Update()
    {
        
    }

    public void MarioDied() {
        lifesLeft--;
        Camera.main.GetComponent<CameraController>().PlayerTransform =  null;
        if(lifesLeft > 0) {
            Invoke(nameof(SpawnMario), 5f);
        }
    }

    private void SpawnMario() {
        // Instanciamos a Mario en la posición de spawn, le damos inmunidad temporal y asignamos su transform a la cámara para que esta lo siga
        GameObject marioGO = Instantiate (marioPrefab, new Vector3(0, 6, 0), Quaternion.identity);
        // Le damos inmunidad temporal a Mario para que no muera inmediatamente al aparecer
        marioGO.GetComponent<MarioController>().StartInmunity();
        //Asignamos el transform de Mario a la cámara para que esta lo siga
        Camera.main.GetComponent<CameraController>().PlayerTransform = marioGO.transform;
    }

    private IEnumerator SpawnTurtleCorrutine()  {
        // Recorremos el plan de spawn, esperando el intervalo de tiempo indicado entre cada spawn e instanciando la tortuga por el lado indicado
        foreach(SpawnData sp in spawnPlan) {
            yield return new WaitForSeconds(sp.spawnInterval);
            if(sp.position == SpawnPosition.Left) {
                Instantiate(turtlePrefab, leftSpawnPoint.position, Quaternion.identity);
            } else {
                Instantiate(turtlePrefab, rightSpawnPoint.position, Quaternion.identity);
            }
        }        
    }

    enum SpawnPosition {Left, Right};

    struct SpawnData {
        public SpawnData(SpawnPosition sp, float interval) {
            this.position = sp;
            this.spawnInterval = interval;
        }
        public SpawnPosition position;
        public float spawnInterval;
    }
}
