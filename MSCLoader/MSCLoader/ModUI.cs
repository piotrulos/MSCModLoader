#if !Mini
using Newtonsoft.Json;
#endif
using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MSCLoader;

internal class MSCLCanvasManager : MonoBehaviour
{
    private bool isApplicationQuitting = false;
    private Canvas canvas;

    void Start()
    {
        gameObject.name = gameObject.name.Replace("(Clone)", " " + Guid.NewGuid().ToString("n").Substring(0, 8));
        canvas = GetComponent<Canvas>();
    }
#if !Mini
    void FixedUpdate()
    {
        if (!canvas.enabled) canvas.enabled = true;
    }
    void OnDisable()
    {
        if (isApplicationQuitting) return;
        ModLoader.mscloaderGameObject?.GetComponent<MSCLoaderCore>().HandleCanv(gameObject);
    }
    void OnApplicationQuit()
    {
        isApplicationQuitting = true;
    }
#endif
}
#if !Mini
/// <summary>
/// MsgBoxBtn class
/// </summary>
public class MsgBoxBtn
{
    internal Action IfClicked = null;
    internal Button button;
    internal Transform transform;
    internal bool noDestroy;

    internal MsgBoxBtn(Action ifClicked, Button btn, bool noClosing)
    {
        IfClicked = ifClicked;
        button = btn;
        transform = btn.transform;
        noDestroy = noClosing;
    }
}
/// <summary>
/// UI elements like creating Message Boxes
/// </summary>
public class ModUI
{
#if MSC
    /// <summary>
    /// Default Background Color for UI elements
    /// </summary>
    public static Color DefaultBackgroundColor => new Color32(95, 34, 18, 255);
    
    /// <summary>
    /// Default Text Color for UI Elements
    /// </summary>
    public static Color DefaultTextColor => new Color32(236, 229, 2, 255);
#elif MWC

    /// <summary>
    /// Default Background Color for UI elements
    /// </summary>
    public static Color DefaultBackgroundColor => new Color32(18, 76, 101, 255);
    
    /// <summary>
    /// Default Text Color for UI Elements
    /// </summary>
    public static Color DefaultTextColor => new Color32(0, 234, 255, 255);
#endif

    internal static MessageBoxesCanvas messageBoxCv;
    internal static PopupController popupSettingController;
    internal static GameObject canvasPrefab;
    internal static MSCLoaderCanvasLoading loadingCanvas;
    private static GameObject msclCanv;

    internal static void PrepareDefaultCanvas()
    {
        msclCanv = CreateCanvas("MSCLoader Canvas", true);
        msclCanv.AddComponent<MSCLCanvasManager>();

        //create EventSystem
        GameObject evSys = new GameObject();
        evSys.name = "EventSystem";
        evSys.AddComponent<EventSystem>();
        evSys.AddComponent<StandaloneInputModule>();
        GameObject.DontDestroyOnLoad(evSys);
    }

    /// <summary>
    /// Create Canvas for your UI.
    /// </summary>
    /// <param name="name">Name for your canvas</param>
    /// <param name="dontDestroyOnLoad">Add dont destroy on load flag (optional)</param>
    /// <returns>Created canvas as GameObject</returns>
    public static GameObject CreateCanvas(string name, bool dontDestroyOnLoad = false)
    {
        GameObject go = GameObject.Instantiate(canvasPrefab);
        go.name = name;
        if (dontDestroyOnLoad)
            GameObject.DontDestroyOnLoad(go);
        return go;
    }

    internal static GameObject GetCanvas(byte type)
    {
        return msclCanv;
    }
#if MSC
    /// <summary>
    /// Get UI canvas
    /// </summary>
    /// <returns>Canvas GameObject</returns>
    [Obsolete("It is recommended to create your own canvas using CreateCanvas() instead.", true)]
    public static GameObject GetCanvas() => msclCanv;
#endif

    /// <summary>
    /// Create Message Box Button for ShowCustomMessage(...);
    /// </summary>
    /// <param name="ButtonText">Text on the Button</param>
    /// <param name="ifClicked">Action if button was clicked (leave null for just closing message box)</param>
    /// <param name="noClosing">Don't close MessageBox when action is triggered</param>
    /// <returns>MsgBoxBtn</returns>
    public static MsgBoxBtn CreateMessageBoxBtn(string ButtonText, Action ifClicked = null, bool noClosing = false)
    {
        GameObject btn = GameObject.Instantiate(messageBoxCv.messageBoxBtnPrefab);
        MsgBoxBtn msgBoxBtn = new(ifClicked, btn.GetComponent<Button>(), noClosing);
        if (noClosing && ifClicked == null)
            ModConsole.Error("<b>CreateMessageBoxBtn()</b> - <b>ifClicked</b> cannot be null when <b>noClosing</b> is set to true");
        if (noClosing && ifClicked != null)
            msgBoxBtn.button.onClick.AddListener(() => { ifClicked(); });
        btn.GetComponentInChildren<Text>().text = ButtonText.ToUpper();
        return msgBoxBtn;
    }

    /// <summary>
    /// Create Message Box Button for ShowCustomMessage(...);
    /// </summary>
    /// <param name="ButtonText">Text on the Button</param>
    /// <param name="ifClicked">Action if button was clicked (leave null for just closing message box)</param>
    /// <param name="BackgroundColor">Button background color</param>
    /// <param name="TextColor">Text color</param>
    /// <param name="noClosing">Don't close MessageBox when action is triggered</param>
    /// <returns>MsgBoxBtn</returns>
    public static MsgBoxBtn CreateMessageBoxBtn(string ButtonText, Action ifClicked, Color32 BackgroundColor, Color32 TextColor, bool noClosing = false)
    {
        GameObject btn = GameObject.Instantiate(messageBoxCv.messageBoxBtnPrefab);
        MsgBoxBtn msgBoxBtn = new(ifClicked, btn.GetComponent<Button>(), noClosing);
        if (noClosing && ifClicked == null)
            ModConsole.Error("<b>CreateMessageBoxBtn()</b> - <b>ifClicked</b> cannot be null when <b>noClosing</b> is set to true");
        if (noClosing && ifClicked != null)
            msgBoxBtn.button.onClick.AddListener(() => { ifClicked(); });
        btn.GetComponentInChildren<Text>().text = ButtonText.ToUpper();
        btn.GetComponentInChildren<Text>().color = TextColor;
        btn.GetComponent<Image>().color = BackgroundColor;
        return msgBoxBtn;
    }
    /// <summary>
    /// Show Message Box with simple message
    /// </summary>
    /// <param name="message">Message content</param>
    public static void ShowMessage(string message) => ShowMessage(message, "Message");

    /// <summary>
    /// Show Message Box with simple message
    /// </summary>
    /// <param name="message">Message content</param>
    /// <param name="title">Title of message</param>
    public static void ShowMessage(string message, string title)
    {
        MsgBoxBtn[] btn = [CreateMessageBoxBtn("OK")];
        ShowCustomMessage(message, title, btn);
    }

    /// <summary>
    /// Show simple question message, and do something when user click yes.
    /// </summary>
    /// <param name="message">Message content</param>
    /// <param name="ifYes">What to do when user click yes</param>
    public static void ShowYesNoMessage(string message, Action ifYes) => ShowYesNoMessage(message, "Question", ifYes);

    /// <summary>
    /// Show simple question message, and do something when user click yes.
    /// </summary>
    /// <param name="message">Message content</param>
    /// <param name="title">Title of message</param>
    /// <param name="ifYes">What to do when user click yes</param>
    public static void ShowYesNoMessage(string message, string title, Action ifYes)
    {
        MsgBoxBtn[] btn = [CreateMessageBoxBtn("YES", ifYes), CreateMessageBoxBtn("NO")];
        ShowCustomMessage(message, title, btn);
    }

    /// <summary>
    /// Show Custom message, you can create MessageBox with custom buttons using CreateMessageBoxBtn() first
    /// </summary>
    /// <param name="message">>Message content</param>
    /// <param name="title">Title of message</param>
    /// <param name="buttons">Buttons created using CreateMessageBoxBtn()</param>
    public static void ShowCustomMessage(string message, string title, MsgBoxBtn[] buttons)
    {
        ShowCustomMessage(message, title, buttons, null);
    }
    /// <summary>
    /// Show Custom message, you can create MessageBox with custom buttons using CreateMessageBoxBtn() first
    /// </summary>
    /// <param name="message">>Message content</param>
    /// <param name="title">Title of message</param>
    /// <param name="buttons">Buttons created using CreateMessageBoxBtn()</param>
    /// <param name="buttons2">A place to add "second row" of buttons.</param>
    public static void ShowCustomMessage(string message, string title, MsgBoxBtn[] buttons, MsgBoxBtn[] buttons2)
    {
        SpawnMessageBox(message, title, buttons, buttons2, false);
    }

    /// <summary>
    /// Show Custom message, you can create MessageBox with custom buttons using CreateMessageBoxBtn() first
    /// </summary>
    /// <param name="message">>Message content</param>
    /// <param name="title">Title of message</param>
    /// <param name="scrollable">Force scrollable version</param>
    /// <param name="textAlignment">Text Alignment</param>
    /// <param name="fontSize">Content font size (default 16)</param>
    /// <param name="buttons">Buttons created using CreateMessageBoxBtn()</param>
    /// <param name="buttons2">A place to add "second row" of buttons.</param>
    public static void ShowCustomMessage(string message, string title, MsgBoxBtn[] buttons, MsgBoxBtn[] buttons2, bool scrollable, TextAlignment textAlignment = TextAlignment.Center, int fontSize = 16)
    {
        SpawnMessageBox(message, title, buttons, buttons2, scrollable, fontSize,textAlignment);
    }
    internal static void SpawnMessageBox(string message, string title, MsgBoxBtn[] buttons, MsgBoxBtn[] buttons2, bool scrollable, int fontSize = 16, TextAlignment textAlignment = TextAlignment.Center)
    {
        bool isBeggingAdPopup = false;
        if (buttons == null || buttons.Length == 0)
        {
            buttons = [CreateMessageBoxBtn("OK")];
        }
        if (message.ToLower().Contains("patreon") || message.ToLower().Contains("ko-fi") || message.ToLower().Contains("paypal") || message.ToLower().Contains("donate") || message.ToLower().Contains("donating") || message.ToLower().Contains("donation") || message.ToLower().Contains("sponsoring") || message.ToLower().Contains("discord"))
        {
            isBeggingAdPopup = true;
        }
        if (ModMenu.filterAdPopups != null && ModMenu.filterAdPopups.GetValue() && isBeggingAdPopup)
        {
            ModConsole.Print("<color=aqua>[Filtered Money Begging Ad Popup]</color> - you can change this in Main Settings of MSCLoader menu");
            Console.WriteLine($"Filtered message: {message}"); //add message to log for reference and potential false positives
            return;
        }
        GameObject mb;
        if (scrollable)
            mb = GameObject.Instantiate(messageBoxCv.messageBoxScrollablePrefab);
        else
            mb = GameObject.Instantiate(messageBoxCv.messageBoxPrefab);
        MessageBoxHelper mbh = mb.GetComponent<MessageBoxHelper>();
        mbh.messageBoxTitle.text = title.ToUpper();
        mbh.messageBoxContent.text = message;
        mbh.messageBoxContent.alignment = (TextAnchor)(textAlignment + 3);
        mbh.messageBoxContent.fontSize = fontSize;
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i].IfClicked != null)
            {
                if (!buttons[i].noDestroy)
                {
                    Action act = buttons[i].IfClicked;
                    buttons[i].button.onClick.AddListener(() => { act(); GameObject.Destroy(mb); });
                }
            }
            else
                buttons[i].button.onClick.AddListener(() => { GameObject.Destroy(mb); });
            buttons[i].transform.SetParent(mbh.btnRow1.transform, false);
        }
        MsgBoxBtn ad = null;
        if (isBeggingAdPopup)
        {
            ad = CreateMessageBoxBtn("Filter this messages", delegate { ModUI.ShowMessage($"This message box looks like ad or money begging popup.{Environment.NewLine}{Environment.NewLine}You can try to filter these messages in future{Environment.NewLine}Go to Main Settings of MSCLoader menu and enable:{Environment.NewLine}<color=yellow>Filter out money begging popups or ads</color> option.", "How to filter Money Begging Popups"); }, new Color32(0, 0, 128, 255), Color.white, true);
        }
        if (buttons2 != null)
        {
            if (buttons2.Length > 0)
            {
                ad?.transform.SetParent(mbh.btnRow2.transform, false);
                for (int i = 0; i < buttons2.Length; i++)
                {
                    if (buttons2[i].IfClicked != null)
                    {
                        if (!buttons2[i].noDestroy)
                        {
                            Action act2 = buttons2[i].IfClicked;
                            buttons2[i].button.onClick.AddListener(() => { act2(); GameObject.Destroy(mb); });
                        }
                    }
                    else
                        buttons2[i].button.onClick.AddListener(() => { GameObject.Destroy(mb); });
                    buttons2[i].transform.SetParent(mbh.btnRow2.transform, false);
                }
                mbh.btnRow2.SetActive(true);
            }
            else
            {
                if (ad != null)
                {
                    ad.transform.SetParent(mbh.btnRow2.transform, false);
                    mbh.btnRow2.SetActive(true);
                }
            }
        }
        else
        {
            if (ad != null)
            {
                ad.transform.SetParent(mbh.btnRow2.transform, false);
                mbh.btnRow2.SetActive(true);
            }
        }

        mb.transform.SetParent(messageBoxCv.transform, false);
        mb.SetActive(true);

        if (!scrollable)
        {
            mbh.convertToScrollable = delegate
            {
                GameObject.Destroy(mb);
                SpawnMessageBox(message, title, buttons, buttons2, true, fontSize, textAlignment);
            };
        }
    }

    internal static void ShowChangelogWindow(string content)
    {
        SpawnMessageBox(content, "<color=aqua>Changelog</color>", [CreateMessageBoxBtn("CLOSE", null, Color.black, Color.yellow)], null, true, textAlignment: TextAlignment.Left);
    }
    /// <summary>
    /// Create Popup Setting Window
    /// </summary>
    /// <param name="title">Window title</param>
    /// <param name="submitButtonText">Submit button text</param>
    /// <returns>PopupSetting</returns>
    public static PopupSetting CreatePopupSetting(string title, string submitButtonText) => new(title, submitButtonText);

    /// <summary>
    /// Create Popup Window
    /// </summary>
    /// <param name="title">Window title</param>
    /// <returns>PopupWindow</returns>
    public static PopupWindow CreatePopupWindow(string title) => new(title);

    /// <summary>
    /// Parse popup response by deserializing it.
    /// </summary>
    /// <typeparam name="T">Your class</typeparam>
    /// <param name="response">Popup response</param>
    /// <returns>Deserialized response</returns>
    public static T ParsePopupResponse<T>(string response) where T : new()
    {
        return JsonConvert.DeserializeObject<T>(response);
    }

    /// <summary>
    /// Check if Popup Setting Window is active (cannot create new one when active)
    /// </summary>
    public static bool isPopupSettingActive => popupSettingController.alreadyCreated;

    /// <summary>
    /// Check if Progress Bar is active (cannot create new one when active)
    /// </summary>
    public static bool isProgressBarActive => loadingCanvas.loadingProgressBarActive;

    /// <summary>
    /// Create Custom Progress Bar
    /// </summary>
    /// <param name="title">Progress bar title</param>
    /// <param name="maxValue">Max value of progress bar</param>
    /// <param name="status">Progress bar status text</param>
    public static void CreateProgressBar(string title, int maxValue, string status)
    {
        if (loadingCanvas.loadingProgressBarActive)
        {
            ModConsole.Error("CreateProgressBar(): Only one progressbar can be active at time");
            return;
        }
        loadingCanvas.SetProgressbar(title, 0, maxValue, status);
    }

    /// <summary>
    /// Update Progress Bar Setup info without creating new progress bar (title and max value)
    /// </summary>
    /// <param name="title">New progress bar title</param>
    /// <param name="maxValue">New max value</param>
    public static void UpdateProgressBarSetup(string title, int maxValue)
    {
        if (!loadingCanvas.loadingProgressBarActive) return;
        loadingCanvas.UpdateProgressbarSetup(title, maxValue);
    }

    /// <summary>
    /// Update Progress Bar values
    /// </summary>
    /// <param name="progress">Progress bar current value</param>
    /// <param name="status">Progress bar current status text</param>
    public static void UpdateProgressBar(int progress, string status)
    {
        if (!loadingCanvas.loadingProgressBarActive) return;
        loadingCanvas.UpdateProgressbar(progress, status);
    }

    /// <summary>
    /// Close Progress Bar after you are done
    /// </summary>
    public static void CloseProgressBar()
    {
        if (!loadingCanvas.loadingProgressBarActive) return;
        loadingCanvas.ToggleProgressBar(false);
    }
}

/// <summary>
/// Popup Elements
/// </summary>
public class PopupElements
{
    internal List<ModSetting> settingElements = new List<ModSetting>();

    /// <summary>
    /// Create Settings Group, you can group settings to easily toggle visibility of multiple elements or create horizontal layout group.
    /// </summary>
    /// <param name="isHorizontal">Create Horizontal Layout Group (default=false)</param>
    /// <param name="visibleByDefault">Visible by default (default=true)</param>
    /// <returns>SettingsGroupLayout</returns>
    public SettingsGroupLayout CreateGroup(bool isHorizontal = false, bool visibleByDefault = true)
    {
        SettingsGroupLayout s = new(isHorizontal, visibleByDefault);
        settingElements.Add(s);
        return s;
    }

    /// <summary>
    /// Create Settings Group, you can group settings to easily toggle visibility of multiple elements or create horizontal layout group.
    /// </summary>
    /// <param name="isHorizontal">Create Horizontal Layout Group (default=false)</param>
    /// <param name="stretchElements">Stretch child elements (like buttons) horizontally</param>
    /// <param name="elementAlignment">Alligment of child elements (when stretching is disabled)</param>
    /// <param name="visibleByDefault">Visible by default (default=true)</param>
    /// <returns>SettingsGroupLayout</returns>
    public SettingsGroupLayout CreateGroup(bool isHorizontal, bool stretchElements, TextAlignment elementAlignment, bool visibleByDefault = true) => CreateGroup(isHorizontal, stretchElements, elementAlignment, 5f, new RectOffset(0, 0, 0, 0), visibleByDefault);

    /// <summary>
    /// Create Settings Group, you can group settings to easily toggle visibility of multiple elements or create horizontal layout group.
    /// </summary>
    /// <param name="isHorizontal">Create Horizontal Layout Group (default=false)</param>
    /// <param name="stretchElements">Stretch child elements (like buttons) horizontally</param>
    /// <param name="elementAlignment">Alligment of child elements (when stretching is disabled)</param>
    /// <param name="elementSpacing">Spacing between child elements (default 5f)</param>
    /// <param name="elementPadding">Padding of child elements (default 0,0,0,0)</param>
    /// <param name="visibleByDefault">Visible by default (default=true)</param>
    /// <returns>SettingsGroupLayout</returns>
    public SettingsGroupLayout CreateGroup(bool isHorizontal, bool stretchElements, TextAlignment elementAlignment, float elementSpacing, RectOffset elementPadding,  bool visibleByDefault = true)
    {
        SettingsGroupLayout s = new(isHorizontal, visibleByDefault, stretchElements, elementAlignment, elementSpacing, elementPadding);
        settingElements.Add(s);
        return s;
    }

    /// <summary>
    /// End and close previously created group
    /// </summary>
    public void EndGroup()
    {
        ModSetting s = new(SettingsType.LayoutGroupEnd, true);
        settingElements.Add(s);
    }
    /// <summary>
    /// Add Title (doesn't return anything on confirm)
    /// Title displays in uppercase font with outline by default
    /// </summary>
    /// <param name="text">Title text</param>
    /// <param name="visibleByDefault">Should this setting be visible by default</param>
    /// <returns>SettingsTitle</returns>
    public SettingsTitle AddTitle(string text, bool visibleByDefault = true) => AddTitle(text,TextAlignment.Center, visibleByDefault);

    /// <summary>
    /// Add Title (doesn't return anything on confirm)
    /// Title displays in uppercase font with outline by default
    /// </summary>
    /// <param name="text">Title text</param>
    /// <param name="textAlignment">Text alignment (Left, Center, Right)</param>
    /// <param name="visibleByDefault">Should this setting be visible by default</param>
    /// <returns>SettingsTitle</returns>
    public SettingsTitle AddTitle(string text, TextAlignment textAlignment, bool visibleByDefault = true)
    {
        SettingsTitle s = new(text, textAlignment, visibleByDefault);
        settingElements.Add(s);
        return s;
    }

    public void AddHorizontalLine()
    {
        SettingsGroupLayout f = CreateGroup();
        f.SetChildElementPadding(new RectOffset(0, 0, 0, 1));
        f.SetBackgroundColor(Color.white);
        EndGroup();       
    }
    public void AddHorizontalStretcher()
    {
        ModSetting m = new(SettingsType.HStretcher, true);
        settingElements.Add(m);
    }
    /// <summary>
    /// Add just a text (doesn't return anything on confirm)
    /// </summary>
    /// <param name="text">Just a text (supports unity rich text)</param>
    /// <param name="visibleByDefault">Should this setting be visible by default</param>
    /// <returns>SettingsText</returns>
    public SettingsText AddText(string text, bool visibleByDefault = true) => AddText(text, TextAlignment.Left, visibleByDefault);


    /// <summary>
    /// Add just a text (doesn't return anything on confirm)
    /// </summary>
    /// <param name="text">Just a text (supports unity rich text)</param>
    /// <param name="textAlignment">Text alignment (Left, Center, Right)</param>
    /// <param name="visibleByDefault">Should this setting be visible by default</param>
    /// <returns>SettingsText</returns>
    public SettingsText AddText(string text, TextAlignment textAlignment, bool visibleByDefault = true)
    {
        SettingsText s = new SettingsText(text, textAlignment, visibleByDefault);
        settingElements.Add(s);
        return s;
    }

    /// <summary>
    /// Add button to popup menu (doesn't return anything on confirm)
    /// </summary>
    /// <param name="name">Button name</param>
    /// <param name="onClick">Do something when button is clicked</param>
    /// <param name="predefinedIcon">Add optional icon</param>
    /// <param name="visibleByDefault">Should this setting be visible by default</param>
    /// <returns>SettingsButton</returns>
    public SettingsButton AddButton(string name, Action onClick, SettingsButton.ButtonIcon predefinedIcon = SettingsButton.ButtonIcon.None, bool visibleByDefault = true) => AddButton(name, onClick, Color.black, Color.white, predefinedIcon, visibleByDefault);

    /// <summary>
    /// Add button that can execute function.
    /// </summary>
    /// <param name="name">Text on the button</param>
    /// <param name="onClick">What to do when button is clicked</param>
    /// <param name="btnColor">Button background color</param>
    /// <param name="buttonTextColor">Button text color</param>
    /// <param name="predefinedIcon">Add optional icon</param>
    /// <param name="customIcon">Custom icon (Texture2D, should be POT minimum 16x16, no bigger than 64x64)</param>
    /// <param name="visibleByDefault">Visible by default (default=true)</param>
    /// <returns>SettingsButton</returns>
    public SettingsButton AddButton(string name, Action onClick, Color btnColor, Color buttonTextColor, SettingsButton.ButtonIcon predefinedIcon = SettingsButton.ButtonIcon.None, bool visibleByDefault = true)
    {
        SettingsButton s = new SettingsButton(name, onClick, btnColor, buttonTextColor, visibleByDefault, predefinedIcon, null);
        settingElements.Add(s);
        return s;
    }

    /// <summary>
    /// Add checkbox to popup menu (bool value returns on confirm)
    /// </summary>
    /// <param name="settingID">Unique settings ID for your mod</param>
    /// <param name="name">Name of the setting</param>
    /// <param name="value">Default Value for this setting</param>
    /// <param name="onValueChanged">Do something when value is changed</param>
    /// <param name="visibleByDefault">Should this setting be visible by default</param>
    /// <returns>SettingsCheckBox</returns>
    public SettingsCheckBox AddCheckBox(string settingID, string name, bool value = false, Action onValueChanged = null, bool visibleByDefault = true)
    {
        SettingsCheckBox s = new SettingsCheckBox(settingID, name, value, onValueChanged, visibleByDefault);
        settingElements.Add(s);
        return s;
    }

    /// <summary>
    /// Add Integer Slider to popup menu (int value returns on confirm)
    /// </summary>
    /// <param name="settingID">Unique settings ID for your mod</param>
    /// <param name="name">Name of the setting</param>
    /// <param name="minValue">minimum int value</param>
    /// <param name="maxValue">maximum int value</param>
    /// <param name="value">Default Value for this setting</param>
    /// <param name="textValues">Optional text values array (array index = slider value)</param>
    /// <param name="onValueChanged">Do something when value is changed</param>
    /// <param name="visibleByDefault">Should this setting be visible by default</param>
    /// <returns>SettingsSliderInt</returns>
    public SettingsSliderInt AddSlider(string settingID, string name, int minValue, int maxValue, int value = 0, string[] textValues = null, Action onValueChanged = null, bool visibleByDefault = true)
    {

        if (textValues != null && textValues.Length <= (maxValue - minValue))
        {
            ModConsole.Error($"[<b>{settingID}</b>] AddSlider() on popup menu error: textValues array is smaller than slider range (min to max).");
        }
        SettingsSliderInt s = new SettingsSliderInt(settingID, name, value, minValue, maxValue, onValueChanged, textValues, visibleByDefault);
        settingElements.Add(s);
        return s;
    }

    /// <summary>
    /// Add Slider to popup menu (float value returns on confirm)
    /// </summary>
    /// <param name="settingID">Unique settings ID for your mod</param>
    /// <param name="name">Name of the setting</param>
    /// <param name="minValue">minimum float value</param>
    /// <param name="maxValue">maximum float value</param>
    /// <param name="value">Default Value for this setting</param>
    /// <param name="decimalPoints">Round value to number of decimal points</param>
    /// <param name="onValueChanged">Do something when value is changed</param>
    /// <param name="visibleByDefault">Should this setting be visible by default</param>
    /// <returns>SettingsSlider</returns>
    public SettingsSlider AddSlider(string settingID, string name, float minValue, float maxValue, float value = 0f, int decimalPoints = 2, Action onValueChanged = null, bool visibleByDefault = true)
    {

        if (decimalPoints < 0)
        {
            ModConsole.Error($"[<b>{settingID}</b>] AddSlider()  on popup menu error: decimalPoints cannot be negative (defaulting to 2)");
            decimalPoints = 2;
        }
        SettingsSlider s = new SettingsSlider(settingID, name, value, minValue, maxValue, onValueChanged, decimalPoints, visibleByDefault);
        settingElements.Add(s);
        return s;
    }

    /// <summary>
    /// Add TextBox where user can type any text (string value returns on confirm)
    /// </summary>
    /// <param name="settingID">Your unique settings ID</param>
    /// <param name="name">Name of text box</param>
    /// <param name="value">Default TextBox value</param>
    /// <param name="placeholderText">Placeholder text (like "Enter text...")</param>
    /// <param name="visibleByDefault">Show text box by default (default true)</param>
    /// <returns>SettingsTextBox</returns>
    public SettingsTextBox AddTextBox(string settingID, string name, string value, string placeholderText, bool visibleByDefault = true) => AddTextBox(settingID, name, value, placeholderText, InputField.ContentType.Standard, visibleByDefault);

    /// <summary>
    /// Add TextBox where user can type any text (string value returns on confirm)
    /// </summary>
    /// <param name="settingID">Your unique settings ID</param>
    /// <param name="name">Name of text box</param>
    /// <param name="value">Default TextBox value</param>
    /// <param name="placeholderText">Placeholder text (like "Enter text...")</param>
    /// <param name="contentType">InputField content type</param>
    /// <param name="visibleByDefault">Show text box by default (default true)</param>
    /// <returns>SettingsTextBox</returns>
    public SettingsTextBox AddTextBox(string settingID, string name, string value, string placeholderText, InputField.ContentType contentType, bool visibleByDefault = true)
    {
        SettingsTextBox s = new SettingsTextBox(settingID, name, value, placeholderText, contentType, visibleByDefault);
        settingElements.Add(s);
        return s;
    }

    /// <summary>
    /// Add Text Area where user can type any multiline text (string value returns on confirm)
    /// </summary>
    /// <param name="settingID">Your unique settings ID</param>
    /// <param name="name">Name of text box</param>
    /// <param name="value">Default TextBox value</param>
    /// <param name="placeholderText">Placeholder text (like "Enter text...")</param>
    /// <param name="visibleByDefault">Show text box by default (default true)</param>
    /// <returns>SettingsTextArea</returns>
    public SettingsTextArea AddTextArea(string settingID, string name, string value, string placeholderText, bool visibleByDefault = true)
    {
        SettingsTextArea s = new SettingsTextArea(settingID, name, value, placeholderText, visibleByDefault);
        settingElements.Add(s);
        return s;
    }
    /// <summary>
    /// Add DropDown List to popup menu (int [array index] value returns on confirm)
    /// </summary>
    /// <param name="settingID">unique settings ID</param>
    /// <param name="name">Name of the dropdown list</param>
    /// <param name="arrayOfItems">array of items that will be displayed in list</param>
    /// <param name="defaultSelected">default selected Index ID (default 0)</param>
    /// <param name="onValueChanged">Do something when value is changed</param>
    /// <param name="visibleByDefault">show dropdown list by default (default true)</param>    /// 
    /// <returns>SettingsDropDownList</returns>
    public SettingsDropDownList AddDropDownList(string settingID, string name, string[] arrayOfItems, int defaultSelected = 0, Action onValueChanged = null, bool visibleByDefault = true)
    {
        SettingsDropDownList s = new SettingsDropDownList(settingID, name, arrayOfItems, defaultSelected, onValueChanged, visibleByDefault);
        settingElements.Add(s);
        return s;
    }
}

/// <summary>
/// Customizable Popup Setting Window (single instance, value returns on confirm)
/// </summary>
public class PopupSetting : PopupElements
{
    internal string WindowTitle = "Popup Setting".ToUpper();
    internal string SubmitButtonText = "Confirm".ToUpper();

    internal PopupSetting(string title, string buttonText)
    {
        WindowTitle = title;
        SubmitButtonText = buttonText;
    }
    internal string ReturnJsonString()
    {
        List<string> json = new List<string>();
        foreach (ModSetting s in settingElements)
        {
            if (s.Popup_NoReturnValue) continue;
            switch (s.SettingType)
            {
                case SettingsType.CheckBox:
                    SettingsCheckBox ss = (SettingsCheckBox)s;
                    json.Add($"\"{ss.ID}\":{ss.GetValue().ToString().ToLower()}");
                    break;
                case SettingsType.Slider:
                    SettingsSlider ss2 = (SettingsSlider)s;
                    json.Add($"\"{ss2.ID}\":{ss2.GetValue()}");
                    break;
                case SettingsType.SliderInt:
                    SettingsSliderInt ss3 = (SettingsSliderInt)s;
                    json.Add($"\"{ss3.ID}\":{ss3.GetValue()}");
                    break;
                case SettingsType.TextBox:
                    SettingsTextBox ss4 = (SettingsTextBox)s;
                    json.Add($"\"{ss4.ID}\":{JsonConvert.ToString(ss4.GetValue())}");
                    break;
                case SettingsType.TextArea:
                    SettingsTextArea ss5 = (SettingsTextArea)s;
                    json.Add($"\"{ss5.ID}\":{JsonConvert.ToString(ss5.GetValue())}");
                    break;
                case SettingsType.DropDown:
                    SettingsDropDownList ss6 = (SettingsDropDownList)s;
                    json.Add($"\"{ss6.ID}\":{ss6.GetSelectedItemIndex()}");
                    break;
                default:
                    break;
            }
        }

        return $"{{{string.Join(",", [.. json])}}}";
    }
    /// <summary>
    /// Show popup setting window
    /// </summary>
    /// <param name="OnSubmit">This will be called once confirm button is pressed to submit result</param>
    /// <param name="dontCloseOnConfirm">Don't close popup window on confirm</param>
    public void ShowPopup(Action<string> OnSubmit, bool dontCloseOnConfirm = false) => ModUI.popupSettingController.CreatePopupSetting(this, OnSubmit, dontCloseOnConfirm);

    /// <summary>
    /// Close popup setting manually if you used dontCloseOnConfirm
    /// </summary>
    public void ClosePopup() => ModUI.popupSettingController.DestroyActivePopup();
}

/// <summary>
/// Customizable Popup Window (multiple instances, no return value)
/// </summary>
public class PopupWindow : PopupElements
{
    internal string WindowTitle = "Popup Window".ToUpper();
    internal GameObject popupWindow;
    internal PopupWindow(string title)
    {
        WindowTitle = title;
    }
    /// <summary>
    /// Gets a value indicating whether the popup window is currently open.
    /// </summary>
    public bool IsOpen { get => popupWindow != null; }
    /// <summary>
    /// Show popup window
    /// </summary>
    public void ShowPopup() => popupWindow = ModUI.popupSettingController.CreatePopupWindow(this);

    /// <summary>
    /// Close popup manually
    /// </summary>
    public void ClosePopup() 
    {
        if(popupWindow != null)
            GameObject.Destroy(popupWindow);
    }
}
#endif