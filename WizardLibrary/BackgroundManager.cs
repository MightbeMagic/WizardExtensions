using BepInEx.Logging;
using DressmakerMods;
using Dummiesman;
using Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace WizardLibrary
{
    public class BackgroundManager
    {
        private Plugin _wizard;
        Dictionary<string, Sprite> ogs;
        Dictionary<string, ArtReplacementDefinition> CurrentArtMods;

        public List<string> Themes;
        public int index;
        private Image NightBackground; //2048 1152
        private Image MainBackground;
        private Image FadeBox;
        private Image ExtraBackground;

        private Image FabricCloset;
        private Image CuttingTable;
        private Image SewingTable;
        private Image Sketchbook;
        private Image Bell;
        private Image Mannequin;
        private ManualLogSource Logger;

        public BackgroundManager(ManualLogSource logger, Plugin plugin)
        {
            this.Logger = logger;
            _wizard = plugin;
        }

        public void InitBackgroundManager()
        {
            try
            {
                Themes = new List<string>();
                Themes.Add("Vanilla");
                NightBackground = Resources.FindObjectsOfTypeAll<Image>().FirstOrDefault(x => x.name == "BackgroundNight");
                var obj = Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault(x => x.GetInstanceID() == 43476);
                Logger.LogInfo($"Main background: {obj.name} {obj.GetInstanceID()}");

                MainBackground = obj.GetComponent<Image>();

                Logger.LogInfo($"Main background: {MainBackground.IsNull()}");
                
                //(x => x.name == "Background" && x.gameObject.GetChildObjects().FirstOrDefault(y => y.name.Equals("BackgroundNight")) != null);

                /*
                FadeBox = GameObject.Instantiate(MainBackground.gameObject).GetComponent<Image>();
                FadeBox.gameObject.transform.SetParent(MainBackground.gameObject.transform);
                FadeBox.color = Color.black;
                FadeBox.gameObject.SetActive(false);
                FadeBox.gameObject.name = "FadeBox";


                ExtraBackground = GameObject.Instantiate(MainBackground.gameObject).GetComponent<Image>();
                ExtraBackground.gameObject.transform.SetParent(MainBackground.gameObject.transform);
                ExtraBackground.gameObject.SetActive(false);

                ExtraBackground.gameObject.name = "ExtraBackground";
                */
                FabricCloset = Resources.FindObjectsOfTypeAll<Image>().FirstOrDefault(x => x.name == "FabricCloset");
                CuttingTable = Resources.FindObjectsOfTypeAll<Image>().FirstOrDefault(x => x.name == "CuttingTable");
                SewingTable = Resources.FindObjectsOfTypeAll<Image>().FirstOrDefault(x => x.name == "SewingTable");
                Sketchbook = Resources.FindObjectsOfTypeAll<Image>().FirstOrDefault(x => x.name == "Sketchbook");
                Bell = Resources.FindObjectsOfTypeAll<Image>().FirstOrDefault(x => x.name == "Bell");
                Mannequin = Resources.FindObjectsOfTypeAll<Image>().FirstOrDefault(x => x.name == "Mannequin");

                ogs = new Dictionary<string, Sprite>();
                ogs.Add("NightBackground", NightBackground.sprite);
                ogs.Add("MainBackground", MainBackground.sprite);


                ogs.Add("FabricCloset", FabricCloset.sprite);
                ogs.Add("CuttingTable", CuttingTable.sprite);
                ogs.Add("SewingTable", SewingTable.sprite);
                ogs.Add("Sketchbook", Sketchbook.sprite);
                ogs.Add("Bell", Bell.sprite);
                ogs.Add("Mannequin", Mannequin.sprite);
            }
            catch (Exception e)
            {
                Logger.LogInfo($"init background manager failed Exception:\n {e}");
            }
            
        }

        public void SetDefaultSprites()
        {
            MainBackground.sprite = ogs["MainBackground"];
            NightBackground.sprite = ogs["NightBackground"];


            FabricCloset.sprite = ogs["FabricCloset"];
            CuttingTable.sprite = ogs["CuttingTable"];
            SewingTable.sprite = ogs["SewingTable"];
            Sketchbook.sprite = ogs["Sketchbook"];
            Bell.sprite = ogs["Bell"];
            Mannequin.sprite = ogs["Mannequin"];
        }

        public void ChangeToNight()
        {

            NightBackground.color = Color.white.WithAlpha(1f);
        }

        public void ChangeToDay()
        {
            NightBackground.color = Color.white.WithAlpha(0f);
        }

        public void SetTheme(string themeName)
        {
            if (!Themes.Contains(themeName))
            {
                Logger.LogInfo($"Theme name {themeName} not recognized.");
                return;
            }
            if (themeName.Equals("Vanilla"))
            {
                SetDefaultSprites();
                return;
            }

            var mod = _wizard.RetrieveSpellList(themeName);

            Texture2D temp;
            if (mod.theme.MainBackground.IsNull())
            {
                MainBackground.sprite = ogs["MainBackground"];
            }
            else
            {
                temp = ImageLoader.LoadTexture(Path.Combine(mod.filePath, mod.theme.MainBackground));
                MainBackground.sprite = Sprite.Create(temp, new Rect(0, 0, temp.width, temp.height), new Vector2(0.5f, 0.5f), 100.0f);
            }

            if (mod.theme.NightBackground.IsNull())
            {
                NightBackground.sprite = ogs["NightBackground"];
            }
            else
            {
                temp = ImageLoader.LoadTexture(Path.Combine(mod.filePath, mod.theme.NightBackground));
                NightBackground.sprite = Sprite.Create(temp, new Rect(0, 0, temp.width, temp.height), new Vector2(0.5f, 0.5f), 100.0f);
            }

            if (mod.theme.FabricCloset.IsNull())
            {
                FabricCloset.sprite = ogs["FabricCloset"];
            }
            else
            {
                temp = ImageLoader.LoadTexture(Path.Combine(mod.filePath, mod.theme.FabricCloset));
                FabricCloset.sprite = Sprite.Create(temp, new Rect(0, 0, temp.width, temp.height), new Vector2(0.5f, 0.5f), 100.0f);
            }

            if (mod.theme.CuttingTable.IsNull())
            {
                CuttingTable.sprite = ogs["CuttingTable"];
            }
            else
            {
                temp = ImageLoader.LoadTexture(Path.Combine(mod.filePath, mod.theme.CuttingTable));
                CuttingTable.sprite = Sprite.Create(temp, new Rect(0, 0, temp.width, temp.height), new Vector2(0.5f, 0.5f), 100.0f);
            }

            if (mod.theme.SewingTable.IsNull())
            {
                SewingTable.sprite = ogs["SewingTable"];
            }
            else
            {
                temp = ImageLoader.LoadTexture(Path.Combine(mod.filePath, mod.theme.SewingTable));
                SewingTable.sprite = Sprite.Create(temp, new Rect(0, 0, temp.width, temp.height), new Vector2(0.5f, 0.5f), 100.0f);
            }

            if (mod.theme.Sketchbook.IsNull())
            {
                Sketchbook.sprite = ogs["Sketchbook"];
            }
            else
            {
                temp = ImageLoader.LoadTexture(Path.Combine(mod.filePath, mod.theme.Sketchbook));
                Sketchbook.sprite = Sprite.Create(temp, new Rect(0, 0, temp.width, temp.height), new Vector2(0.5f, 0.5f), 100.0f);
            }

            if (mod.theme.Bell.IsNull())
            {
                Bell.sprite = ogs["Bell"];
            }
            else
            {
                temp = ImageLoader.LoadTexture(Path.Combine(mod.filePath, mod.theme.Bell));
                Bell.sprite = Sprite.Create(temp, new Rect(0, 0, temp.width, temp.height), new Vector2(0.5f, 0.5f), 100.0f);
            }

            if (mod.theme.Mannequin.IsNull())
            {
                Mannequin.sprite = ogs["Mannequin"];
            }
            else
            {
                temp = ImageLoader.LoadTexture(Path.Combine(mod.filePath, mod.theme.Mannequin));
                Mannequin.sprite = Sprite.Create(temp, new Rect(0, 0, temp.width, temp.height), new Vector2(0.5f, 0.5f), 100.0f);
            }
        }

        /*
        public void SetThemeArtModApi(string themeName)
        {
            if (!Themes.Contains(themeName))
            {
                Logger.LogInfo($"Theme name {themeName} not recognized.");
                return;
            }
            if (themeName.Equals("Vanilla"))
            {
                SetDefaultSprites();
                return;
            }

            var mod = _wizard.RetrieveSpellList(themeName);

            Texture2D temp;
            if (mod.theme.MainBackground.IsNull())
            {
                MainBackground.sprite = ogs["MainBackground"];
            }
            else
            {
                //ideally this would be a "replace" in ArtModApi
                if (CurrentArtMods.Any(x => x.Key == "MainBackground"))
                {
                    ArtModApi.Remove(CurrentArtMods["MainBackground"]);
                }
                

                temp = ImageLoader.LoadTexture(Path.Combine(mod.filePath, mod.theme.MainBackground));
                MainBackground.sprite = Sprite.Create(temp, new Rect(0, 0, temp.width, temp.height), new Vector2(0.5f, 0.5f), 100.0f);
            }

            if (mod.theme.NightBackground.IsNull())
            {
                NightBackground.sprite = ogs["NightBackground"];
            }
            else
            {
                temp = ImageLoader.LoadTexture(Path.Combine(mod.filePath, mod.theme.NightBackground));
                NightBackground.sprite = Sprite.Create(temp, new Rect(0, 0, temp.width, temp.height), new Vector2(0.5f, 0.5f), 100.0f);
            }

            if (mod.theme.FabricCloset.IsNull())
            {
                FabricCloset.sprite = ogs["FabricCloset"];
            }
            else
            {
                temp = ImageLoader.LoadTexture(Path.Combine(mod.filePath, mod.theme.FabricCloset));
                FabricCloset.sprite = Sprite.Create(temp, new Rect(0, 0, temp.width, temp.height), new Vector2(0.5f, 0.5f), 100.0f);
            }

            if (mod.theme.CuttingTable.IsNull())
            {
                CuttingTable.sprite = ogs["CuttingTable"];
            }
            else
            {
                temp = ImageLoader.LoadTexture(Path.Combine(mod.filePath, mod.theme.CuttingTable));
                CuttingTable.sprite = Sprite.Create(temp, new Rect(0, 0, temp.width, temp.height), new Vector2(0.5f, 0.5f), 100.0f);
            }

            if (mod.theme.SewingTable.IsNull())
            {
                SewingTable.sprite = ogs["SewingTable"];
            }
            else
            {
                temp = ImageLoader.LoadTexture(Path.Combine(mod.filePath, mod.theme.SewingTable));
                SewingTable.sprite = Sprite.Create(temp, new Rect(0, 0, temp.width, temp.height), new Vector2(0.5f, 0.5f), 100.0f);
            }

            if (mod.theme.Sketchbook.IsNull())
            {
                Sketchbook.sprite = ogs["Sketchbook"];
            }
            else
            {
                temp = ImageLoader.LoadTexture(Path.Combine(mod.filePath, mod.theme.Sketchbook));
                Sketchbook.sprite = Sprite.Create(temp, new Rect(0, 0, temp.width, temp.height), new Vector2(0.5f, 0.5f), 100.0f);
            }

            if (mod.theme.Bell.IsNull())
            {
                Bell.sprite = ogs["Bell"];
            }
            else
            {
                temp = ImageLoader.LoadTexture(Path.Combine(mod.filePath, mod.theme.Bell));
                Bell.sprite = Sprite.Create(temp, new Rect(0, 0, temp.width, temp.height), new Vector2(0.5f, 0.5f), 100.0f);
            }

            if (mod.theme.Mannequin.IsNull())
            {
                Mannequin.sprite = ogs["Mannequin"];
            }
            else
            {
                temp = ImageLoader.LoadTexture(Path.Combine(mod.filePath, mod.theme.Mannequin));
                Mannequin.sprite = Sprite.Create(temp, new Rect(0, 0, temp.width, temp.height), new Vector2(0.5f, 0.5f), 100.0f);
            }
        }
        */
        internal void RegisterTheme(string modName)
        {
            Themes.Add(modName);
        }
    }

    class ArtEqualityComparer : IEqualityComparer<ArtReplacementDefinition>
    {
        public bool Equals(ArtReplacementDefinition x, ArtReplacementDefinition y)
        {
            return x.Kind == y.Kind
                && x.MaterialIndex == y.MaterialIndex
                && x.ObjectPath == y.ObjectPath
                && x.Portrait == y.Portrait
                && x.PortraitIndex == y.PortraitIndex
                && x.Priority == y.Priority
                && x.Scene == y.Scene
                && x.TextureProperty == y.TextureProperty;
        }

        public int GetHashCode(ArtReplacementDefinition obj)
        {
            return obj.GetHashCode();
        }
    }

}
