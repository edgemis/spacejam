using UnityEngine;
using UnityEngine.UI;


public class FillBar : MonoBehaviour
{
    [SerializeField]
    protected Transform bar;
    [SerializeField]
    private Image mask;
    [SerializeField]
    private Image fill;

    public void SetFill(float current, float max)
    {
        var newFill = Mathf.Clamp(current / max, 0.0f, 1f);
        mask.fillAmount = newFill;
    }
}
