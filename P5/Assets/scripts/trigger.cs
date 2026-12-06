using UnityEngine;

public class trigger : MonoBehaviour{

    public LoopManager loopManager;
    public int toyIndex;

    private void OnTriggerEnter(Collider other){

        if (other.GetComponentInParent<PlayerMovement>() != null){

            Debug.Log("Touched toy: " + gameObject.name);
            loopManager.CheckToy(toyIndex);
        }
    }
}