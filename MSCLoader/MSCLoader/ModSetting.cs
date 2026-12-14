#if !Mini 
using System;
using UnityEngine.UI;

namespace MSCLoader;

/// <summary>
/// Mod Setting base class
/// </summary>
public class ModSetting
{
    //STOP! DO NOT edit any internal variables using reflection, follow official documentations, each element have way to be chanced with public functions/properties available in settings types that inherits this class. Stop whatever you doing and search for "MSCLoader documentation"
    internal readonly string DISCLAIMER = "STOP! DO NOT edit any internal variables using reflection, follow official documentations, each element have way to be chanced with public functions/properties available in settings types that inherits this class. Stop whatever you doing and search for 'MSCLoader documentation' ";
    internal string ID;
    internal string SettingName;
    internal Action DoAction;
    internal SettingsType SettingType;
    internal bool IsVisible = true;
    internal bool DefaultVisibility = true;
    internal bool Popup_NoReturnValue = false;

    internal SettingsElement SettingsElement;
    internal SettingsGroup HeaderElement;

    internal ModSetting(SettingsType type, bool visibleByDefault)
    {
        SettingType = type;
        DefaultVisibility = visibleByDefault;
        IsVisible = visibleByDefault;
    }
    internal ModSetting(string id, string name, Action doAction, SettingsType type, bool visibleByDefault)
    {
        ID = id;
        SettingName = name;
        DoAction = doAction;
        SettingType = type;
        DefaultVisibility = visibleByDefault;
        IsVisible = visibleByDefault;
    }

    internal void UpdateName(string name)
    {
        SettingName = name;
        if (SettingsElement == null) return;
        if (SettingsElement.settingName != null)
        {
            SettingsElement.settingName.text = SettingName;
        }
    }
    internal void UpdateValue(object Value)
    {
        if (SettingsElement == null) return;
        if (SettingsElement.value != null)
        {
            switch (SettingType)
            {
                case SettingsType.TextBox:
                    SettingsElement.textBox.text = Value.ToString();
                    break;
                case SettingsType.DropDown:
                    SettingsElement.dropDownList.SelectedIndex = int.Parse(Value.ToString());
                    break;
                default:
                    SettingsElement.value.text = Value.ToString();
                    break;
            }
        }
    }
    /// <summary>
    /// Set visibility of selected settings element
    /// </summary>
    /// <param name="value">true/false</param>
    public void SetVisibility(bool value)
    {
        IsVisible = value;
        if (SettingsElement != null)
        {
            SettingsElement.gameObject.SetActive(value);
        }
        if (HeaderElement != null)
        {
            HeaderElement.gameObject.SetActive(value);
        }
    }

    /// <summary>
    /// ONLY FOR POPUP SETTING WINDOW, marks this setting to not return value onnce popup form is submitted
    /// </summary>
    public void DontReturnValue()
    {
        Popup_NoReturnValue = true;
    }

}


/// <summary>
/// Settings checkbox
/// </summary>
public class SettingsCheckBox : ModSetting
{
    /// <summary>
    /// Get checkbox status
    /// </summary>
    public bool IsChecked { get => GetValue(); set => SetValue(value); }
    internal bool Value = false;
    internal bool DefaultValue = false;
#if MSC
    /// <summary>
    /// Not used anymore
    /// </summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    public Settings Instance;
#endif
    /// <summary>
    /// Get checkbox value
    /// </summary>
    /// <returns>true/false</returns>
    public bool GetValue()
    {
        return Value;
    }

    /// <summary>
    /// Set checkbox value
    /// </summary>
    /// <param name="value">true/false</param>
    public void SetValue(bool value)
    {
        Value = value;
        UpdateValue(value);
    }

    /// <summary>
    /// Set name value
    /// </summary>
    /// <param name="value">new name</param>
    public void SetName(string value)
    {
        UpdateName(value);
    }

    internal SettingsCheckBox(string id, string name, bool value, Action doAction, bool visibleByDefault) : base(id, name, doAction, SettingsType.CheckBox, visibleByDefault)
    {
        Value = value;
        DefaultValue = value;
#if MSC
        Instance = new Settings(this); //Compatibility only
        Instance.ID = id;
#endif
    }
}

/// <summary>
/// CheckBox group (aka radio button)
/// </summary>
public class SettingsCheckBoxGroup : ModSetting
{    
    /// <summary>
    /// Get checkbox status
    /// </summary>
    public bool IsChecked { get => GetValue(); set => SetValue(value); }
    internal bool Value = false;
    internal bool DefaultValue = false;
    internal string CheckBoxGroup = string.Empty;
#if MSC
    /// <summary>
    /// Not used anymore
    /// </summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    public Settings Instance;
#endif

    /// <summary>
    /// Get checkbox value
    /// </summary>
    /// <returns>true/false</returns>
    public bool GetValue()
    {
        return Value;
    }

    /// <summary>
    /// Set checkbox value
    /// </summary>
    /// <param name="value">true/false</param>
    public void SetValue(bool value)
    {
        Value = value;
        UpdateValue(value);
    }

    /// <summary>
    /// Set name value
    /// </summary>
    /// <param name="value">new name</param>
    public void SetName(string value)
    {
        UpdateName(value);
    }

    internal SettingsCheckBoxGroup(string id, string name, bool value, string group, Action doAction, bool visibleByDefault) : base(id, name, doAction, SettingsType.CheckBoxGroup, visibleByDefault)
    {
        Value = value;
        DefaultValue = value;
        CheckBoxGroup = group;
#if MSC
        Instance = new Settings(this); //Compatibility only
        Instance.ID = id;
#endif
    }
}

/// <summary>
/// Integer version of Settings Slider
/// </summary>
public class SettingsSliderInt : ModSetting
{
    /// <summary>
    /// Get Slider value
    /// </summary>
    public int SliderValue { get => GetValue(); set => SetValue(value); }
    internal int Value = 0;
    internal int DefaultValue = 0;
    internal int MinValue = 0;
    internal int MaxValue = 100;
    internal string[] TextValues = null;
#if MSC
    /// <summary>
    /// Not used anymore
    /// </summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    public Settings Instance;
#endif

    /// <summary>
    /// Get slider value
    /// </summary>
    /// <returns>slider value in int</returns>
    public int GetValue()
    {
        return Value;
    }

    /// <summary>
    /// Set value for slider
    /// </summary>
    /// <param name="value">value</param>
    public void SetValue(int value)
    {
        Value = value;
        UpdateValue(value);
    }

    /// <summary>
    /// Set name value
    /// </summary>
    /// <param name="value">new name</param>
    public void SetName(string value)
    {
        UpdateName(value);
    }
    internal SettingsSliderInt(string id, string name, int value, int minValue, int maxValue, Action onValueChanged, string[] textValues, bool visibleByDefault) : base(id, name, onValueChanged, SettingsType.SliderInt, visibleByDefault)
    {
        Value = value;
        DefaultValue = value;
        MinValue = minValue;
        MaxValue = maxValue;
        TextValues = textValues;
#if MSC
        Instance = new Settings(this); //Compatibility only
        Instance.ID = id;
#endif
    }
}

/// <summary>
/// Settings Slider
/// </summary>
public class SettingsSlider : ModSetting
{  
    /// <summary>
    /// Get Slider value
    /// </summary>
    public float SliderValue { get => GetValue(); set => SetValue(value); }
    internal float Value = 0;
    internal float DefaultValue = 0;
    internal float MinValue = 0;
    internal float MaxValue = 100;
    internal int DecimalPoints = 0;
#if MSC
    /// <summary>
    /// Not used anymore
    /// </summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    public Settings Instance;
#endif

    /// <summary>
    /// Get slider value
    /// </summary>
    /// <returns>slider value in float</returns>
    public float GetValue()
    {
        return Value;
    }

    /// <summary>
    /// Set value for slider
    /// </summary>
    /// <param name="value">value</param>
    public void SetValue(float value)
    {
        Value = value;
        UpdateValue(value);
    }

    /// <summary>
    /// Set name value
    /// </summary>
    /// <param name="value">new name</param>
    public void SetName(string value)
    {
        UpdateName(value);
    }

    internal SettingsSlider(string id, string name, float value, float minValue, float maxValue, Action onValueChanged, int decimalPoints, bool visibleByDefault) : base(id, name, onValueChanged, SettingsType.Slider, visibleByDefault)
    {
        Value = value;
        DefaultValue = value;
        MinValue = minValue;
        MaxValue = maxValue;
        DecimalPoints = decimalPoints;
#if MSC
        Instance = new Settings(this); //Compatibility only
        Instance.ID = id;
#endif
    }
}

/// <summary>
/// Settings TextBox
/// </summary>
public class SettingsTextBox : ModSetting
{
    /// <summary>
    /// Get TextBox value
    /// </summary>
    public string TextBoxValue { get => GetValue(); set => SetValue(value); }
    internal string Value = string.Empty;
    internal string DefaultValue = string.Empty;
    internal string Placeholder = string.Empty;
    internal InputField.ContentType ContentType = InputField.ContentType.Standard;
#if MSC
    /// <summary>
    /// Not used anymore
    /// </summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    public Settings Instance;
#endif
    /// <summary>
    /// Get TextBox value
    /// </summary>
    /// <returns>TextBox string value</returns>
    public string GetValue()
    {
        return Value;
    }

    /// <summary>
    /// Set value for textbox
    /// </summary>
    /// <param name="value">value</param>
    public void SetValue(string value)
    {
        Value = value ?? string.Empty;
        UpdateValue(Value);
    }

    /// <summary>
    /// Set name value
    /// </summary>
    /// <param name="value">new name</param>
    public void SetName(string value)
    {
        UpdateName(value);
    }

    /// <summary>
    /// Set placeholder text
    /// </summary>
    /// <param name="value">new placeholder text</param>
    public void SetPlaceholderText(string value)
    {
        Placeholder = value;
        if (SettingsElement == null) return;
        SettingsElement.placeholder.text = Placeholder;
    }

    /// <summary>
    /// Change Content Type
    /// </summary>
    /// <param name="ct">Content type</param>
    public void SetContentType(InputField.ContentType ct = InputField.ContentType.Standard)
    {
        ContentType = ct;
        if (SettingsElement == null) return;
        SettingsElement.textBox.contentType = ContentType;
    }

    internal SettingsTextBox(string id, string name, string value, string placeholder, InputField.ContentType contentType, bool visibleByDefault) : base(id, name, null, SettingsType.TextBox, visibleByDefault)
    {
        Value = value;
        DefaultValue = value;
        Placeholder = placeholder;
        ContentType = contentType;
#if MSC
        Instance = new Settings(this); //Compatibility only
        Instance.ID = id;
#endif
    }
}

/// <summary>
/// Settings TextArea
/// </summary>
public class SettingsTextArea : ModSetting
{    
    /// <summary>
    /// Get TextArea value
    /// </summary>
    public string TextAreaValue { get => GetValue(); set => SetValue(value); }
    internal string Value = string.Empty;
    internal string Placeholder = string.Empty;

    /// <summary>
    /// Get TextArea value
    /// </summary>
    /// <returns>TextArea string value</returns>
    public string GetValue()
    {
        return Value;
    }

    /// <summary>
    /// Set value for TextArea
    /// </summary>
    /// <param name="value">value</param>
    public void SetValue(string value)
    {
        Value = value;
        UpdateValue(value);
    }

    /// <summary>
    /// Set name value
    /// </summary>
    /// <param name="value">new name</param>
    public void SetName(string value)
    {
        UpdateName(value);
    }

    /// <summary>
    /// Set placeholder text
    /// </summary>
    /// <param name="value">new placeholder text</param>
    public void SetPlaceholderText(string value)
    {
        Placeholder = value;
        if (SettingsElement == null) return;
        SettingsElement.placeholder.text = Placeholder;
    }
    internal SettingsTextArea(string id, string name, string value, string placeholder, bool visibleByDefault) : base(id, name, null, SettingsType.TextArea, visibleByDefault)
    {
        Value = value;
        Placeholder = placeholder;
    }
}

/// <summary>
/// Settings DropDown List
/// </summary>
public class SettingsDropDownList : ModSetting
{
    /// <summary>
    /// Gets or sets the index of the currently selected item.
    /// </summary>
    public int SelectedItemIndex { get => GetSelectedItemIndex(); set => SetSelectedItemIndex(value); }
    
    /// <summary>
    /// Gets the name of the currently selected item.
    /// </summary>
    public string SelectedItemName { get => GetSelectedItemName(); }
    internal int Value = 0;
    internal string[] ArrayOfItems = [];
    internal int DefaultValue = 0;
#if MSC
    /// <summary>
    /// Not used anymore
    /// </summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    public Settings Instance;
#endif

    /// <summary>
    /// Get DropDownList selected Item Index (can be accessed from anywhere)
    /// </summary>
    /// <returns>DropDownList selectedIndex as int</returns>
    public int GetSelectedItemIndex()
    {
        return Value;
    }

    /// <summary>
    /// Get DropDownList selected Item Name (Only possible if settings are open).
    /// </summary>
    /// <returns>DropDownList selected item name as string</returns>
    public string GetSelectedItemName()
    {
        return ArrayOfItems[Value];
    }

    /// <summary>
    /// Set name value
    /// </summary>
    /// <param name="value">new name</param>
    public void SetName(string value)
    {
        UpdateName(value);
    }

    /// <summary>
    /// Set DropDownList selected Item Index
    /// </summary>
    /// <param name="value">index</param>
    public void SetSelectedItemIndex(int value)
    {
        if (value >= ArrayOfItems.Length)
        {
            value = DefaultValue;
        }
        Value = value;
        UpdateValue(value);
    }

    internal SettingsDropDownList(string id, string name, string[] arrayOfItems, int defaultValue, Action onSelectionChanged, bool visibleByDefault) : base(id, name, onSelectionChanged, SettingsType.DropDown, visibleByDefault)
    {
        Value = defaultValue;
        ArrayOfItems = arrayOfItems;
        DefaultValue = defaultValue;
#if MSC
        Instance = new Settings(this); //Compatibility only
        Instance.ID = id;
#endif
    }
}
/// <summary>
/// Settings Color Picker
/// </summary>
public class SettingsColorPicker : ModSetting
{
    /// <summary>
    /// Get Color Value
    /// </summary>
    public Color32 ColorValue { get => GetValue(); set=> SetValue(value); }
    internal string Value = "0,0,0,255";
    internal string DefaultColorValue = "0,0,0,255";
    internal bool ShowAlpha = false;
#if MSC
    /// <summary>
    /// Not used anymore
    /// </summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    public Settings Instance;
#endif

    /// <summary>
    /// Get Color32 value
    /// </summary>
    /// <returns>TextBox string value</returns>
    public Color32 GetValue()
    {
        string[] colb = Value.Split(',');
        return new Color32(byte.Parse(colb[0]), byte.Parse(colb[1]), byte.Parse(colb[2]), byte.Parse(colb[3]));
    }

    /// <summary>
    /// Set Color32 value
    /// </summary>
    /// <param name="col">value</param>
    public void SetValue(Color32 col)
    {
        Value = $"{col.r},{col.g},{col.b},{col.a}";
    }

    /// <summary>
    /// Set name value
    /// </summary>
    /// <param name="value">new name</param>
    public void SetName(string value)
    {
        UpdateName(value);
    }

    internal SettingsColorPicker(string id, string name, Color32 defaultColor, bool showAlpha, Action onColorChanged, bool visibleByDefault) : base(id, name, onColorChanged, SettingsType.ColorPicker, visibleByDefault)
    {
        Value = $"{defaultColor.r},{defaultColor.g},{defaultColor.b},{defaultColor.a}";
        DefaultColorValue = $"{defaultColor.r},{defaultColor.g},{defaultColor.b},{defaultColor.a}";
        ShowAlpha = showAlpha;
#if MSC
        Instance = new Settings(this); //Compatibility only
        Instance.ID = id;
#endif
    }
}

/// <summary>
/// Settings Header
/// </summary>
public class SettingsHeader : ModSetting
{
    internal Color BackgroundColor = ModUI.DefaultBackgroundColor;
    internal Color TextColor = ModUI.DefaultTextColor;

    internal bool CollapsedByDefault = false;

    /// <summary>
    /// Collapse this header
    /// </summary>
    public void Collapse() => Collapse(false);

    /// <summary>
    /// Collapse this header without animation
    /// </summary>
    /// <param name="skipAnimation">true = skip collapsing animation</param>
    public void Collapse(bool skipAnimation)
    {
        if (HeaderElement == null) return;
        if (skipAnimation)
        {
            HeaderElement.SetHeaderNoAnim(false);
            return;
        }
        HeaderElement.SetHeader(false);
    }

    /// <summary>
    /// Expand this Header
    /// </summary>
    public void Expand() => Expand(false);

    /// <summary>
    /// Expand this Header without animation
    /// </summary>
    /// <param name="skipAnimation">true = skip expanding animation</param>
    public void Expand(bool skipAnimation)
    {
        if (HeaderElement == null) return;
        if (skipAnimation)
        {
            HeaderElement.SetHeaderNoAnim(true);
            return;
        }
        HeaderElement.SetHeader(true);

    }

    /// <summary>
    /// Change title background color
    /// </summary>
    /// <param name="color">color</param>
    public void SetBackgroundColor(Color color)
    {
        if (HeaderElement == null) return;
        HeaderElement.HeaderBackground.color = color;
    }

    /// <summary>
    /// Change title text.
    /// </summary>
    /// <param name="color">color</param>
    public void SetTextColor(Color color)
    {
        if (HeaderElement == null) return;
        HeaderElement.HeaderTitle.color = color;
    }
    /// <summary>
    /// Set value for header Text
    /// </summary>
    /// <param name="value">value</param>
    public void SetText(string value)
    {
        if (HeaderElement == null) return;
        HeaderElement.HeaderTitle.text = value.ToUpper();
    }

    internal SettingsHeader(string name, Color backgroundColor, Color textColor, bool collapsedByDefault, bool visibleByDefault) : base(null, name, null, SettingsType.HeaderGroup, visibleByDefault)
    {
        if (backgroundColor != Color.clear)
            BackgroundColor = backgroundColor;
        if (textColor != Color.clear)
            TextColor = textColor;
        CollapsedByDefault = collapsedByDefault;
    }
}

/// <summary>
/// Settings Text
/// </summary>
public class SettingsText : ModSetting
{
    /// <summary>
    /// Text value for the SettingsText
    /// </summary>
    public string Text { get => GetValue(); set => SetValue(value); }
    internal TextAnchor Alignment = TextAnchor.MiddleLeft;
    /// <summary>
    /// Get Text value
    /// </summary>
    /// <returns>TextBox string value</returns>
    public string GetValue()
    {
        return SettingName;
    }

    /// <summary>
    /// Set value for Text
    /// </summary>
    /// <param name="value">value</param>
    public void SetValue(string value)
    {
        UpdateName(value);
    }

    internal SettingsText(string name, TextAlignment textAlignment, bool visibleByDefault) : base(null, name, null, SettingsType.Text, visibleByDefault)
    {
        Alignment = (TextAnchor)(textAlignment + 3); //Convert TextAlignment to TextAnchor (TextAlignment is easier for modders)
    }

}

/// <summary>
/// Settings Title
/// </summary>
public class SettingsTitle : ModSetting
{
    internal TextAnchor Alignment = TextAnchor.MiddleLeft;

    internal Color BackgroundColor = ModUI.DefaultBackgroundColor;
    internal Color TextColor = ModUI.DefaultTextColor;

    internal bool Outline = false;
    internal Color OutlineColor = Color.white;

    /// <summary>
    /// Get Text value
    /// </summary>
    /// <returns>TextBox string value</returns>
    public string GetValue()
    {
        return SettingName;
    }

    /// <summary>
    /// Set value for Text
    /// </summary>
    /// <param name="value">value</param>
    public void SetValue(string value)
    {
        UpdateName(value);
    }

    internal SettingsTitle(string name, TextAlignment textAlignment, bool visibleByDefault) : base(null, name, null, SettingsType.Title, visibleByDefault)
    {
        Alignment = (TextAnchor)(textAlignment + 3); //Convert TextAlignment to TextAnchor (TextAlignment is easier for modders)
    }

    internal SettingsTitle(string name, TextAlignment textAlignment, Color backgroundColor, Color textColor, bool outline, Color outlineColor, bool visibleByDefault) : base(null, name, null, SettingsType.Title, visibleByDefault)
    {
        Alignment = (TextAnchor)(textAlignment + 3); //Convert TextAlignment to TextAnchor (TextAlignment is easier for modders)
        BackgroundColor = backgroundColor;
        TextColor = textColor;
        Outline = outline;
        OutlineColor = outlineColor;
    }

}
/// <summary>
/// Settings Button 
/// </summary>
public class SettingsButton : ModSetting
{   
    /// <summary>
    /// Gets or sets the name of the button.
    /// </summary>
    public string ButtonName { get => SettingName; set => SetName(value); }
#if MSC
    internal Color BackgroundColor = new Color32(85, 38, 0, 255);
#elif MWC
    internal Color BackgroundColor = new Color32(21, 89, 119, 255);
#endif
    internal Color TextColor = Color.white;
    internal ButtonIcon PredefinedIcon = ButtonIcon.None;
    internal Texture2D CustomIcon = null;
    internal bool IconOnRight = false;

    /// <summary>
    /// Predefined button icons
    /// </summary>
    public enum ButtonIcon
    {
        /// <summary>
        /// No icon
        /// </summary>
        None = -2,
        /// <summary>
        /// Custom icon
        /// </summary>
        Custom = -1,
        /// <summary>
        /// Race Department logo
        /// </summary>
        RaceDepartment,
        /// <summary>
        /// NexusMods logo
        /// </summary>
        NexusMods,
        /// <summary>
        /// Github logo
        /// </summary>
        Github,
        /// <summary>
        /// Go Back icon
        /// </summary>
        GoBack,
        /// <summary>
        /// Bug icon
        /// </summary>
        Bug,
        /// <summary>
        /// Website icon
        /// </summary>
        Website,
        /// <summary>
        /// Folder icon
        /// </summary>
        Folder,
        /// <summary>
        /// Download icon
        /// </summary>
        Download,
        /// <summary>
        /// Info icon
        /// </summary>
        Info,
        /// <summary>
        /// Search icon
        /// </summary>
        Search,
        /// <summary>
        /// Settings icon
        /// </summary>
        Settings,
        /// <summary>
        /// Warning icon
        /// </summary>
        Warning,
        /// <summary>
        /// Close (X) icon
        /// </summary>
        Close,
        /// <summary>
        /// Reset icon
        /// </summary>
        Reset,
        /// <summary>
        /// Delete (trash) icon
        /// </summary>
        Delete,
        /// <summary>
        /// "Update" icon
        /// </summary>
        Update,
        /// <summary>
        /// "Upload" icon
        /// </summary>
        CloudArrow,
        /// <summary>
        /// "Add" icon
        /// </summary>
        Add,
        /// <summary>
        /// "Edit" icon
        /// </summary>
        Edit,
        /// <summary>
        /// "PayPal" icon
        /// </summary>
        PayPal,
        /// <summary>
        /// "Ko-fi" icon
        /// </summary>
        KoFi
    }

    /// <summary>
    /// Set name value
    /// </summary>
    /// <param name="value">new name</param>
    public void SetName(string value)
    {
        UpdateName(value.ToUpper());
    }
    internal SettingsButton(string name, Action doAction, Color backgroundColor, Color textColor, bool visibleByDefault, ButtonIcon icon, Texture2D customIcon) : base(null, name, doAction, SettingsType.Button, visibleByDefault)
    {
        if (backgroundColor != Color.clear)
            BackgroundColor = backgroundColor;
        if (textColor != Color.clear)
            TextColor = textColor;
        PredefinedIcon = icon;
        if (customIcon != null) { PredefinedIcon = ButtonIcon.Custom; }
        CustomIcon = customIcon;
      //  IconOnRight = iconOnRight;
    }
}

/// <summary>
/// Settings Horizontal/Vertical Group
/// </summary>
public class SettingsGroupLayout : ModSetting
{
    internal bool IsHorizontal = false;
    internal bool StretchElements = true;
    internal TextAnchor Alignment = TextAnchor.MiddleLeft;
    internal float Spacing = 5f;
    internal RectOffset Padding = new(0, 0, 0, 0);

    internal bool OutlineEnabled = false;
    internal Color32 OutlineColor = Color.white;
    internal Color32 BackgroundColor = ModUI.DefaultBackgroundColor;
    

    internal SettingsGroupLayout(bool isHorizontal, bool visibleByDefault) : base(SettingsType.LayoutGroup, visibleByDefault)
    {
        IsHorizontal = isHorizontal;
    }

    internal SettingsGroupLayout(bool isHorizontal, bool visibleByDefault, bool stretchElements, TextAlignment alignment, float spacing, RectOffset padding) : base(SettingsType.LayoutGroup, visibleByDefault)
    {
        IsHorizontal = isHorizontal;
        Alignment = (TextAnchor)(alignment + 3);
        Spacing = spacing;
        Padding = padding;
        StretchElements = stretchElements;
    }
    public void SetBackgroundColor(Color32 backgroundColor)
    {
        BackgroundColor = backgroundColor;
    }
    public void StretchChildElements(bool stretch)
    {
        StretchElements = stretch;
    }
    public void SetChildAlignment(TextAlignment alignment)
    {
        Alignment = (TextAnchor)(alignment + 3);
    }
    public void SetChildElementSpacing(float spacing)
    {
        SetChildElementSpacingAndPadding(spacing, Padding);
    }
    public void SetChildElementPadding(RectOffset padding)
    {
        SetChildElementSpacingAndPadding(Spacing, padding);
    }
    public void SetChildElementSpacingAndPadding(float spacing, RectOffset padding)
    {
        Spacing = spacing;
        Padding = padding;

    }
    public void EnableOutline() => EnableOutline(Color.white);
    public void EnableOutline(Color32 color)
    {
        OutlineEnabled = true;
        OutlineColor = color;
    }
}

/// <summary>
/// Settings Reset Button
/// </summary>
public class SettingsResetButton : ModSetting
{
    internal ModSetting[] SettingsToReset;
    internal Mod ThisMod;

    internal void ResetSettings()
    {
        if (SettingsToReset == null)
        {
            ModConsole.Error($"[<b>{ThisMod}</b>] SettingsResetButton: no settings to reset");
            return;
        }
        for (int i = 0; i < SettingsToReset.Length; i++)
        {
            ModMenu.ResetSpecificSetting(SettingsToReset[i]);
        }
        ModMenu.SaveSettings(ThisMod);
    }

    internal SettingsResetButton(Mod mod, string name, ModSetting[] sets) : base(null, name, null, SettingsType.RButton, true)
    {
        ThisMod = mod;
        SettingsToReset = sets;
    }
}

#if MSC
/// <summary>
/// Settings Dynamic Header
/// </summary>
[Obsolete("Moved to => SettingsHeader", true)]
public class SettingsDynamicHeader : SettingsHeader
{
    internal SettingsDynamicHeader(string name, Color backgroundColor, Color textColor, bool collapsedByDefault) : base(name, backgroundColor, textColor, collapsedByDefault, true) { }
}

/// <summary>
/// Settings Dynamic Text
/// </summary>
[Obsolete("Moved to => SettingsText", true)]
public class SettingsDynamicText : SettingsText
{
    /// <summary>
    /// Not used anymore
    /// </summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    public Settings Instance;
    internal SettingsDynamicText(string name) : base(name, TextAlignment.Left, true)
    {
        Instance = new Settings(this);
        Instance.ID = name;
        Instance.Name = name;
        Instance.Value = name;
    }
}
#endif
#endif