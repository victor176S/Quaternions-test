using System;
using Unity.Mathematics;
using UnityEngine;

public class QuaternionesPrueba : MonoBehaviour
{

    public Vector3 Quaternion;

    public float w;

    public bool HumanizedAnglesActive;

    public Vector3 HumanizedAngles, normalAngles;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        /*para que un cuaternion funcione correctamente, la suma de los cuadrados (potencias elevadas a 2) de x,y,z y w 
        tiene que ser 1

        las rotaciones que hace son LOCALES lo que quiere decir que son sobre los propios ejes del objeto,
        que puede cambiar dependiendo de los ángulos en los que esté dispuesto
        
        si por ejemplo X fuera igual a 1, la cara Z positiva (hacia donde apunta la flecha azul en el editor)
        miraría hacia el eje Z- global, debido a que el cubo a girado 180 grados sobre su propio eje X
        (se pondrá la Z mirando boca abajo
        
        para girar una cierta cantidad de grados especificos en un eje, hay que usar la W
        
        si por ejemplo asignas 0.5f en X y 0.5f en W, girará 90 grados sobre su eje X*/

        this.gameObject.transform.rotation = new Quaternion (Quaternion.x, Quaternion.y, Quaternion.z, w);

        //1,5708 son 90 grados

        //this.gameObject.transform.rotation = quaternion.Euler(Quaternion);

        if (HumanizedAnglesActive)
        {
            this.gameObject.transform.rotation = quaternion.Euler(HumanizedAngles / 57.295645530939648586707410236822f);
        }

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            HumanizedAngles.y += 45; 
        }
    }
}
