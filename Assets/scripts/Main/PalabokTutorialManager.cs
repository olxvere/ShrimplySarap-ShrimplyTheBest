using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PalabokTutorialManager : MonoBehaviour
{
    [Header("Dish Display")]
    public Image containerImage;
    public Sprite containerSprite;
    public Sprite[] ingredientSprites;

    [Header("Buttons")]
    public Button noodles;
    public Button sauce;
    public Button chicharon;
    public Button eggs;
    public Button shrimp;
    public Button greenOnion;

    private Button[] stepButtons;
    private int currentStep = 0;

    private Color normalColor = Color.white;
    private Color inactiveColor = new Color(0.5f, 0.5f, 0.5f, 1);

    void Start()
    {
        containerImage.sprite = containerSprite;

        stepButtons = new Button[] { noodles, sauce, chicharon, eggs, shrimp, greenOnion };

        for (int i = 0; i < stepButtons.Length; i++)
        {
            stepButtons[i].interactable = (i == 0);
            stepButtons[i].image.color = (i == 0) ? normalColor : inactiveColor;
        }
    }

    public void OnAddIngredient(int stepIndex)
    {
        if (stepIndex != currentStep) return;

        containerImage.sprite = ingredientSprites[currentStep];
        stepButtons[stepIndex].interactable = false;
        stepButtons[stepIndex].image.color = inactiveColor;

        currentStep++;

        if (currentStep < stepButtons.Length)
        {
            stepButtons[currentStep].interactable = true;
            stepButtons[currentStep].image.color = normalColor;
        }
        else
        {
            // Directly load the Final scene
            SceneManager.LoadScene("Final");
        }
    }
}
