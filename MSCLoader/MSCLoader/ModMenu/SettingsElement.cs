extern alias Unity; //Workaround for TG's BS where he put outline in Assembly-CSharp for no reason.

using System;
using UnityEngine.UI;
using Outline = Unity.UnityEngine.UI.Outline;

namespace MSCLoader;

internal class SettingsElement : MonoBehaviour
{
    public Text settingName;
    [Header("LayoutStuff")]
    public LayoutElement layoutElement;
    public Image BackgroundColor;
    public Outline OutlineColor;

    [Header("Checkbox")]
    public Toggle checkBox;

    [Header("Button")]
    public Button button;
    public RawImage iconElement;
    public Texture2D[] iconPack;

    [Header("Slider")]
    public Slider slider;
    public Text value;

    [Header("TextBox")]
    public InputField textBox;
    public Text placeholder;

    [Header("DropDown")]
    public DropDownList dropDownList;
    [Header("Color Picker")]
    public ColorPicker colorPicker;

#if !Mini
    internal void SetupCheckbox(SettingsCheckBox settingsCheckBox, Transform listView)
    {
        name = name.Replace("(Clone)", $"({settingsCheckBox.ID})");
        settingName.text = settingsCheckBox.SettingName;
        checkBox.isOn = settingsCheckBox.Value;
        settingsCheckBox.SettingsElement = this;
        checkBox.onValueChanged.AddListener(delegate
        {
            settingsCheckBox.Value = checkBox.isOn;
            settingsCheckBox.DoAction?.Invoke();
        });
        transform.SetParent(listView, false);
        gameObject.SetActive(settingsCheckBox.IsVisible);
    }
    internal void SetupCheckboxGroup(SettingsCheckBoxGroup settingsCheckBoxGroup, ToggleGroup toggleGroup, Transform listView)
    {
        name = name.Replace("(Clone)", $"({settingsCheckBoxGroup.ID})");
        settingName.text = settingsCheckBoxGroup.SettingName;
        checkBox.isOn = settingsCheckBoxGroup.Value;
        checkBox.group = toggleGroup;
        settingsCheckBoxGroup.SettingsElement = this;
        if (settingsCheckBoxGroup.Value)
            checkBox.group.NotifyToggleOn(checkBox);
        checkBox.onValueChanged.AddListener(delegate
        {
            settingsCheckBoxGroup.Value = checkBox.isOn;
            settingsCheckBoxGroup.DoAction?.Invoke();
        });
        transform.SetParent(listView, false);
        gameObject.SetActive(settingsCheckBoxGroup.IsVisible);
    }

    internal void SetupButton(SettingsButton btn)
    {
        name = name.Replace("(Clone)", $"({btn.SettingName})");
        btn.SettingsElement = this;
        settingName.text = btn.SettingName.ToUpper();
        settingName.color = btn.TextColor;
        button.GetComponent<Image>().color = btn.BackgroundColor;
        button.onClick.AddListener(delegate
        {
            btn.DoAction?.Invoke();
        });
    }

    internal void SetupButtonWithIcon(SettingsButton btn)
    {
        name = name.Replace("(Clone)", $"({btn.SettingName})");
        btn.SettingsElement = this;
        settingName.text = btn.SettingName.ToUpper();
        if (string.IsNullOrEmpty(btn.SettingName.Trim()))
            settingName.gameObject.SetActive(false);
        settingName.color = btn.TextColor;
        button.GetComponent<Image>().color = btn.BackgroundColor;
        button.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleLeft;
        if (btn.PredefinedIcon == SettingsButton.ButtonIcon.Custom)
        {
            if (btn.CustomIcon == null)
                ModConsole.Error($"Custom icon for Button <b>{btn.SettingName}</b> is null.");
            else
                iconElement.texture = btn.CustomIcon;
        }
        else
        {
            iconElement.texture = iconPack[(int)btn.PredefinedIcon];
        }
        iconElement.gameObject.SetActive(true);
        button.onClick.AddListener(delegate
        {
            btn.DoAction?.Invoke();
        });
       // if(btn.)
    }

    internal void SetupButtonWithIcon(string name, Color textColor, Color btnColor, SettingsButton.ButtonIcon icon, Texture2D customIcon = null, bool iconOnRight = false)
    {
        settingName.text = name.ToUpper();
        settingName.color = textColor;
        button.GetComponent<Image>().color = btnColor;
        button.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleLeft;

        iconElement.texture = iconPack[(int)icon];
        iconElement.gameObject.SetActive(true);
    }
    internal void SetupResetButton(SettingsResetButton resetbtn)
    {
        name = name.Replace("(Clone)", $"({resetbtn.SettingName})");
        resetbtn.SettingsElement = this;
        SetupButtonWithIcon(resetbtn.SettingName.ToUpper(), Color.white, Color.black, SettingsButton.ButtonIcon.Reset);
    }

    internal void SetupSliderInt(SettingsSliderInt settingsSliderInt)
    {
        name = name.Replace("(Clone)", $"({settingsSliderInt.ID})");

        settingsSliderInt.SettingsElement = this;
        value.text = settingsSliderInt.TextValues != null ? settingsSliderInt.TextValues[settingsSliderInt.Value] : settingsSliderInt.Value.ToString();
        settingName.text = settingsSliderInt.SettingName;
        slider.wholeNumbers = true;
        slider.minValue = settingsSliderInt.MinValue;
        slider.maxValue = settingsSliderInt.MaxValue;
        slider.value = settingsSliderInt.Value;
        slider.onValueChanged.AddListener(delegate
        {
            settingsSliderInt.SetValue((int)slider.value);
            if (settingsSliderInt.TextValues != null)
            {
                value.text = settingsSliderInt.TextValues[settingsSliderInt.Value];
            }
            settingsSliderInt.DoAction?.Invoke();
        });
    }
    internal void SetupSlider(SettingsSlider settingsSlider)
    {
        name = name.Replace("(Clone)", $"({settingsSlider.ID})");

        settingsSlider.SettingsElement = this;
        settingName.text = settingsSlider.SettingName;
        value.text = settingsSlider.Value.ToString();
        slider.wholeNumbers = false;
        slider.minValue = settingsSlider.MinValue;
        slider.maxValue = settingsSlider.MaxValue;
        slider.value = settingsSlider.Value;
        slider.onValueChanged.AddListener(delegate
        {
            settingsSlider.SetValue((float)Math.Round(slider.value, settingsSlider.DecimalPoints));
            settingsSlider.DoAction?.Invoke();
        });
    }
    internal void SetupTextBox(SettingsTextBox settingsTextBox)
    {
        name = name.Replace("(Clone)", $"({settingsTextBox.ID})");

        settingsTextBox.SettingsElement = this;
        settingName.text = settingsTextBox.SettingName;
        settingName.color = Color.white;
        placeholder.text = settingsTextBox.Placeholder;
        textBox.contentType = settingsTextBox.ContentType;
        textBox.text = settingsTextBox.Value ?? string.Empty;
        textBox.onValueChange.AddListener(delegate
        {
            settingsTextBox.Value = textBox.text;
        });
    }
    
    internal void SetupTextArea(SettingsTextArea settingsTextArea)
    {
        name = name.Replace("(Clone)", $"({settingsTextArea.ID})");

        settingsTextArea.SettingsElement = this;
        settingName.text = settingsTextArea.SettingName;
        settingName.color = Color.white;
        placeholder.text = settingsTextArea.Placeholder;
        textBox.text = settingsTextArea.Value;
        textBox.onValueChange.AddListener(delegate
        {
            settingsTextArea.Value = textBox.text;
        });
    }
    internal void SetupDropDown(SettingsDropDownList settingsDropDownList)
    {
        name = name.Replace("(Clone)", $"({settingsDropDownList.ID})");

        settingsDropDownList.SettingsElement = this;
        settingName.text = settingsDropDownList.SettingName;
        dropDownList.Items = [];
        for (int i = 0; i < settingsDropDownList.ArrayOfItems.Length; i++)
        {
            string s = settingsDropDownList.ArrayOfItems[i];
            DropDownListItem ddli = new DropDownListItem(s, i.ToString());
            dropDownList.Items.Add(ddli);
        }
        dropDownList.SelectedIndex = settingsDropDownList.Value;
        dropDownList.OnSelectionChanged = delegate
        {
            settingsDropDownList.Value = dropDownList.SelectedIndex;
            settingsDropDownList.DoAction?.Invoke();
        };
    }
    internal void SetupColorPicker(SettingsColorPicker settingsColorPicker)
    {
        name = name.Replace("(Clone)", $"({settingsColorPicker.ID})");

        settingsColorPicker.SettingsElement = this; 
        settingName.text = settingsColorPicker.SettingName;
        colorPicker.CurrentColor = settingsColorPicker.GetValue();
        if (settingsColorPicker.ShowAlpha)
        {
            colorPicker.AlphaSlider.SetActive(true);
        }
        colorPicker.onValueChanged.AddListener((Color32 col) =>
        {
            settingsColorPicker.SetValue(col);
            settingsColorPicker.DoAction?.Invoke();
        });
    }

    internal void SetupText(SettingsText settingsText, Transform listView)
    {
        name = name.Replace("(Clone)", $"({settingsText.ID})");

        settingsText.SettingsElement = this;
        settingName.text = settingsText.SettingName;
        settingName.alignment = settingsText.Alignment;
        transform.SetParent(listView, false);
        gameObject.SetActive(settingsText.IsVisible);
    }
    internal void SetupTitle(SettingsTitle settingsTitle, Transform listView)
    {
        name = name.Replace("(Clone)", $"({settingsTitle.ID})");
        settingsTitle.SettingsElement = this;
        settingName.text = settingsTitle.SettingName.ToUpper();
        settingName.alignment = settingsTitle.Alignment;
        OutlineColor.enabled = settingsTitle.Outline;
        OutlineColor.effectColor = settingsTitle.OutlineColor;
        transform.SetParent(listView, false);
        gameObject.SetActive(settingsTitle.IsVisible);
    }

    internal void StretchElement()
    {
        if(layoutElement == null) return;
        layoutElement.flexibleWidth = 1;
    }
#endif
}
