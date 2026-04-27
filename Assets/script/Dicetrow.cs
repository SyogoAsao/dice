using UnityEngine;
using UnityEngine.InputSystem;

public class Dicetrow : MonoBehaviour
{
    public GameObject prefab;
    private int rotateX;
    private int rotateY;
    private int rotateZ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            rotateX = Random.Range(0, 360);
            rotateY = Random.Range(0, 360);
            rotateZ = Random.Range(0, 360);
            GameObject dice = GameObject.Instantiate(prefab) as GameObject;
            dice.transform.position = new Vector3(8, 8, 0);
            dice.GetComponent<Rigidbody>().AddForce(-transform.right * 300);
            dice.transform.Rotate(rotateX, rotateY, rotateZ);
        }
    }
}
