using UnityEngine;

public class RotateItem : MonoBehaviour 
{
    // Esta función se ejecuta en cada fotograma
    void Update() 
    {
        // Rota el objeto 100 grados por segundo en el eje Y
        transform.Rotate(new Vector3(0, 100, 0) * Time.deltaTime);
    }
}