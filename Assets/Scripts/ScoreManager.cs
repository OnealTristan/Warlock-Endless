using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public Text scoreText;
    private float score;
    [SerializeField] private CameraMovement cameraMovement;

    private int lastMilestone = 0;

    // Update is called once per frame
    void Update()
    {
         if (GameObject.FindGameObjectWithTag("Player") != null) {
            score += 1 * Time.deltaTime;
            scoreText.text = ((int)score).ToString();

			int currentMilestone = Mathf.FloorToInt(score / 5);

			if (currentMilestone > lastMilestone) {
                cameraMovement.cameraSpeed += cameraMovement.speedIncrement;
                lastMilestone = currentMilestone;
            }
        }
    }
}
