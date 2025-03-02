using UnityEngine;

namespace Core.MVC.UICamera
{
    public class UICameraView : MonoBehaviour
    {
        [field:SerializeField] public Camera Camera { get;private set; }
    }
}
