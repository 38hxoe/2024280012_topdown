using UnityEngine;

public class MedicalBoxReceiver : MonoBehaviour
{
    public Inventory inventory;
    public GameObject medicalBoxObject;

    public void GetMedicalBox()
    {

        if (medicalBoxObject != null)
        {
            Destroy(medicalBoxObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}