using TMPro;
using UnityEngine;

public class UIFigureInfoComponent : MonoBehaviour
{
    [SerializeField] private TMP_Text figureNameText;
    [SerializeField] private TMP_Text figureDescriptionText;

    public void SetFigure(FigureComponent figure)
    {
        figureNameText.text = figure.GetFigureName();
        figureDescriptionText.text = figure.GetFigureDescription();
    }
}
