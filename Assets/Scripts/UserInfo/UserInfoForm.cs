using TMPro;
using UnityEngine;

// Goes on the User Info screen (UserInfoCanvas). The screen's Continue/Start
// button calls OnContinuePressed(). If the Bronco ID is any 9-digit number, it
// is stored in UserSession and the menu moves on to the next screen
// (Schematic Select). Otherwise an error message shows and the screen stays.
//
// Text can come from the VR keyboard or a desktop keyboard: this script only
// reads the input fields' text, so it works with either.
public class UserInfoForm : MonoBehaviour
{
    public const int BroncoIdLength = 9;

    [Header("Input fields")]
    [Tooltip("Optional. Only read if the field is visible.")]
    [SerializeField] private TMP_InputField nameField;
    [SerializeField] private TMP_InputField idField;

    [Header("Screens")]
    [Tooltip("The screen to hide when the info is valid (this User Info canvas).")]
    [SerializeField] private GameObject currentScreen;
    [Tooltip("The screen to show when the info is valid (Schematic Select).")]
    [SerializeField] private GameObject nextScreen;

    [Header("Optional")]
    [Tooltip("Text that shows what is wrong. If left empty, a red text is created next to the Start button at runtime.")]
    [SerializeField] private TMP_Text errorText;

    private void Awake()
    {
        if (errorText == null)
            errorText = CreateErrorText();
    }

    private void OnEnable()
    {
        ShowError(string.Empty);
    }

    // Hook this to the Continue/Start button's On Click ().
    public void OnContinuePressed()
    {
        // The name field is optional (hidden on the screen for now).
        string userName = nameField != null && nameField.gameObject.activeInHierarchy
            ? nameField.text.Trim()
            : string.Empty;
        string studentId = idField != null ? idField.text.Trim() : string.Empty;

        string error = Validate(studentId);
        if (error != null)
        {
            ShowError(error);
            Debug.Log("[UserInfoForm] Blocked: " + error);
            return;
        }

        ShowError(string.Empty);
        UserSession.SetUser(userName, studentId);
        Debug.Log($"[UserInfoForm] Signed in with Bronco ID {studentId}");

        if (currentScreen != null) currentScreen.SetActive(false);
        if (nextScreen != null) nextScreen.SetActive(true);
    }

    // Checks the input (REQ-F-02). Returns null when valid, otherwise a short
    // message for the student. Any 9-digit number is accepted, because there
    // is no list of real Bronco IDs to check against. The name is optional.
    // Static so it can be tested without a scene.
    public static string Validate(string studentId)
    {
        studentId = studentId == null ? string.Empty : studentId.Trim();

        if (studentId.Length == 0)
            return "Please enter your Bronco ID.";

        foreach (char c in studentId)
        {
            if (c < '0' || c > '9')
                return "Your Bronco ID can only contain numbers.";
        }

        if (studentId.Length != BroncoIdLength)
            return $"Your Bronco ID must be exactly {BroncoIdLength} digits.";

        return null;
    }

    private void ShowError(string message)
    {
        if (errorText != null)
        {
            errorText.text = message;
            errorText.gameObject.SetActive(!string.IsNullOrEmpty(message));
        }
        else if (!string.IsNullOrEmpty(message))
        {
            Debug.LogWarning("[UserInfoForm] " + message);
        }
    }

    // Builds a small red text below the ID field, left of the Start button,
    // so the error shows without anyone editing the scene by hand.
    private TMP_Text CreateErrorText()
    {
        Transform parent = idField != null ? idField.transform.parent : null;
        if (parent == null)
            return null;

        var go = new GameObject("ErrorText", typeof(RectTransform));
        go.transform.SetParent(parent, false);

        var rect = (RectTransform)go.transform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(12.8f, 40f);
        rect.sizeDelta = new Vector2(100f, 30f);

        var text = go.AddComponent<TextMeshProUGUI>();
        text.fontSize = 8;
        text.color = new Color(1f, 0.35f, 0.35f);
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        go.SetActive(false);
        return text;
    }
}
