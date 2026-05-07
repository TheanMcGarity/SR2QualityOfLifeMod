using HarmonyLib;
using Il2Cpp;
using Il2CppMonomiPark.SlimeRancher.Options;
using Il2CppSystem.Dynamic.Utils;
using MelonLoader;
using SR2E.Expansion;
using SR2E.Managers;
using SR2E.Utils;
using UnityEngine;
using UnityEngine.InputSystem;

namespace QOLMod;

public class QOLEntryPoint : SR2EExpansionV3
{
    private static InputAction crouchAction;
    
    public override void AfterGameContext(GameContext gameContext)
    {
        gameContext.InputDirector._mainGame._asset.Disable();
        crouchAction = gameContext.InputDirector._mainGame.Map.AddAction("Crouch", binding: "<Keyboard>/leftCtrl");
        gameContext.InputDirector._mainGame._asset.Enable();
        
        SettingsButtonCreator.CreateBinding(
            SettingsButtonCreator.BuiltinSettingsCategory.Bindings_Keyboard,
            SR2ELanguageManger.AddTranslation("Crouch", "b.crouch", "UI"),
            SR2ELanguageManger.AddTranslation("", "b.crouch.desc", "UI"),
            "crouch_button",
            false,
            false,
            false,
            (option, index, change) => { },
            InputActionReference.Create(crouchAction));
    }

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        switch (sceneName)
        {
            case "MainMenuUI":
                var optionCategories = Resources.FindObjectsOfTypeAll<OptionsItemCategory>();
                foreach (var category in optionCategories)
                {
                    switch (category.name)
                    {
                        case "GameSettings":
                            SettingsButtonCreator.ApplyButtons(
                                SettingsButtonCreator.BuiltinSettingsCategory.GameSettings, category); break;
                        case "Display":
                            SettingsButtonCreator.ApplyButtons(SettingsButtonCreator.BuiltinSettingsCategory.Display,
                                category); break;
                        case "Audio":
                            SettingsButtonCreator.ApplyButtons(SettingsButtonCreator.BuiltinSettingsCategory.Audio,
                                category); break;
                        case "BindingsGamepad":
                            SettingsButtonCreator.ApplyButtons(
                                SettingsButtonCreator.BuiltinSettingsCategory.Bindings_Controller, category); break;
                        case "Input":
                            SettingsButtonCreator.ApplyButtons(SettingsButtonCreator.BuiltinSettingsCategory.Input,
                                category); break;
                        case "Gameplay_MainMenu":
                            SettingsButtonCreator.ApplyButtons(
                                SettingsButtonCreator.BuiltinSettingsCategory.Gameplay_MainMenu, category); break;
                        case "BindingsKbm":
                            SettingsButtonCreator.ApplyButtons(
                                SettingsButtonCreator.BuiltinSettingsCategory.Bindings_Keyboard, category); break;
                        case "Video":
                            SettingsButtonCreator.ApplyButtons(SettingsButtonCreator.BuiltinSettingsCategory.Graphics,
                                category); break;
                        default:
                            // There are 2 other categories, but they are console only. 
                            // Also, the Gameplay_InGame is loaded somewhere after GameCore.
                            break;
                    }
                    //MelonLogger.BigError("SR2E TODO", "PLEASE IMPLEMENT THE GAMEPLAY_INGAME SETTINGS CATEGORY");
                }

                SettingsButtonCreator.ApplyModel();
                break;
        }
    }
}