using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public static PlayerSpawner instance; 

    public GameObject playerPrefab;
    GameObject playerInstance;
    public int numLives = 4;
    float respawnTimer;

    public int score = 0; 
    
    // --- TAMBAHAN UNTUK LEVEL ---
    public int currentLevel = 1;

    void Awake() 
    {
        if (instance == null) {
            instance = this;
        }
    }

    void Start() {
        SpawnPlayer();
    }

    void SpawnPlayer(){
        numLives--;
        playerInstance = (GameObject)Instantiate(playerPrefab, transform.position, Quaternion.identity);
    }

    void Update() {
        // Cek apakah player hancur untuk respawn
        if(playerInstance == null && numLives > 0) {
            respawnTimer -= Time.deltaTime;
            if(respawnTimer <=0) {
                SpawnPlayer();
            }
        }

        // --- TAMBAHAN: Selalu cek score untuk naik level ---
        CheckLevelProgress();
    }

    // Fungsi untuk mengatur ambang batas score tiap level
    void CheckLevelProgress()
    {
        // Jika score mencapai 150 dan masih di level 2, naik ke Level 3
        if (score >= 150 && currentLevel == 2) {
            currentLevel = 3;
            Debug.Log("Naik ke Level 3!");
        } 
        // Jika score mencapai 50 dan masih di level 1, naik ke Level 2
        else if (score >= 50 && currentLevel == 1) {
            currentLevel = 2;
            Debug.Log("Naik ke Level 2!");
        }
    }

    void OnGUI(){
        if(numLives > 0 || playerInstance != null){
            GUI.Label( new Rect(10, 10, 100, 30), "Lives: " + numLives);
            GUI.Label( new Rect(10, 30, 100, 30), "Score: " + score); 
            // --- TAMBAHAN: Tampilkan teks Level ---
            GUI.Label( new Rect(10, 50, 100, 30), "LEVEL: " + currentLevel); 
        }
        else
        {
            GUI.Label( new Rect(Screen.width/2 - 50, Screen.height/2 - 25, 100, 50), "Game Over!");
            GUI.Label( new Rect(Screen.width/2 - 50, Screen.height/2, 150, 50), "Final Score: " + score); 
        } 
    }
}