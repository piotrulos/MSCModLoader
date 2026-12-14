#if !Mini
using System;
using System.Collections.Generic;

namespace MSCLoader;

internal class ModDisclosures
{
    internal enum DisclosureType
    {
        None = 0,
        CodeWMDisclosure = 1,
        CodeWMDisclosureTM = 2,
        CodeWMDisclosureAssets = 4,
        UserDisclosureCode = 8,
        UserDisclosureAssets = 16,
        NexusAIDisclosure = 32,
        CodeReviewFoundAI = 64,
    }
    private DisclosureType disclosures = DisclosureType.None;
    internal string userDisclosureMessage = "";
    internal string otherMessage = "";
    internal string tmDisclosure = "";
    internal bool unknown = true;
    internal bool GetDisclosure(DisclosureType type) => (disclosures & type) == type;
    internal bool HasWMDisclosures => GetDisclosure(DisclosureType.CodeWMDisclosure) || GetDisclosure(DisclosureType.CodeWMDisclosureAssets);
    internal bool HasDisclosures => (disclosures != DisclosureType.None) || !string.IsNullOrEmpty(otherMessage);
    internal void EnsureAI() => disclosures |= DisclosureType.CodeWMDisclosure;
    internal void EnsureAIAssets() => disclosures |= DisclosureType.CodeWMDisclosure;
    internal void EnsureAItm(string selfDisclosure)
    {
        disclosures |= DisclosureType.CodeWMDisclosureTM;
        tmDisclosure = selfDisclosure;
    }
    internal void ReadDisclosures(int flags, string disclosure, string other)
    {
        userDisclosureMessage = disclosure;
        otherMessage = other;
        if (flags == -2)
        {
            unknown = true;
            return;
        }
        unknown = false;
        if (flags == -1)
        {
            disclosures = DisclosureType.None;
            return;
        }
        if((flags & 1) == 1)
        {
            disclosures |= DisclosureType.UserDisclosureCode;
        }
        if ((flags & 2) == 2) 
        {
            disclosures |= DisclosureType.UserDisclosureAssets;
        }
        if ((flags & 4) == 4)
        {
            disclosures |= DisclosureType.NexusAIDisclosure;
        }
        if ((flags & 8) == 8)
        {
            disclosures |= DisclosureType.CodeReviewFoundAI;
        }
    }
}
internal class ModWarnings
{
    internal enum WarningType
    {
        None = 0,
        NativeAssemblies = 1,
        IsObfuscated = 2,
        NoValidEntryPoint = 4,
        HarmonyUsage = 8,
        IsEarlyAccess = 16,
        ModifiedFile = 32,
        ProCompLayer = 64,
        Incompatible = 128,
        IgnoresDocs = 256,
        ExtensiveReflection = 512,
        ImproperHarmony = 1024,
    }
    private WarningType warnings = WarningType.None;
    internal string otherMessage = "";
    internal string runtimeWarning = "";
    internal string[] nativeAssemblies = [];
    internal bool HasWarnings => (warnings != WarningType.None) || !string.IsNullOrEmpty(otherMessage) || !string.IsNullOrEmpty(runtimeWarning);
    internal bool GetWarning(WarningType type) => (warnings & type) == type;
    internal bool IsPro => GetWarning(WarningType.ProCompLayer);
    internal bool IsSlop => GetWarning(WarningType.NoValidEntryPoint) || GetWarning(WarningType.IgnoresDocs) || GetWarning(WarningType.ExtensiveReflection);


    internal void NativeAssembliesFound(string[] assemblies)
    {
        nativeAssemblies = assemblies;
        warnings |= WarningType.NativeAssemblies;
    }
    internal void Obf() => warnings |= WarningType.IsObfuscated;
    internal void NoValidEntryPoint() => warnings |= WarningType.NoValidEntryPoint;
    internal void HarmonyUsage() => warnings |= WarningType.HarmonyUsage;
    internal void Incompatible() => warnings |= WarningType.Incompatible;
    internal void EAMod() => warnings |= WarningType.IsEarlyAccess;
    internal void ProCompatibility() => warnings |= WarningType.ProCompLayer;

    internal void ReadWarnings(int flags, string other)
    {
        otherMessage = other;
        if ((flags & 1) == 1)
        {
            warnings |= WarningType.IgnoresDocs;
        }
        if ((flags & 2) == 2)
        {
            warnings |= WarningType.ExtensiveReflection;
        }
        if ((flags & 4) == 4)
        {
            warnings |= WarningType.ImproperHarmony;
        }
        if ((flags & 8) == 8)
        {
            warnings |= WarningType.IsObfuscated;
        }
    }
}

public partial class Mod
{

    /// <summary>
    /// true if mod is disabled
    /// </summary>
    public bool isDisabled { get; internal set; }

    /// <summary>
    /// Type of Function to setup
    /// </summary>
    public enum Setup
    {
        /// <summary>
        /// OnNewGame - Called once when new game (not continue old save) is started
        /// </summary>
        OnNewGame,
        /// <summary>
        /// OnMenuLoad - Setup function that is executed once in MainMenu
        /// </summary>
        OnMenuLoad,
        /// <summary>
        /// PreLoad - Phase 1 of mod loading (executed once after GAME scene is loaded)
        /// </summary>
        PreLoad,
        /// <summary>
        /// OnLoad - Phase 2 of mod loading (executed once GAME scene is fully loaded)
        /// </summary>
        OnLoad,
        /// <summary>
        /// PostLoad - Phase 3 of mod loading (executed once after all mods finished with Phase 2)
        /// </summary>
        PostLoad,
        /// <summary>
        /// OnSave - Executed once after game is being saved
        /// </summary>
        OnSave,
        /// <summary>
        /// OnGUI - Works same way as unity OnGUI
        /// </summary>
        OnGUI,
        /// <summary>
        /// Update - Works same way as unity Update
        /// </summary>
        Update,
        /// <summary>
        /// FixedUpdate - Works same way as unity FixedUpdate
        /// </summary>
        FixedUpdate,
        /// <summary>
        /// OnModEnabled - Called once when mod has been enabled in settings
        /// </summary>
        OnModEnabled,
        /// <summary>
        /// OnModDisabled - Called once when mod has been disabled in settings
        /// </summary>
        OnModDisabled,
        /// <summary>
        /// ModSettingsLoaded - Called after saved settings have been loaded from file or after "Reset Settings to default" is pressed
        /// </summary>
        ModSettingsLoaded,
        /// <summary>
        /// ModSettings - All settings and Keybinds should be created here
        /// </summary>
        ModSettings
    }

    //Configuraton flags
    internal ModDisclosures disclosures = new ModDisclosures();
    internal ModWarnings warnings = new ModWarnings();
    internal bool updateAvailable = false;
    internal bool newFormat = false;
    internal bool newEnDisFormat = false;
    internal bool newSettingsFormat = false;
    internal bool menuCallbacks = false;
    internal bool hideResetAllSettings = false;
    internal bool disableWarn = false;
    internal bool hasConflict = false;


    internal int modClassErrors = 0;        //Errors in Update function (Mod class Only).
    internal string compiledVersion;        //MSCLoader version mod was compiled
    internal string fileName;               //Dll filename
    internal MSCLData metadata;             //Local metadata
    internal MetaVersion UpdateInfo;        //Update info

    //Action list
    internal Action A_OnMenuLoad;           //Load in main menu
    internal Action A_OnNewGame;            //When New Game is started
    internal Action A_PreLoad;              //Phase 1 (mod loading)
    internal Action A_OnLoad;               //Phase 2 (mod loading)  
    internal Action A_PostLoad;             //Phase 3 (mod loading)
    internal Action A_OnSave;               //When game saves
    internal Action A_OnGUI;                //Calls unity OnGUI
    internal Action A_Update;               //Calls unity Update
    internal Action A_FixedUpdate;          //Calls unity FixedUpdate
    internal Action A_OnModEnabled;         //When mod has been enabled
    internal Action A_OnModDisabled;        //When mod has been disabled
    internal Action A_ModSettings;          //Mod Settings are created from here
    internal Action A_ModSettingsLoaded;    //When mod settings values have been loaded

    internal string OnNewGameStatus = null; //Custom NewGame progress bar status
    internal string OnPreLoadStatus = null; //Custom PreLoad progress bar status
    internal string OnLoadStatus = null;    //Custom OnLoad progress bar status
    internal string OnPostLoadStatus = null;//Custom PostLoad progress bar status

    internal List<ModSetting> modSettingsList = new List<ModSetting>();
    internal List<ModKeybind> modKeybindsList = new List<ModKeybind>();

    internal string[] AdditionalReferences = [];
    internal string asmGuid = "";

    /// <summary>
    /// Setup selected function for your mod
    /// </summary>
    /// <param name="functionType">Function type</param>
    /// <param name="function">Your own function to execute that type</param>
    public void SetupFunction(Setup functionType, Action function) => SetupFunction(functionType, function, null);

    /// <summary>
    /// Setup selected function for your mod
    /// </summary>
    /// <param name="functionType">Function type</param>
    /// <param name="function">Your own function to execute that type</param>
    /// <param name="customStatusText">Custom status text on loading progress bar (Only in OnNewGame, PreLoad, OnLoad, PostLoad)</param>
    public void SetupFunction(Setup functionType, Action function, string customStatusText)
    {
        newFormat = true;
        if (function == null) return;
        if (function.Method.GetMethodBody().GetILAsByteArray().Length <= 2)
        {
            Console.WriteLine($"[MSCLoader] SetupFunction() warning: [{function.Method.Name}()] set as [Setup.{functionType}] for mod [{ID}] appears to be empty. DO NOT register empty functions, it affects performance. Skipping.");
            return;
        }
        switch (functionType)
        {
            case Setup.OnNewGame:
                if (A_OnNewGame == null)
                    A_OnNewGame = function;
                else
                    ModConsole.Error($"SetupFunction() error for <b>{ID}</b>. You have already created <b>OnNewGame</b> function type.");
                if (!string.IsNullOrEmpty(customStatusText))
                    OnNewGameStatus = customStatusText;
                break;
            case Setup.OnMenuLoad:
                menuCallbacks = true;
                if (A_OnMenuLoad == null)
                    A_OnMenuLoad = function;
                else
                    ModConsole.Error($"SetupFunction() error for <b>{ID}</b>. You have already created <b>OnMenuLoad</b> function type.");
                break;
            case Setup.PreLoad:
                if (A_PreLoad == null)
                    A_PreLoad = function;
                else
                    ModConsole.Error($"SetupFunction() error for <b>{ID}</b>. You have already created <b>PreLoad</b> function type.");
                if (!string.IsNullOrEmpty(customStatusText))
                    OnPreLoadStatus = customStatusText;
                break;
            case Setup.OnLoad:
                if (A_OnLoad == null)
                    A_OnLoad = function;
                else
                    ModConsole.Error($"SetupFunction() error for <b>{ID}</b>. You have already created <b>OnLoad</b> function type.");
                if (!string.IsNullOrEmpty(customStatusText))
                    OnLoadStatus = customStatusText;
                break;
            case Setup.PostLoad:
                if (A_PostLoad == null)
                    A_PostLoad = function;
                else
                    ModConsole.Error($"SetupFunction() error for <b>{ID}</b>. You have already created <b>PostLoad</b> function type.");
                if (!string.IsNullOrEmpty(customStatusText))
                    OnPostLoadStatus = customStatusText;
                break;
            case Setup.OnSave:
                if (A_OnSave == null)
                    A_OnSave = function;
                else
                    ModConsole.Error($"SetupFunction() error for <b>{ID}</b>. You have already created <b>OnSave</b> function type.");
                break;
            case Setup.OnGUI:
                if (A_OnGUI == null)
                    A_OnGUI = function;
                else
                    ModConsole.Error($"SetupFunction() error for <b>{ID}</b>. You have already created <b>OnGUI</b> function type.");
                break;
            case Setup.Update:
                if (A_Update == null)
                    A_Update = function;
                else
                    ModConsole.Error($"SetupFunction() error for <b>{ID}</b>. You have already created <b>Update</b> function type.");
                break;
            case Setup.FixedUpdate:
                if (A_FixedUpdate == null)
                    A_FixedUpdate = function;
                else
                    ModConsole.Error($"SetupFunction() error for <b>{ID}</b>. You have already created <b>FixedUpdate</b> function type.");
                break;
            case Setup.OnModEnabled:
                newEnDisFormat = true;
                if (A_OnModEnabled == null)
                    A_OnModEnabled = function;
                else
                    ModConsole.Error($"SetupFunction() error for <b>{ID}</b>. You have already created <b>OnModEnabled</b> function type.");
                break;
            case Setup.OnModDisabled:
                newEnDisFormat = true;
                if (A_OnModDisabled == null)
                    A_OnModDisabled = function;
                else
                    ModConsole.Error($"SetupFunction() error for <b>{ID}</b>. You have already created <b>OnModDisabled</b> function type.");
                break;
            case Setup.ModSettingsLoaded:
                newSettingsFormat = true;
                if (A_ModSettingsLoaded == null)
                    A_ModSettingsLoaded = function;
                else
                    ModConsole.Error($"SetupFunction() error for <b>{ID}</b>. You have already created <b>ModSettingsLoaded</b> function type.");
                break;
            case Setup.ModSettings:
                newSettingsFormat = true;
                if (A_ModSettings == null)
                    A_ModSettings = function;
                else
                    ModConsole.Error($"SetupFunction() error for <b>{ID}</b>. You have already created <b>ModSettings</b> function type.");
                break;
            default:
                ModConsole.Print("The hell happened here? That's impossible. (Don't bitwise Setup enum)");
                break;
        }
    }

}
#endif