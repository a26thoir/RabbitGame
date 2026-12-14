using UnityEngine;
using UnityEngine.EventSystems;

public class CursorAnimatorscript : MonoBehaviour, IPointerEnterHandler,
IPointerExitHandler
{

    [SerializeField] private string animclipname;
    
    private Animator anim;

    [SerializeField] private GameObject obGameObject;
    

    public void OnPointerExit(PointerEventData eventData)
    {
        anim = obGameObject.GetComponent<Animator>();
        anim.ResetTrigger(animclipname);
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        anim = obGameObject.GetComponent<Animator>();
        anim.SetTrigger(animclipname);
    }
}
