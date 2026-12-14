using Harmony;
using Ionic.Zip;
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using UnityEngine.UI;

namespace MSCLoader;

internal class MenuElementList : MonoBehaviour
{
    public Mod mod;
    public References refs;

    [Header("Values")]
    public RawImage icon;
    public Text Title, Author, Description, WarningText, DisabledText, InvalidText;
    public Button SettingsBtn, KeybindsBtn, InfoBtn, DisclosureBtn, WarningBtn, BugReportBtn;
    public Material grayscaleMat;

    [Header("Additional Values")]
    public Text DownloadInfoTxt;
    public Button DownloadUpdateBtn, OpenDownloadWebsiteBtn;

#if !Mini
    private PopupWindow warningsWindow, disclosureWindow, quickInfoWindow;
    private PopupSetting bugReport;
    private UniversalView uv;
    public void ModInfoFill(Mod m, UniversalView unv)
    {
        uv = unv;
        mod = m;

        if (mod.isDisabled)
        {
            Title.text = $"<color=red>{mod.Name}</color>";
            BugReportBtn.gameObject.SetActive(false);
            icon.material = grayscaleMat;
            DisabledText.gameObject.SetActive(true);
        }
        else
        {
            icon.material = null;
            DisabledText.gameObject.SetActive(false);
            Title.text = mod.Name;
        }
        if (mod.disclosures.HasDisclosures)
        {
            DisclosureBtn.gameObject.SetActive(true);
        }
        if (mod.warnings.HasWarnings)
        {
            WarningBtn.gameObject.SetActive(true);
            StartCoroutine(ImportantWarnings());
        }
        ModButtonsPrep();
        Author.text = $"by <color=orange><b>{mod.Author}</b></color> (<color=aqua>{mod.Version}</color>)";
        if (string.IsNullOrEmpty(mod.Description))
            Description.text = "No short description provided...";
        else
            Description.text = mod.Description;

        if (mod.metadata != null)
        {
            if (!string.IsNullOrEmpty(mod.metadata.description))
            {
                if (string.IsNullOrEmpty(mod.Description))
                    Description.text = mod.metadata.description;
            }
            if (!string.IsNullOrEmpty(mod.metadata.icon))
            {
                if (File.Exists(Path.Combine(ModLoader.MetadataFolder, Path.Combine("Mod Icons", mod.metadata.icon))))
                {
                    try
                    {
                        Texture2D t2d = new(1, 1);
                        byte[] iconBytes = File.ReadAllBytes(Path.Combine(ModLoader.MetadataFolder, Path.Combine("Mod Icons", mod.metadata.icon)));
                        t2d.LoadImage(iconBytes);
                        icon.texture = t2d;
                        if (iconBytes.Length < 10)
                        {
                            throw new Exception("Invalid icon");
                        }
                    }
                    catch (Exception e)
                    {
                        File.Delete(Path.Combine(ModLoader.MetadataFolder, Path.Combine("Mod Icons", mod.metadata.icon)));
                        ModConsole.Error(e.Message);
                        System.Console.WriteLine(e);
                    }
                }
            }
            else
            {
                try
                {
                    if (mod.Icon != null)
                    {
                        Texture2D t2d = new(1, 1);
                        t2d.LoadImage(mod.Icon);
                        icon.texture = t2d;
                    }
                }
                catch (Exception e)
                {
                    ModConsole.Error(e.Message);
                    System.Console.WriteLine(e);
                }

            }
        }
        else
        {
            try
            {
                if (mod.Icon != null)
                {
                    Texture2D t2d = new Texture2D(1, 1);
                    t2d.LoadImage(mod.Icon);
                    icon.texture = t2d;
                }
            }
            catch (Exception e)
            {
                ModConsole.Error(e.Message);
                System.Console.WriteLine(e);
            }
        }
    }
#endif
    public void ShowModWarningsWindow()
    {
#if !Mini
        if (mod == null || !mod.warnings.HasWarnings) return;
        if (warningsWindow != null && warningsWindow.IsOpen) return;

        warningsWindow = ModUI.CreatePopupWindow($"{mod.Name} - Mod Warnings");
        warningsWindow.CreateGroup();
        if (mod.warnings.IsSlop)
        {
            TitleWithLine(warningsWindow, "Improper Mod Configuration");
            warningsWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            if(mod.warnings.GetWarning(ModWarnings.WarningType.NoValidEntryPoint))
                warningsWindow.AddText($"- Mod doesn't use any valid entry points, this mod doesn't follow mod lifecycle and may cause issues.");
            if (mod.warnings.GetWarning(ModWarnings.WarningType.IgnoresDocs))
                warningsWindow.AddText($"- Code review showed that mod doesn't follow any modding standards, ignores every available feature.");
            if (mod.warnings.GetWarning(ModWarnings.WarningType.ExtensiveReflection))
                warningsWindow.AddText($"- Mod uses extensive reflection (including on public functions/variables), this can cause crashes.");

            warningsWindow.EndGroup();
        }
        if (mod.warnings.GetWarning(ModWarnings.WarningType.Incompatible))
        {          
            TitleWithLine(warningsWindow, "Incompatible Mod");
            warningsWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            warningsWindow.AddText($"This mod wasn't designed for My Winter Car, and may not work as intended. {Environment.NewLine}Check if there updated version (or remake) available for My Winter Car.");
            warningsWindow.EndGroup();

        }
        if (mod.warnings.GetWarning(ModWarnings.WarningType.IsEarlyAccess))
        {
            TitleWithLine(warningsWindow, "Early Access Mod");
            warningsWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            warningsWindow.AddText($"This mod is a <color=aqua>Early Access Mod</color>. There may be bugs. {Environment.NewLine}Please respect any rules given by mod author, breaking them may result in blacklisting from ANY future Early Access mods.");
            warningsWindow.EndGroup();

        }
        if (mod.warnings.GetWarning(ModWarnings.WarningType.ProCompLayer))
        {
            TitleWithLine(warningsWindow, "Compaitibility mode with Mod Loader Pro");
            warningsWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            warningsWindow.AddText($"This mod runs in <color=lightblue>compatibility mode</color>. Some features might not work as intended. {Environment.NewLine}Check if there is new version (or remake) available.");
            warningsWindow.EndGroup();

        }
        if (mod.warnings.GetWarning(ModWarnings.WarningType.NativeAssemblies))
        {
            TitleWithLine(warningsWindow, "Native Assemblies");
            warningsWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            warningsWindow.AddText("This mod references native dll files or native windows API, caution should be taken when using mods with external native library calls.");
            warningsWindow.AddText("List of native .dll files used by this mod:");
            warningsWindow.AddText($"<color=yellow>{string.Join(", ", mod.warnings.nativeAssemblies)}</color>");
            warningsWindow.EndGroup();
        }

        if (mod.warnings.GetWarning(ModWarnings.WarningType.IsObfuscated))
        {
            TitleWithLine(warningsWindow, "Obfuscated Mod");
            warningsWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            warningsWindow.AddText("This mod code is obfuscated, caution should be taken when using this mod. Obfuscated mods are harder to verify if they contain malicious code.");
            warningsWindow.EndGroup();
        }
        if (mod.warnings.GetWarning(ModWarnings.WarningType.HarmonyUsage))
        {
            TitleWithLine(warningsWindow, "Harmony Usage");
            if (mod.warnings.GetWarning(ModWarnings.WarningType.ImproperHarmony))
            {
                warningsWindow.CreateGroup(false, true, TextAlignment.Left,0,new(2,2,2,2)).EnableOutline(new Color32(255, 80, 80, 255));
                warningsWindow.AddText("External code review shows improper harmony usage, see \"Other Information\" for more info");
                warningsWindow.EndGroup();
            }
                warningsWindow.CreateGroup().SetChildElementSpacingAndPadding(5, new(2, 2, 0, 2));
            warningsWindow.AddText("This mod uses harmony patches, in majority of cases it's not needed, because patching FSM is not recommended due to FSM structure. To edit FSMs mods should use PlayMaker Extensions (exception is optimization mods)");
            warningsWindow.AddButton("View active patches made by this mod", delegate
            {
                MSCLInternal.harmonyDbg ??= HarmonyInstance.Create("MSCLoader.Dbg");
                StringBuilder sb = new();

                if (ModLoader.currentScene != CurrentScene.Game) sb.AppendLine("<color=yellow>[More patches may show when loaded into game]</color>");
                string[] instances = MSCLInternal.ListHarmonyInstancesForFile(Path.GetFileName(mod.fileName));
                sb.AppendLine($"Instance(s): <color=aqua>{string.Join(",",instances)}</color>");
                sb.AppendLine($"{Environment.NewLine}List of Patches:");
                if (instances.Length > 0)
                {
                    for (int i = 0; i < instances.Length; i++)
                    {
                        sb.AppendLine($"<size=13>{string.Join($"{Environment.NewLine}",MSCLInternal.ListHarmonyPatches(instances[i]))}</size>");
                    }
                }
                else
                {
                    sb.AppendLine("<i><color=#d9ead3>(nothing found)</color></i>");
                }
                ModUI.ShowCustomMessage(sb.ToString(), $"{mod.ID} - Harmony Patches", null, null, true, TextAlignment.Left, 15);
            });
            warningsWindow.EndGroup();
        }
        if (!string.IsNullOrEmpty(mod.warnings.otherMessage))
        {
            TitleWithLine(warningsWindow, "Other Information");
            warningsWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            warningsWindow.AddText(mod.warnings.otherMessage);
            warningsWindow.EndGroup();
        }
        warningsWindow.EndGroup();
        warningsWindow.ShowPopup();
#endif
    }
    public void ShowModDisclosuresWindow()
    {
#if !Mini
        if (mod == null) return;
        if (disclosureWindow != null && disclosureWindow.IsOpen) return;

        disclosureWindow = ModUI.CreatePopupWindow($"{mod.Name} - AI disclosures");
        disclosureWindow.CreateGroup();
        if (mod.disclosures.GetDisclosure(ModDisclosures.DisclosureType.CodeWMDisclosureTM))
        {
            TitleWithLine(disclosureWindow, "Disclosure in Assembly");

            disclosureWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            disclosureWindow.AddText($"Disclosure found in assembly:");
            disclosureWindow.AddText($"<color=yellow>{mod.disclosures.tmDisclosure}</color>");
            disclosureWindow.EndGroup();
        }
        if (mod.disclosures.HasWMDisclosures)
        {
            TitleWithLine(disclosureWindow, "Automatic AI detection");
            if (mod.disclosures.GetDisclosure(ModDisclosures.DisclosureType.CodeWMDisclosure))
            {
                disclosureWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
                disclosureWindow.AddText($"- AI code patterns has been detected, mod most likely contains AI generated code.");
                disclosureWindow.EndGroup();
            }
            if (mod.disclosures.GetDisclosure(ModDisclosures.DisclosureType.CodeWMDisclosureAssets))
            {
                disclosureWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
                disclosureWindow.AddText($"- Custom AI generetated asset format detected in resources, most likely contains AI generated assets.");
                disclosureWindow.EndGroup();
            }
        }
        if (mod.disclosures.GetDisclosure(ModDisclosures.DisclosureType.NexusAIDisclosure))
        {
            TitleWithLine(warningsWindow, "Nexusmods disclosure");
            disclosureWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            disclosureWindow.AddText($"Mod is tagged on nexusmods as AI-Generated.");
            disclosureWindow.EndGroup();
        }
        if (mod.disclosures.GetDisclosure(ModDisclosures.DisclosureType.UserDisclosureCode) || mod.disclosures.GetDisclosure(ModDisclosures.DisclosureType.UserDisclosureAssets))
        {
            TitleWithLine(disclosureWindow, "Author's disclosure");
            disclosureWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            if (!string.IsNullOrEmpty(mod.disclosures.userDisclosureMessage))
                disclosureWindow.AddText($"{mod.disclosures.userDisclosureMessage}");
            disclosureWindow.AddHorizontalLine();
            if (mod.disclosures.GetDisclosure(ModDisclosures.DisclosureType.UserDisclosureCode))
                disclosureWindow.AddText($"Author disclosed that mod has AI generated code");
            if (mod.disclosures.GetDisclosure(ModDisclosures.DisclosureType.UserDisclosureAssets))
                disclosureWindow.AddText($"- Author disclosed that mod has AI generated assets");

            disclosureWindow.EndGroup();
        }
        if (mod.disclosures.GetDisclosure(ModDisclosures.DisclosureType.CodeReviewFoundAI))
        {
            TitleWithLine(warningsWindow, "AI usage");
            disclosureWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            disclosureWindow.AddText($"AI use has been confirmed by external review");
            disclosureWindow.EndGroup();
        }
        if (!string.IsNullOrEmpty(mod.disclosures.otherMessage))
        {
            TitleWithLine(warningsWindow, "Other Information");
            disclosureWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            disclosureWindow.AddText($"AI use has been confirmed by external review");
            disclosureWindow.EndGroup();
        }
        disclosureWindow.EndGroup();
        disclosureWindow.ShowPopup();
#endif
    }
    public void ShowModInfoWindow()
    {
#if !Mini
        if (mod == null) return;
        if (quickInfoWindow != null && quickInfoWindow.IsOpen) return;

        quickInfoWindow = ModUI.CreatePopupWindow($"{mod.Name} - Quick info");
        quickInfoWindow.CreateGroup(true, false, TextAlignment.Left).SetChildElementPadding(new(2, 2, 0, 0));
        SettingsButton disBtn = null;
        SettingsTitle disTitle = null;
        disBtn = quickInfoWindow.AddButton(mod.isDisabled ? "<color=lime>Enable</color>" : $"<color=#{new Color32(255, 80, 80, 255).ToHexRGB()}>Disable</color>", delegate {
            DisableThisMod(!mod.isDisabled, disBtn, disTitle);
        }, ModUI.DefaultBackgroundColor, ModUI.DefaultTextColor);
        disTitle = quickInfoWindow.AddTitle($"<color=#{new Color32(255, 80, 80, 255).ToHexRGB()}>Mod is Disabled</color>", TextAlignment.Left, mod.isDisabled);
        quickInfoWindow.AddHorizontalStretcher();
        quickInfoWindow.AddButton("More Info", delegate { uv.FillMetadataInfo(mod); quickInfoWindow.ClosePopup(); },ModUI.DefaultBackgroundColor, ModUI.DefaultTextColor, SettingsButton.ButtonIcon.Info);
        quickInfoWindow.EndGroup();

        quickInfoWindow.AddHorizontalLine();
        int savedDataCount = SaveLoad.saveFileData.GetTags().Where(x => x.StartsWith($"{mod.ID}||")).Count();
        if (savedDataCount > 0)
        {
            quickInfoWindow.CreateGroup(true, false, TextAlignment.Left).SetChildElementPadding(new(2, 2, 0, 0));
            quickInfoWindow.AddText($"<color=aqua>{savedDataCount}</color><color=lime> saved values</color>");
            quickInfoWindow.AddHorizontalStretcher();
            quickInfoWindow.AddButton("Reset save ", delegate
            {
                if (ModLoader.CurrentScene != CurrentScene.MainMenu)
                {
                    ModUI.ShowMessage("You can only use this option in main menu.");
                }
                ModUI.ShowYesNoMessage($"Resetting this mod's save file will reset this mod to default state. {Environment.NewLine}This cannot be undone.{Environment.NewLine}{Environment.NewLine}Are you sure you want to continue?", "Warning", delegate
                {
                    SaveLoad.ResetSaveForMod(mod);
                    quickInfoWindow.ClosePopup();
                });
            }, ModUI.DefaultBackgroundColor, ModUI.DefaultTextColor, SettingsButton.ButtonIcon.Delete);
            quickInfoWindow.EndGroup();
            quickInfoWindow.AddHorizontalLine();
        }
        quickInfoWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 0));

        var text = quickInfoWindow.AddText($"<color=yellow>ID:</color> <color=aqua>{mod.ID}</color> (Compiled using MSCLoader <color=yellow>{mod.compiledVersion}</color>){Environment.NewLine}" +
            $"<color=yellow>Version:</color> <color=aqua>{mod.Version}</color>{Environment.NewLine}" +
            $"<color=yellow>Author:</color> <color=aqua>{mod.Author}</color>{Environment.NewLine}" +
            $"<color=yellow>Supported Games:</color> <color=aqua>{mod.SupportedGames.ToString().Replace("_", " ")}</color>");
        if (mod.AdditionalReferences != null && mod.AdditionalReferences.Length > 0 )
            quickInfoWindow.AddText($"<color=yellow>Additional references used by this Mod:</color>{Environment.NewLine}<color=aqua>{string.Join(", ", mod.AdditionalReferences)}</color>");
        quickInfoWindow.EndGroup();
        TitleWithLine(quickInfoWindow, "Short description");
        quickInfoWindow.CreateGroup().SetChildElementPadding(new(2, 2, 0, 2));
        quickInfoWindow.AddText(string.IsNullOrEmpty(mod.Description) ? "<i>No description provided...</i>" : mod.Description);
        quickInfoWindow.EndGroup();


        quickInfoWindow.ShowPopup();
#endif
    }
    public void ShowReferenceInfoWindow()
    {
#if !Mini
        if (quickInfoWindow != null && quickInfoWindow.IsOpen) return;

        quickInfoWindow = ModUI.CreatePopupWindow($"{refs.AssemblyTitle} - Info");
        quickInfoWindow.CreateGroup(true, false, TextAlignment.Left).SetChildElementPadding(new(2, 2, 0, 0));
        quickInfoWindow.EndGroup();
        quickInfoWindow.AddHorizontalLine();
        quickInfoWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 0));

        SettingsText text = quickInfoWindow.AddText($"<color=orange>{refs.FileName}</color>{Environment.NewLine}" +
            $"<color=yellow>ID:</color> <color=aqua>{refs.AssemblyID}</color>{Environment.NewLine}" +
            $"<color=yellow>Title:</color> <color=aqua>{refs.AssemblyTitle}</color>{Environment.NewLine}");
        if (string.IsNullOrEmpty(refs.AssemblyAuthor))
            text.Text += $"<color=yellow>Author:</color> {(string.IsNullOrEmpty(refs.AssemblyAuthor) ? "<color=red>Unknown</color>" : "<color=aqua>{rf.AssemblyAuthor}</color>")}{Environment.NewLine}";
        text.Text += $"<color=yellow>Version:</color> <color=aqua>{refs.AssemblyFileVersion}</color>{Environment.NewLine}";
        text.Text += $"<color=yellow>Guid:</color> <color=aqua>{refs.Guid}</color>{Environment.NewLine}";


        quickInfoWindow.EndGroup();
        quickInfoWindow.ShowPopup();

#endif
    }
    public void ShowReferenceWarningsWindow()
    {
#if !Mini
        ModConsole.Warning("WTF4");

        if (warningsWindow != null && warningsWindow.IsOpen) return;

        warningsWindow = ModUI.CreatePopupWindow($"{refs.AssemblyTitle} - Warnings");
        warningsWindow.CreateGroup();
        if (refs.warnings.GetWarning(ModWarnings.WarningType.IsObfuscated))
        {
            TitleWithLine(warningsWindow, "Obfuscated File");
            warningsWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            warningsWindow.AddText("This reference code is obfuscated, caution should be taken when using this mod. Obfuscated mods are harder to verify if they contain malicious code.");
            warningsWindow.EndGroup();
        }
        if (!string.IsNullOrEmpty(refs.warnings.runtimeWarning))
        {
            TitleWithLine(warningsWindow, "Runtime mismatch");
            warningsWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            warningsWindow.AddText(refs.warnings.runtimeWarning);
            warningsWindow.EndGroup();
        }
        if (refs.Duplicate)
        {
            TitleWithLine(warningsWindow, "Loaded more than once");
            warningsWindow.CreateGroup().SetChildElementPadding(new(2, 2, 0, 2));
            warningsWindow.AddText($"This Reference has been detected to be loaded more than once.{Environment.NewLine}This can cause namespace conflict issues.{Environment.NewLine}" +
                $"If you created this, make sure to keep same file name when releasing new version of reference.");
            warningsWindow.EndGroup();
        }
        if (!string.IsNullOrEmpty(refs.warnings.otherMessage))
        {
            TitleWithLine(warningsWindow, "Other Information");
            warningsWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            warningsWindow.AddText(refs.warnings.otherMessage);
            warningsWindow.EndGroup();
        }
        warningsWindow.EndGroup();
        warningsWindow.ShowPopup();
#endif
    }
    public void ShowReferenceDisclosuresWindow()
 {
#if !Mini
        if (disclosureWindow != null && disclosureWindow.IsOpen) return;

        disclosureWindow = ModUI.CreatePopupWindow($"{refs.AssemblyTitle} - AI disclosures");
        disclosureWindow.CreateGroup();
        if (refs.disclosures.GetDisclosure(ModDisclosures.DisclosureType.CodeWMDisclosure))
        {
            TitleWithLine(disclosureWindow, "Automatic AI detection");
            disclosureWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            disclosureWindow.AddText($"AI code patterns has been detected, reference most likely contains AI generated code.");
            disclosureWindow.EndGroup();

        }
        if (refs.disclosures.GetDisclosure(ModDisclosures.DisclosureType.UserDisclosureCode))
        {
            TitleWithLine(disclosureWindow, "Author's disclosure");
            disclosureWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            if (!string.IsNullOrEmpty(refs.disclosures.userDisclosureMessage))
                disclosureWindow.AddText($"{refs.disclosures.userDisclosureMessage}");
            disclosureWindow.AddHorizontalLine();
            disclosureWindow.AddText($"Author disclosed that reference has AI generated code");

            disclosureWindow.EndGroup();
        }
        if (refs.disclosures.GetDisclosure(ModDisclosures.DisclosureType.CodeReviewFoundAI))
        {
            TitleWithLine(warningsWindow, "AI usage");
            disclosureWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            disclosureWindow.AddText($"AI use has been confirmed by external review");
            disclosureWindow.EndGroup();
        }
        if (!string.IsNullOrEmpty(refs.disclosures.otherMessage))
        {
            TitleWithLine(warningsWindow, "Other Information");
            disclosureWindow.CreateGroup().SetChildElementSpacingAndPadding(0, new(2, 2, 0, 2));
            disclosureWindow.AddText($"AI use has been confirmed by external review");
            disclosureWindow.EndGroup();
        }
        disclosureWindow.EndGroup();
        disclosureWindow.ShowPopup();
#endif
    }
#if !Mini
 internal void TitleWithLine(PopupWindow pw, string title)
 {

     pw.CreateGroup().SetChildElementSpacing(0);
     pw.AddTitle($" <color=yellow>{title}</color>", TextAlignment.Left);
     pw.AddHorizontalLine();
     pw.EndGroup();

 }
 IEnumerator ImportantWarnings()
 {
     bool hasImportantWanings = false;
     while (true)
     {
         if (mod.warnings.IsSlop)
         {
             hasImportantWanings = true;
             WarningText.gameObject.SetActive(true);
             WarningText.text = "Improper Mod Configuration";
             yield return new WaitForSeconds(3);
         }
         if (mod.warnings.GetWarning(ModWarnings.WarningType.IsEarlyAccess))
         {
             hasImportantWanings = true;
             WarningText.gameObject.SetActive(true);
             WarningText.text = "<color=aqua>Early Access Mod</color>";
             yield return new WaitForSeconds(3);
         }
#if MSC
         if (mod.warnings.GetWarning(ModWarnings.WarningType.ProCompLayer) || (mod.AdditionalReferences != null && mod.AdditionalReferences.Contains("MSCLoader.Features")))
         {
             hasImportantWanings = true;
             WarningText.gameObject.SetActive(true);
             WarningText.text = "<color=lightblue>Compatibility Mode (Pro)</color>";
             yield return new WaitForSeconds(3);
         }
#endif
#if MWC
         if (mod.warnings.GetWarning(ModWarnings.WarningType.Incompatible))
         {
             hasImportantWanings = true;
             WarningText.gameObject.SetActive(true);
             WarningText.text = "<color=lightblue>My Summer Car Mod</color>";
             yield return new WaitForSeconds(3);
         }
#endif
         if (mod.warnings.GetWarning(ModWarnings.WarningType.IsObfuscated))
         {
             hasImportantWanings = true;
             WarningText.gameObject.SetActive(true);
             WarningText.text = "!Obfuscated File!";
             yield return new WaitForSeconds(3);
         }
         if (mod.warnings.GetWarning(ModWarnings.WarningType.NativeAssemblies))
         {
             hasImportantWanings = true;
             WarningText.gameObject.SetActive(true);
             WarningText.text = "Native calls";
             yield return new WaitForSeconds(2);
         }
         if (!hasImportantWanings) 
             break;
     }
     yield return null;
 }
 public void ModButtonsPrep()
 {
     if (Settings.GetModSettings(mod).Count > 0)
     {
         SettingsBtn.gameObject.SetActive(true);
         SettingsBtn.onClick.AddListener(delegate
         {
             uv.FillSettings(mod);
         });
     }
     if (Keybind.GetKeybinds(mod).Count > 0)
     {
         KeybindsBtn.gameObject.SetActive(true);
         KeybindsBtn.onClick.AddListener(delegate
         {
             uv.FillKeybinds(mod);
         });
     }
     if (mod.metadata == null || !ModLoader.CheckSteam())
     {
         BugReportBtn.gameObject.SetActive(false);
     }
     else
     {
         if (mod.metadata.type == 9 || mod.metadata.type == 2 || mod.metadata.type == 0 || string.IsNullOrEmpty(mod.metadata.sign) || mod.metadata.sign == "0")
         {
             BugReportBtn.gameObject.SetActive(false);
         }
     }
 }
    public void InvalidMod(InvalidMods mod)
    {
        Title.text = $"<color=#{new Color32(255, 80, 80, 255).ToHexRGB()}>{mod.FileName}</color>";
        WarningBtn.gameObject.SetActive(true);
        BugReportBtn.gameObject.SetActive(false);
        InfoBtn.gameObject.SetActive(false);
        WarningText.gameObject.SetActive(true);
        WarningText.text = "Failed to load";
        icon.material = grayscaleMat;
        InvalidText.gameObject.SetActive(true);
        Author.text = string.Empty;
        Description.text = $"Failed to load this mod{Environment.NewLine}Click Warning icon for more information";
        WarningBtn.onClick = new Button.ButtonClickedEvent();
        WarningBtn.onClick.AddListener(() =>
     {
         if (warningsWindow != null && warningsWindow.IsOpen) return;

         warningsWindow = ModUI.CreatePopupWindow("Failed to load");
         warningsWindow.CreateGroup();
         TitleWithLine(warningsWindow, "This file failed to load");
         warningsWindow.CreateGroup().SetChildElementPadding(new(2, 2, 0, 2));
         warningsWindow.AddText($"Failed to load this file{Environment.NewLine}Error: <color=#{new Color32(255, 80, 80, 255).ToHexRGB()}>{mod.ErrorMessage}</color>");
         if (mod.IsManaged)
         {
             if (!string.IsNullOrEmpty(mod.AsmGuid))
                 warningsWindow.AddText($"Guid: <color=yellow>{mod.AsmGuid}</color>");
             if (mod.AdditionalRefs.Count > 0)
                 warningsWindow.AddText($"Additional references: <color=aqua>{string.Join(", ", [.. mod.AdditionalRefs])}</color>");
         }
         else
         {
             warningsWindow.AddText($"<color=aqua>!!! This doesn't look like a valid mod file. !!!</color>");
         }
         warningsWindow.EndGroup();
         warningsWindow.EndGroup();
         warningsWindow.ShowPopup();
     });
    }

    public void ReferenceInfoFill(References rf)
    {
        refs = rf;
        if (rf.Invalid)
        {
            Title.text = $"<color=#{new Color32(255, 80, 80, 255).ToHexRGB()}>{rf.FileName}</color>";
            Author.text = string.Empty;
            WarningText.text = "Failed to load";
            Description.text = $"<color=yellow>Failed to load this reference</color>{Environment.NewLine}Click Warning icon for more information";
            WarningText.gameObject.SetActive(true);

            icon.material = grayscaleMat;
            InvalidText.gameObject.SetActive(true);
            InfoBtn.gameObject.SetActive(false);
            WarningBtn.gameObject.SetActive(true);
            WarningBtn.onClick = new Button.ButtonClickedEvent();
            WarningBtn.onClick.AddListener(() =>
            {
                ModConsole.Warning("WTF3");

                if (warningsWindow != null && warningsWindow.IsOpen) return;

                warningsWindow = ModUI.CreatePopupWindow("Failed to load");
                warningsWindow.CreateGroup();
                TitleWithLine(warningsWindow, "This file failed to load");
                warningsWindow.CreateGroup().SetChildElementPadding(new(2, 2, 0, 2));
                warningsWindow.AddText($"This Reference failed to load.{Environment.NewLine}If this is native (c++) library, put in near .exe file{Environment.NewLine}" +
                    $"Exception: <color=#{new Color32(255, 80, 80, 255).ToHexRGB()}>{refs.ExMessage}</color>");
                warningsWindow.EndGroup();
                warningsWindow.EndGroup();
                warningsWindow.ShowPopup();
            });
            return;
        }
        if(rf.warnings.HasWarnings) WarningBtn.gameObject.SetActive(true);
        if(rf.disclosures.HasDisclosures) DisclosureBtn.gameObject.SetActive(true);
        Title.text = rf.AssemblyTitle;
        if (ModLoader.Instance.ReferencesList.Where(x => x.Guid == rf.Guid).ToArray().Length > 1)
        {
            WarningBtn.gameObject.SetActive(true);
        }
        if (string.IsNullOrEmpty(rf.AssemblyAuthor))
            Author.text = $"by <color=orange>Unknown</color> (<color=aqua>{rf.AssemblyFileVersion}</color>)";
        else
            Author.text = $"by <color=orange>{rf.AssemblyAuthor}</color> (<color=aqua>{rf.AssemblyFileVersion}</color>)";
        if (string.IsNullOrEmpty(rf.AssemblyDescription))
            Description.text = "No description provided...";
        else
            Description.text = rf.AssemblyDescription;
    }
    internal void ShowChangelog(string id, string ver, string name)
    {
        string dwl = string.Empty;
        WebClient getdwl = new WebClient();
        getdwl.Headers.Add("user-agent", $"MSCLoader/{ModLoader.MSCLoader_Ver} ({ModLoader.SystemInfoFix()}) [{MSCLInfo.BuildType}]");
        try
        {
            dwl = getdwl.DownloadString($"{ModLoader.serverURL}/changelog.php?kameh={MSCLInfo.namePrefix}&mods={id}&vers={ver}&names={name}");
        }
        catch (Exception e)
        {
            dwl = "<color=red>Failed to download changelog...</color>";
            Console.WriteLine(e);
        }
        ModUI.ShowChangelogWindow(dwl);
    }
#endif
    public void ShowBugReportWindow()
    {
#if !Mini
        if (ModLoader.Instance.ModloaderUpdateMessage)
        {
            ModUI.ShowMessage($"MSCLoader has an update available!{Environment.NewLine}<color=aqua>Please update MSCLoader to the latest version before reporting bugs!</color>", "Error");
            return;
        }
        if (ModLoader.HasUpdateModList.Contains(mod))
        {
            ModUI.ShowMessage($"This mod has an update available!{Environment.NewLine}<color=aqua>Please update mod to the latest version before reporting bugs!</color>", "Error");
            return;
        }
        if (ModLoader.InvalidMods.Count > 1)
        {
            ModUI.ShowMessage($"Too many invalid mods detected!{Environment.NewLine}<color=aqua>Please fix all broken mods before reporting bugs!</color>", "Error");
            return;
        }
        if (mod.hasConflict)
        {
            ModUI.ShowMessage($"You have other mods installed that are marked as conflicting with this mod!{Environment.NewLine}<color=aqua>Please resolve conflicts before reporting bugs!</color>", "Error");
            return;
        }
        string dwl = string.Empty;
        WebClient getdwl = new WebClient();
        getdwl.Headers.Add("user-agent", $"MSCLoader/{ModLoader.MSCLoader_Ver} ({ModLoader.SystemInfoFix()}) [{MSCLInfo.BuildType}]");
        try
        {
            dwl = getdwl.DownloadString($"{ModLoader.serverURL}/mscl_bugreport.php?steam={ModLoader.steamID}&resid={mod.ID}&kameh={MSCLInfo.namePrefix}");
        }
        catch (Exception e)
        {
            ModUI.ShowMessage($"Failed to get info from bug report server {Environment.NewLine} Error: <color=yellow>{e.Message}</color>", "Error");
            Console.WriteLine(e);
            return;
        }
        string[] result = dwl.Split('|');
        if (result[0] == "error")
        {
            ModUI.ShowMessage($"Error: <color=yellow>{result[1]}</color>", "Error");
            return;
        }
        if (result[0] == "disabled")
        {
            ModUI.ShowMessage($"This mod has disabled bug reports{Environment.NewLine}Reason: <color=yellow>{result[1]}</color>", "Mod Author disabled bug reports");
            return;
        }
        if (result[0] == "banned")
        {
            ModUI.ShowMessage($"You have been banned from using bug reports{Environment.NewLine}Reason: <color=yellow>{result[1]}</color>", "Banned");
            return;
        }
        bugReport = ModUI.CreatePopupSetting($"Bug Report ({mod.ID})", "Submit Bug Report");
        bugReport.AddText($"This is form where you can report bugs/issues with mod named: <color=aqua><b>{mod.Name}</b></color>. Please make sure to include as much information as possible.{Environment.NewLine}{Environment.NewLine}" +
            $"<color=orange>Trolling/Spam/Abuse</color> can cause your report to be ignored, and may result in blacklisting you from using this feature in future.{Environment.NewLine}" +
            $"Please write only in <color=orange>English</color> language.");
        bugReport.AddTextBox("modID", "Mod ID", mod.ID, string.Empty, false); // hidden value
        bugReport.AddTextBox("bugReportTitle", "Bug Report Title", string.Empty, "Enter Bug Report Title...");
        bugReport.AddTextArea("bugReportDesc", "Bug Report Description", string.Empty, "Describe the bug/issue...");
        bugReport.AddText("You can also include your save file, this could help modder narrow down the issue.");
        bugReport.AddCheckBox("bugReportSaveFile", "Include Save File", false);
        bugReport.AddText("This report will also include error log");
        bugReport.ShowPopup(CreateBugReport, true);
        if (result[0] == "inactive")
            ModUI.ShowMessage($"This mod author was last active <color=aqua>{result[1]}</color>. {Environment.NewLine}Take this into account when reporting bugs/issues, that they might be inactive.", "Inactive Mod Author");
#endif
    }
#if !Mini
    class BugReportResult
    {
        public string modID = string.Empty;
        public string bugReportTitle = string.Empty;
        public string bugReportDesc = string.Empty;
        public bool bugReportSaveFile = false;

        public string version = string.Empty;
        public string modList = string.Empty;
    }
    internal void CreateBugReport(string response)
    {
        BugReportResult report = ModUI.ParsePopupResponse<BugReportResult>(response);
        if (report.bugReportTitle == string.Empty)
        {
            ModUI.ShowMessage("Please enter bug report title...", "Error");
            return;
        }
        if (report.bugReportDesc == string.Empty)
        {
            ModUI.ShowMessage("Please enter bug report description...", "Error");
            return;
        }
        if(report.bugReportDesc.Split(' ').Length < 15)
        {
            ModUI.ShowMessage("Please explain your issue with the mod in detail. If you just plan to type \"Not working\" or random keyboard spam, just close this window now, this type of bug reports will be just ignored.", "Error");
            return;
        }
        Mod mod = ModLoader.GetModByID(report.modID);
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"===== Loaded References ====={Environment.NewLine}");

        foreach (References m in ModLoader.Instance.ReferencesList)

        {
            sb.AppendLine($"{(mod.AdditionalReferences != null && mod.AdditionalReferences.Contains(m.AssemblyID) ? "-->" : "")} {Path.GetFileName(m.FileName)} [ID: {m.AssemblyID}] - {m.AssemblyTitle} v{m.AssemblyFileVersion} {(ModLoader.HasUpdateRefList.Contains(m) ? "(Update Pending)" : "")}");
        }
        sb.AppendLine($"===== Loaded Mods ====={Environment.NewLine}");

        foreach (Mod m in ModLoader.Instance.actualModList)
        {
#if MSC
            sb.AppendLine($"{(mod.ID == m.ID ? "===>" : "")} [ID: {m.ID}] - {m.Name} v{m.Version} {(m.isDisabled ? "(Disabled)" : "")} {((m.warnings.IsPro || (m.AdditionalReferences != null && m.AdditionalReferences.Contains("MSCLoader.Features"))) ? "(Compatiblity Pro)" : "")} {((m.Description != null && m.Description.Contains(MSCLInternal.ProLoaderMagic())) ? "*" : "")} {(ModLoader.HasUpdateModList.Contains(m) ? "(Update Pending)" : "")}");
#elif MWC
            sb.AppendLine($"{(mod.ID == m.ID ? "===>" : "")} [ID: {m.ID}] - {m.Name} v{m.Version} {(m.isDisabled ? "(Disabled)" : "")} {((m.Description != null && m.Description.Contains(MSCLInternal.ProLoaderMagic())) ? "*" : "")} {(ModLoader.HasUpdateModList.Contains(m) ? "(Update Pending)" : "")}");
#endif
        }

        sb.AppendLine($"===== Invalid files ====={Environment.NewLine}");

        foreach (InvalidMods m in ModLoader.InvalidMods)
        {
            sb.AppendLine($"{m.FileName} Error: {m.ErrorMessage} - GUID: {m.AsmGuid}");
        }
        if (!Directory.Exists(Path.Combine("Updates", "Br_temp")))
            Directory.CreateDirectory(Path.Combine("Updates", "Br_temp"));
        string dir = Path.Combine("Updates", "Br_temp");
        File.WriteAllText(Path.Combine(dir, "ModList.txt"), sb.ToString());
        report.modList = sb.ToString();

        report.version = mod.Version;
        File.WriteAllText(Path.Combine(dir, "bugReport.json"), Newtonsoft.Json.JsonConvert.SerializeObject(report));
        ModConsole.Print("Zipping Bug Report Files...");
        using (ZipFile zip = new ZipFile())
        {
            zip.AddFile(Path.Combine(dir, "bugReport.json"), "");
            zip.AddFile(Path.Combine(dir, "ModList.txt"), "");
            zip.AddFile(Path.Combine(".", "output_log.txt"), "");
            if (File.Exists(Path.Combine(".", "output_log_previous.txt")))
                zip.AddFile(Path.Combine(".", "output_log_previous.txt"), "");
            zip.AddDirectory(ModLoader.GetModSettingsFolder(mod), $"Config");
            if (report.bugReportSaveFile)
            {
#if MSC
                if (File.Exists(Path.Combine(Application.persistentDataPath, "defaultES2File.txt")))
                    zip.AddFile(Path.Combine(Application.persistentDataPath, "defaultES2File.txt"), "Save");
                if (File.Exists(Path.Combine(Application.persistentDataPath, "items.txt")))
                    zip.AddFile(Path.Combine(Application.persistentDataPath, "items.txt"), "Save");
#elif MWC
                if (File.Exists(Path.Combine(Application.persistentDataPath, "savefile.txt")))
                    zip.AddFile(Path.Combine(Application.persistentDataPath, "savefile.txt"), "Save");
                if (File.Exists(Path.Combine(Application.persistentDataPath, "items2.txt")))
                    zip.AddFile(Path.Combine(Application.persistentDataPath, "items2.txt"), "Save");
                if (File.Exists(Path.Combine(Application.persistentDataPath, "carparts.txt")))
                    zip.AddFile(Path.Combine(Application.persistentDataPath, "carparts.txt"), "Save");
#endif

                if (File.Exists(Path.Combine(Application.persistentDataPath, "Mods.txt")))
                    zip.AddFile(Path.Combine(Application.persistentDataPath, "Mods.txt"), "Save");
            }
            zip.Save(Path.Combine(dir, $"BugReport_{mod.ID}.zip"));
        }

        ModConsole.Print("Zipping Bug Report Files... Done!");

        bugReport.ClosePopup();
        StartCoroutine(UploadBugReport(mod.ID, Path.Combine(dir, $"BugReport_{mod.ID}.zip")));
    }
    bool bugUploadInProgress = false;
    IEnumerator UploadBugReport(string ID, string file)
    {
        string steamID = Steamworks.SteamUser.GetSteamID().ToString();
        using (WebClient Client = new WebClient())
        {
            Client.Headers.Add("Content-Type", "binary/octet-stream");
            Client.Headers.Add("user-agent", $"MSCLoader/{ModLoader.MSCLoader_Ver} ({ModLoader.SystemInfoFix()}) [{MSCLInfo.BuildType}]");
            Client.UploadFileCompleted += UploadBugReportCompleted;
            Client.UploadProgressChanged += UploadBugReportProgressChanged;
            bugUploadInProgress = true;
            ModConsole.Print("Uploading Bug Report...");
            Client.UploadFileAsync(new Uri($"{ModLoader.serverURL}/mscl_bugreport.php?steam={steamID}&resid={ID}&kameh={MSCLInfo.namePrefix}"), "POST", file);
        }
        yield return null;
        while (bugUploadInProgress)
        {
            yield return null;
        }
        File.Delete(file);
    }

    private void UploadBugReportProgressChanged(object sender, UploadProgressChangedEventArgs e)
    {
        bugUploadInProgress = true;
    }

    private void UploadBugReportCompleted(object sender, UploadFileCompletedEventArgs e)
    {
        bugUploadInProgress = false;
        if (e.Error != null)
        {
            ModConsole.Error("Failed to upload");
            ModConsole.Error(e.Error.Message);
            return;
        }
        else
        {
            string s = System.Text.Encoding.UTF8.GetString(e.Result, 0, e.Result.Length);
            string[] result = s.Split('|');
            if (result[0] == "error")
            {
                ModConsole.Error($"Failed to upload bug report: {result[1]}");
                return;
            }
            if (result[0] == "ok")
            {
                ModUI.ShowMessage("Bug Report uploaded successfully!", "Success");
            }
        }

    }

    public void UpdateInfoFill()
    {
        if (refs != null)
        {
            Title.text = $"<color=lime>{refs.AssemblyTitle}</color>";
            if (string.IsNullOrEmpty(refs.AssemblyAuthor))
                Author.text = $"by <color=orange>Unknown</color> (<color=aqua>{refs.AssemblyFileVersion}</color>)";
            else
                Author.text = $"by <color=orange>{refs.AssemblyAuthor}</color> (<color=aqua>{refs.AssemblyFileVersion}</color>)";
            if (string.IsNullOrEmpty(refs.AssemblyDescription))
                Description.text = "No description provided...";
            else
                Description.text = refs.AssemblyDescription;
            DownloadInfoTxt.text = $"Update available ({refs.UpdateInfo.ref_version})";
            if (ModLoader.RefSelfUpdateList.Contains(refs.AssemblyID))
                DownloadUpdateBtn.onClick.AddListener(delegate
                {
                    ModLoader.Instance.DownloadRefUpdate(refs);
                });
            else
                DownloadUpdateBtn.gameObject.SetActive(false);
            OpenDownloadWebsiteBtn.gameObject.SetActive(false);
            InfoBtn.onClick.AddListener(() => ShowChangelog(refs.AssemblyID, refs.UpdateInfo.ref_version, refs.AssemblyTitle));
        }
        if (mod != null)
        {
            Title.text = $"<color=lime>{mod.Name}</color>";
            Author.text = $"by <color=orange>{mod.Author}</color> (<color=aqua>{mod.Version}</color>)";
            DownloadInfoTxt.text = $"New Version ({mod.UpdateInfo.mod_version})";
            if (string.IsNullOrEmpty(mod.Description))
                Description.text = "No short description provided...";
            else
                Description.text = mod.Description;
            if (ModLoader.ModSelfUpdateList.Contains(mod.ID))
                DownloadUpdateBtn.onClick.AddListener(delegate
                {
                    ModLoader.Instance.DownloadModUpdate(mod);
                });
            else
                DownloadUpdateBtn.gameObject.SetActive(false);
            if (!string.IsNullOrEmpty(mod.metadata.description))
            {
                if (string.IsNullOrEmpty(mod.Description))
                    Description.text = mod.metadata.description;
            }
            if (!string.IsNullOrEmpty(mod.metadata.links[0]))
            {
                OpenDownloadWebsiteBtn.onClick.AddListener(() => Application.OpenURL(mod.metadata.links[0]));
                InfoBtn.onClick.AddListener(() => ShowChangelog(mod.ID, mod.UpdateInfo.mod_version, mod.Name));
            }
            else if (!string.IsNullOrEmpty(mod.metadata.links[2]))
            {
                OpenDownloadWebsiteBtn.onClick.AddListener(() => Application.OpenURL(mod.metadata.links[2]));
                InfoBtn.gameObject.SetActive(false);
            }
            else if (!string.IsNullOrEmpty(mod.metadata.links[1]))
            {
                OpenDownloadWebsiteBtn.onClick.AddListener(() => Application.OpenURL(mod.metadata.links[1]));
                InfoBtn.gameObject.SetActive(false);
            }
            else
            {
                OpenDownloadWebsiteBtn.gameObject.SetActive(false);
                InfoBtn.gameObject.SetActive(false);
            }
            if (!string.IsNullOrEmpty(mod.metadata.icon))
            {
                if (File.Exists(Path.Combine(ModLoader.MetadataFolder, Path.Combine("Mod Icons", mod.metadata.icon))))
                {
                    try
                    {
                        Texture2D t2d = new Texture2D(1, 1);
                        byte[] iconBytes = File.ReadAllBytes(Path.Combine(ModLoader.MetadataFolder, Path.Combine("Mod Icons", mod.metadata.icon)));
                        t2d.LoadImage(iconBytes);
                        icon.texture = t2d;
                        if (iconBytes.Length < 10)
                        {
                            throw new Exception("Invalid icon");
                        }
                    }
                    catch (Exception e)
                    {
                        File.Delete(Path.Combine(ModLoader.MetadataFolder, Path.Combine("Mod Icons", mod.metadata.icon)));
                        ModConsole.Error(e.Message);
                        Console.WriteLine(e);
                    }
                }
            }
            else
            {
                try
                {
                    if (mod.Icon != null)
                    {
                        Texture2D t2d = new Texture2D(1, 1);
                        t2d.LoadImage(mod.Icon);
                        icon.texture = t2d;
                    }
                }
                catch (Exception e)
                {
                    ModConsole.Error(e.Message);
                    Console.WriteLine(e);
                }

            }

        }
    }

    public void DisableThisMod(bool ischecked, SettingsButton sb, SettingsTitle st)
    {
        if (mod.isDisabled != ischecked)
        {
            if (mod.metadata != null)
            {
                if (mod.metadata.type == 9)
                {
                    ModUI.ShowMessage($"This mod cannot be enabled. {Environment.NewLine}Reason: <color=yellow>{mod.metadata.msg}</color>");
                    return;
                }
            }
            bool onEnableExist = false;
            mod.isDisabled = ischecked;
            if (sb != null)
            {
                sb.ButtonName = ischecked ? "<color=lime>Enable</color>" : $"<color=#{new Color32(255, 80, 80, 255).ToHexRGB()}>Disable</color>";
            }
            st?.SetVisibility(ischecked);
            if (ischecked)
            {
                try
                {
                    if (mod.newEnDisFormat)
                    {
                        if (mod.A_OnModDisabled != null)
                        {
                            mod.A_OnModDisabled.Invoke();
                            mod.disableWarn = false;
                        }
                    }
#if MSC
                    else
                    {
                        mod.OnModDisabled();
                    }
#endif
                }
                catch (Exception e)
                {
                    ModLoader.ModException(e, mod);
                }
                Title.text = $"<color=red>{mod.Name}</color>";
                DisabledText.gameObject.SetActive(true);
                icon.material = grayscaleMat;
                //  WarningText.gameObject.SetActive(true);
                // WarningText.text = "Mod is disabled";
                if (mod.disableWarn)
                {
                    ModUI.ShowMessage("This mod was loaded in Main Menu, to fully disable this mod you need to restart the game.");
                    ModConsole.Print($"Mod <b><color=orange>{mod.Name}</color></b> marked to be disabled <color=red><b>Disabled</b></color> on next restart");
                }
                else
                    ModConsole.Print($"Mod <b><color=orange>{mod.Name}</color></b> has been <color=red><b>Disabled</b></color>");

            }
            else
            {
                try
                {
                    if (mod.newEnDisFormat)
                    {
                        if (mod.A_OnModEnabled != null)
                        {
                            mod.A_OnModEnabled.Invoke();
                            onEnableExist = true;
                        }
                    }
#if MSC
                    else
                    {
                        mod.OnModEnabled();
                    }
#endif
                }
                catch (Exception e)
                {
                    ModLoader.ModException(e, mod);
                }
                Title.text = mod.Name;
                DisabledText.gameObject.SetActive(false);
                icon.material = null;
                if (onEnableExist)
                    ModConsole.Print($"Mod <b><color=orange>{mod.Name}</color></b> has been <color=green><b>Enabled</b></color>");
                else
                    ModConsole.Print($"Mod <b><color=orange>{mod.Name}</color></b> has been <color=green><b>Enabled</b></color>, restart may be required.");
            }
            ModMenu.SaveSettings(mod);
        }
    }
    
    void OnDestroy()
    {
        if (warningsWindow != null && warningsWindow.IsOpen)
            warningsWindow.ClosePopup();
        if (quickInfoWindow != null && quickInfoWindow.IsOpen)
            quickInfoWindow.ClosePopup();
    }
#endif
}