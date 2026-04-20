using UnityEngine;

public class AnotherObject : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            Debug.Log($"PersistentObject.staticPublicDebugText = {PersistentObject.staticPublicDebugText}");
        }
        else if (Input.GetKeyDown(KeyCode.B))//เรียกใช้ static variable
        {
            PersistentObject.staticPublicDebugText = "B";
            
        }
        else if (Input.GetKeyDown(KeyCode.C))//เรียกใช้ method static 
        {
            PersistentObject.SetStaticPrivateText("C");
        }
        else if (Input.GetKeyDown(KeyCode.D))//เรียกใช้ Instant method
        {
            var go = GameObject.Find("PersistentObject");
            var p = go.GetComponent<PersistentObject>();
            p.SetInstancePrivateText("D");
        }
        else if (Input.GetKeyDown(KeyCode.E))
        {
            PersistentObject.GetInstance().SetInstancePrivateText("D");
        }
    }
}
