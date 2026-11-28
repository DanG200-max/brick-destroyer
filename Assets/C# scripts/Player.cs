using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Transform leftWall;
    public Transform rightWall;
    private int speed=10;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButton(0)){
        var mousePos=Input.mousePosition;        
        mousePos.z=Camera.main.nearClipPlane;
        var worldMousePos=Camera.main.ScreenToWorldPoint(mousePos);
        var rEdgeX=rightWall.transform.position.x-rightWall.localScale.x/2;
        var lEdgeX=leftWall.transform.position.x+leftWall.localScale.x/2;
        var rBounderyx=rEdgeX-transform.localScale.x/2;
        var lBoundery=lEdgeX+transform.localScale.x/2;
        var targetX=worldMousePos.x*speed;
        var clampedX=Mathf.Clamp(targetX,lBoundery,rBounderyx);

        transform.position=new Vector3(
        clampedX,
        transform.position.y,
        transform.position.z);}
       }
}