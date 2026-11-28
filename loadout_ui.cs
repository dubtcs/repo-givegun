using System.Collections.Generic;
using System.Linq;
using MenuLib;
using MenuLib.MonoBehaviors;
using SingularityGroup.HotReload;
using UnityEngine;
using UnityEngine.UIElements;

namespace loadout;

static class LoadoutUI
{
    private static int selected_loadout = 1;
    private static Dictionary<string, REPOSlider> sliders = [];

    static private void FetchItems()
    {
        if (Loadout.mod_enabled.Value && SemiFunc.IsMasterClientOrSingleplayer())
        {
            // Updating to match current loadout in config
            Loadout.SetLoadoutFromString(Loadout.item_list.Value, true);
        }
    }

    static private void ResetValuesToZero()
    {
        foreach (string s in Loadout.loadout.Keys)
        {
            Loadout.loadout[s] = 0;
            sliders[s].value = 0;
        }
    }

    static private void CreateItemEntries(REPOPopupPage menu)
    {
        if (Loadout.IsEnabledAndMaster())
        {
            // Showing presets UI and spacers
            menu.AddElementToScrollView(view => MenuAPI.CreateREPOSpacer(view, size: new Vector2(0, 20)).rectTransform);
            menu.AddElementToScrollView(view =>
            {
                REPOLabel label = MenuAPI.CreateREPOLabel("PRESETS", view, Vector2.zero);
                label.labelTMP.fontSize = 24;
                return label.rectTransform;
            });
            menu.AddElementToScrollView(view =>
                {
                    REPOSlider slider = MenuAPI.CreateREPOSlider("Preset", string.Empty, nv =>
                    {
                        selected_loadout = nv;
                    }, view, default, 1, Loadout.MAX_LOADOUTS, selected_loadout);
                    return slider.rectTransform;
                });
            menu.AddElementToScrollView(view =>
            {
                REPOButton b = MenuAPI.CreateREPOButton("Load Preset", () =>
                {
                    Loadout.SetLoadoutFromString(Loadout.loadouts[selected_loadout - 1], true);
                    foreach (string s in StatsManager.instance.itemDictionary.Keys)
                    {
                        sliders[s].value = Loadout.loadout[s];
                    }
                }, view); // menu.rectTransform.localPosition.x + (585f - 370f)
                return b.rectTransform;
            });
            menu.AddElementToScrollView(view =>
            {
                REPOButton b = MenuAPI.CreateREPOButton("Save Preset", () =>
                {
                    Loadout.loadouts[selected_loadout - 1] = Loadout.GetLoadoutString();
                    Loadout.SavePresets();
                }, view); // 370f
                return b.rectTransform;
            });

            // Showing item count UI and spacers
            menu.AddElementToScrollView(view => MenuAPI.CreateREPOSpacer(view, size: new Vector2(0, 20)).rectTransform);
            menu.AddElementToScrollView(view =>
            {
                REPOLabel label = MenuAPI.CreateREPOLabel("ITEM COUNTS", view, Vector2.zero);
                label.labelTMP.fontSize = 24;
                return label.rectTransform;
            });
            menu.AddElementToScrollView(view =>
            {
                REPOLabel label = MenuAPI.CreateREPOLabel("Set an item quantity to -1 to spawn one for each player.", view, Vector2.zero);
                label.labelTMP.fontSize = 12;
                label.labelTMP.color = Color.gray;
                label.labelTMP.alignment = TMPro.TextAlignmentOptions.Left;
                return label.rectTransform;
            });
            menu.AddElementToScrollView(view =>
                {
                    REPOButton b = MenuAPI.CreateREPOButton("Reset All To Zero", ResetValuesToZero, view);
                    return b.rectTransform;
                }
            );
            menu.AddElementToScrollView(view => MenuAPI.CreateREPOSpacer(view, size: new Vector2(0, 20)).rectTransform);

            sliders.Clear();
            foreach (string s in StatsManager.instance.itemDictionary.Keys)
            {
                menu.AddElementToScrollView(view =>
                {
                    string s2 = Loadout.use_full_names.Value ? s : s.Split(" ", 2).Last();
                    REPOSlider slider = MenuAPI.CreateREPOSlider(s2, string.Empty, nv =>
                    {
                        int value = Loadout.loadout[s];
                        if (int.TryParse(nv.ToString(), out value))
                        {
                            Loadout.loadout[s] = value;
                        }
                    }, view, default, -1, 20, Loadout.loadout[s]);
                    sliders[s] = slider;
                    return slider.rectTransform;
                });
                menu.AddElementToScrollView(scrollView => MenuAPI.CreateREPOSpacer(scrollView, size: new Vector2(0, 10)).rectTransform);
            }
            menu.AddElementToScrollView(scrollView => MenuAPI.CreateREPOSpacer(scrollView, size: new Vector2(0, 20)).rectTransform);
        }
        else
        {
            menu.AddElementToScrollView(view => MenuAPI.CreateREPOSpacer(view, size: new Vector2(0, 20)).rectTransform);
            if (Loadout.IsHost())
            {
                menu.AddElementToScrollView(view =>
                            {
                                REPOLabel label = MenuAPI.CreateREPOLabel("Mod disabled, change in settings.", view, Vector2.zero);
                                label.labelTMP.fontSize = 12;
                                return label.rectTransform;
                            });
            }
            else
            {
                menu.AddElementToScrollView(view =>
                            {
                                REPOLabel label = MenuAPI.CreateREPOLabel("Only the host can apply loadout.", view, Vector2.zero);
                                label.labelTMP.fontSize = 12;
                                return label.rectTransform;
                            });
            }
            menu.AddElementToScrollView(view => MenuAPI.CreateREPOSpacer(view, size: new Vector2(0, 20)).rectTransform);
        }
    }

    static private void OnCloseMenu()
    {
        Loadout.item_list.Value = Loadout.GetLoadoutString();
    }

    static private void Loadout_OpenUI()
    {
        FetchItems();
        REPOPopupPage menu = MenuAPI.CreateREPOPopupPage("Loadout", REPOPopupPage.PresetSide.Right, false, false);
        menu.OpenPage(false);
        menu.onEscapePressed += () =>
        {
            OnCloseMenu();
            return true;
        };
        CreateItemEntries(menu);
        menu.AddElement(parent =>
        {
            REPOButton b = MenuAPI.CreateREPOButton("BACK", () =>
            {
                OnCloseMenu();
                menu.ClosePage(true);
            }, parent, new Vector2(370f, 18f)); // 370f
        });
    }

    static public void CreateMenus()
    {
        MenuAPI.AddElementToEscapeMenu(parent => MenuAPI.CreateREPOButton("Loadout", Loadout_OpenUI, parent, new Vector2(350, 50)));
        MenuAPI.AddElementToLobbyMenu(parent => MenuAPI.CreateREPOButton("Loadout", Loadout_OpenUI, parent, new Vector2(350, 50)));
    }
}