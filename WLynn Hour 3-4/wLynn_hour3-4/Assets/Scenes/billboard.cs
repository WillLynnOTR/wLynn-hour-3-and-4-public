using System.Collections;
using System.Collections.Generic;
using UnityEditor.UI;
using UnityEngine;

public class billboard : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject player;
    void Start()
    {
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.LookAt(player.transform.position);
        this.transform.Rotate(90, this.transform.rotation.y, this.transform.rotation.z);
    }
}
