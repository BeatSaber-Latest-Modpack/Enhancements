using HMUI;
using System;
using Zenject;
using IPA.Utilities;
using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.Components;
using BeatSaberMarkupLanguage.ViewControllers;
using UnityEngine;
using System.Threading.Tasks;

namespace Enhancements.UI
{
    [ViewDefinition("Enhancements.Views.settings-navigation-view.bsml")]
    [HotReload(RelativePathToLayout = @"..\Views\settings-navigation-view.bsml")]
    public class XSettingsNavigationController : BSMLAutomaticViewController
    {
        public event Action<string, int> DidSelectSettingOption;

        [UIComponent("list")]
        protected CustomListTableData tableList;

        private XLoader _loader;

        [Inject]
        public void Construct(XLoader loader)
        {
            _loader = loader;
        }

        [UIAction("option-selected")]
        protected void OptionSelected(TableView _, int id)
        {
            DidSelectSettingOption?.Invoke(tableList.Data[id].Text.Split('\n')[0], id);
        }

        [UIAction("#post-parse")]
        protected async void Parsed()
        {
            CustomListTableData.CustomCellInfo[] newCustomCellInfo = new CustomListTableData.CustomCellInfo[]
            {
                new CustomListTableData.CustomCellInfo
                (
                    "Changelog\n",
                    "The changelog for Enhancements",
                    await _loader.GetIcon("changelog")
                    
                ),
                new CustomListTableData.CustomCellInfo
                (
                    "Clock\n",
                    "Modify the Clock",
                    await _loader.GetIcon("clock")
                ),
                new CustomListTableData.CustomCellInfo
                (
                    "Timers\n",
                    "Create Reminders In Game!",
                    await _loader.GetIcon("timer")
                ),
                new CustomListTableData.CustomCellInfo
                (
                    "Breaktime\n",
                    "Get Information During Song Breaks!",
                    await _loader.GetIcon("breaktime")
                ),
                new CustomListTableData.CustomCellInfo
                (
                    "Volume\n",
                    "Change Specific Volume Settings",
                    await _loader.GetIcon("volume")
                ),
                new CustomListTableData.CustomCellInfo
                (
                    "Mini Settings\n",
                    "Miscellaneous Tweaks",
                    await _loader.GetIcon("settings")
                )
            };
            foreach (var element in newCustomCellInfo)
            {
                tableList.Data.Add(element);
            }
            tableList.TableView.ReloadData();
            SelectFirstCell();
            _ = ViewControllerMonkeyCleanup();
        }

        protected override void DidActivate(bool firstActivation, bool addedToHierarchy, bool screenSystemEnabling)
        {
            base.DidActivate(firstActivation, addedToHierarchy, screenSystemEnabling);
            _ = ViewControllerMonkeyCleanup();
        }

        public void SelectFirstCell()
        {
            tableList?.TableView.SelectCellWithIdx(0);
        }
        protected override void DidDeactivate(bool removedFromHierarchy, bool screenSystemDisabling)
        {
            base.DidDeactivate(removedFromHierarchy, screenSystemDisabling);
        }

        private async Task ViewControllerMonkeyCleanup()
        {
            var rt = tableList.transform as RectTransform;
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, 25);
            await SiraUtil.Extras.Utilities.PauseChamp;
            foreach (var imageView in tableList.GetComponentsInChildren<ImageView>(true))
            {
                imageView.SetField("_skew", 0f);
                imageView.SetVerticesDirty();
                if (imageView.gameObject.name == "Artwork")
                {
                    imageView.transform.localScale = new Vector3(0.75f, 0.4f, 1f);
                }
            }
        }
    }
}