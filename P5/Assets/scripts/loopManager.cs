using UnityEngine;
using TMPro;


public class LoopManager : MonoBehaviour{

    public GameObject player;
    public Transform spawnPoint;

    public GameObject[] normalToys;
    public GameObject[] anomalyToys;

    public TMP_Text loopText;
    public AudioSource soundSource;
    public AudioClip loopSound;
    public GameObject winText;

    private int currentLoop = 0;
    private bool gameFinished = false;

    void Start(){
        UpdateLoop();
    }

    void UpdateLoop(){

        for (int i = 0; i < normalToys.Length; i++){

            normalToys[i].SetActive(i != currentLoop);
            anomalyToys[i].SetActive(i == currentLoop);
        }

loopText.text = currentLoop.ToString();
    }

    public void CheckToy(int toyIndex){

        if (gameFinished){
            return;
        }

        if (toyIndex == currentLoop){
                soundSource.PlayOneShot(loopSound);

            currentLoop++;
            if (currentLoop >= anomalyToys.Length){

                gameFinished = true;

                foreach (GameObject toy in anomalyToys){
                    toy.SetActive(false);
                }

                foreach (GameObject toy in normalToys){
                    toy.SetActive(true);
                }
              loopText.text = currentLoop.ToString();
winText.SetActive(true);
return;
            }
            UpdateLoop();
        }
        ResetPlayer();
    }

    void ResetPlayer(){
        CharacterController controller = player.GetComponent<CharacterController>();

        controller.enabled = false;
        player.transform.position = spawnPoint.position;
        player.transform.rotation = spawnPoint.rotation;
        controller.enabled = true;
    }
}