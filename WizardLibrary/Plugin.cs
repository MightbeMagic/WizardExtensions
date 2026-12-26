using BepInEx;
using DressmakerMods;
using Dummiesman;
using Framework;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;
using Yarn;
using Yarn.Unity;
using static Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics;

namespace WizardLibrary
{
    [BepInPlugin("ambrosia.wizardlibrary", "Wizard Library", "0.4.0")]
    [BepInDependency("yuu.dressmaker.mods")]
    public class Plugin : BaseUnityPlugin
    {
        private static ModContext mod;
        private string cycleThemeId = "ambrosia.cycletheme";

        private DialogueRunner yarn;
        public BackgroundManager backgroundManager;


        private Image CharacterPortrait;
        private TextMeshProUGUI CharacterName;
        public string Folder;
        public string ModLoaderFolder;
        public List<SpellList> Spells;

        //Audio
        private IDisposable ready;
        private IDisposable hiddenTrack;
        private List<AssetBundle> bundles;
        private List<string> currentCustomSoundtracks;
        private List<IDisposable> addedTracks;
        

        private void Awake()
        {
            backgroundManager = new BackgroundManager(Logger, this);
            mod = ModLoaderApi.Register(this, new ModInfo { Author = "AmbrosiaFae", Name = "Wizard Library" });

            mod.Track(ModKeybindApi.Register(mod.Id, cycleThemeId, "Cycle Shop Theme", KeyCode.Alpha6));

            Folder = Path.GetDirectoryName(Info.Location);
            var file = new FileInfo(Folder);
            
            var findFolder = file.Directory;
            do
            {
                findFolder = findFolder.Parent;

                Logger.LogInfo(findFolder.FullName);
            }
            while (findFolder.Name != "Dressmaker");
            //Navigates to Yuuma's Modloader Mod folder
            ModLoaderFolder = Path.Combine(findFolder.ToString(), "Mods");
            currentCustomSoundtracks = new List<string>();
            addedTracks = new List<IDisposable>();
            bundles = new List<AssetBundle>();
            ModLifecycleApi.Subscribe(mod, ModLifecycleEvent.SaveLoaded, x => InitLibrary());
            Spells = new List<SpellList>();

        }
        float delay = 0.3f;
        float delayTimer = 0f;
        private void Update()
        {
            delayTimer -= Time.deltaTime;
            if (ModKeybindApi.WasPressed(mod.Id + "." + cycleThemeId) && delayTimer <= 0f)
            {
                Logger.LogInfo("cycled");
                delayTimer = delay;
                CyclePortal();
            }
        }

        private void LoadSpells()
        {
            DirectoryInfo dir = new DirectoryInfo(ModLoaderFolder);
            var spelllists = dir.GetFiles( "spelllist.json", SearchOption.AllDirectories);


            Logger.LogInfo("LOADING SPELLS");
            foreach (var item in spelllists)
            {
                var stream = File.ReadAllText(item.FullName);
                try
                {
                    SpellList? spell = JsonConvert.DeserializeObject<SpellList>(stream);
                    spell.filePath = item.Directory.FullName;

                    if (spell.theme != null)
                    {
                        backgroundManager.RegisterTheme(spell.mod);
                    }
                    Logger.LogInfo($"spell list for {spell.mod} loaded\n" + spell);
                    Logger.LogInfo(spell.filePath);
                    Spells.Add(spell);
                }
                catch(Exception e)
                {
                    Logger.LogInfo(e);
                }
            }
        }

        public void InitLibrary()
        {
            backgroundManager.InitBackgroundManager();
            var character = Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault(x => x.name == "Character");
            CharacterPortrait = character.GetChildObjects().First(x => x.name == "Sprite").GetComponent<Image>();
            CharacterName = character.GetChildObjects().First(x => x.name == "Name").GetComponent<TextMeshProUGUI>();
            yarn = Resources.FindObjectsOfTypeAll<DialogueRunner>().FirstOrDefault();
            yarn.AddCommandHandler("CastNight", backgroundManager.ChangeToNight);
            yarn.AddCommandHandler("CastDay", backgroundManager.ChangeToDay);
            yarn.AddCommandHandler<string, string, string>("Summon", SummonNpc);
            yarn.AddCommandHandler<string, string>("SummonFamiliar", SummonVanillaClient);
            yarn.AddCommandHandler<string, string>("CallForth", CallForthName);


            yarn.AddFunction<string, string, bool>("ScryFlag", ScryFlag);
            yarn.AddCommandHandler<string, string, bool>("TransmuteFlag", TransmuteFlag);

            yarn.AddCommandHandler<string, string>("Disintegrate", DisintegrateVariable);

            yarn.AddFunction<string, string, int>("ScryCounter", ScryCounter);
            yarn.AddCommandHandler<string, string, int>("TransmuteCounter", TransmuteCounter);

            LoadSpells();
            //yarn.AddCommandHandler<string, string>("SetSongFromFile", SetSongFromFile);
            //yarn.AddCommandHandler("ReturnToDefaultSoundtrack", ReturnToDefaultSoundtrack);
            
            Logger.LogInfo("Wizard Library set up complete.");
        }

        public void CyclePortal()
        {
            backgroundManager.index++;
            if (backgroundManager.index >= backgroundManager.Themes.Count) backgroundManager.index = 0;
            backgroundManager.SetTheme(backgroundManager.Themes[backgroundManager.index]);
        }

        public void Teleport(string modName)
        {
            backgroundManager.SetTheme(modName);
        }

        public bool ScryFlag(string modName, string flag)
        {
            return mod.SaveData.Read<bool>($"{modName}.{flag}");
        }

        public void TransmuteFlag(string modName, string flag, bool value)
        {
            mod.SaveData.Write($"{modName}.{flag}", value);
        }

        public void DisintegrateVariable(string modName, string flag)
        {
            mod.SaveData.Delete($"{modName}.{flag}");
        }

        public int ScryCounter(string modName, string counter)
        {
            return mod.SaveData.Read<int>($"{modName}.{counter}");
        }

        public void TransmuteCounter(string modName, string counter, int value)
        {
            mod.SaveData.Write($"{modName}.{counter}", value);
        }

        public void SummonNpc(string modname, string npcName, string expression)
        {
            var mod = RetrieveSpellList(modname);

            if (mod.IsNull())
            {
                Logger.LogError($"{modname} is missing from spelllist! ensure the spelllist.json file exists for ${modname}.");
            }

            Logger.LogInfo(mod.GetNpcExpression(npcName, expression));
            try
            {
                CharacterName.text = mod.GetNpcName(npcName);
                Texture2D tst = ImageLoader.LoadTexture(Path.Combine(mod.filePath, mod.GetNpcExpression(npcName, expression)));

                var temp = Sprite.Create(tst, new Rect(0, 0, tst.width, tst.height), new Vector2(0.5f, 0.5f), 100.0f);

                CharacterPortrait.sprite = temp;
            }
            catch (Exception e)
            {
                Logger.LogInfo(e.ToString());
            }
        }

        public void CallForthName(string modname, string npcName)
        {
            var mod = RetrieveSpellList(modname);

            if (mod.IsNull())
            {
                Logger.LogError($"{modname} is missing from spelllist! ensure the spelllist.json file exists for ${modname}.");
            }

            CharacterName.text = mod.GetNpcName(npcName);
        }

        public void SummonVanillaClient(string npcName, string expression)
        {
            var character = CharacterDefinition.AllCharacterDefinitions.FirstOrDefault(x=> x.name.Equals(npcName, StringComparison.InvariantCultureIgnoreCase));
            CharacterName.text = character.name;
            
            switch(expression.Trim().ToLower())
            {
                case "happy":
                    CharacterPortrait.sprite = character.happySprite;
                    break;
                case "sad":
                    CharacterPortrait.sprite = character.sadSprite;
                    break;
                case "neutral":
                    CharacterPortrait.sprite = character.sprite;
                    break;
            }

        }

        public SpellList RetrieveSpellList(string modName)
        {
            return Spells.FirstOrDefault(x => x.mod == modName);
        }

        /*
        [YarnCommand("SetSongFromFile")]
        public void SetSongFromFile(string fileName, string songName)
        {
            try
            {
                if (fileName.IsNullOrWhiteSpace())
                {
                    Logger.LogError("File Path was invalid - could not load music.");
                }

                if (!currentCustomSoundtracks.Contains($"wizardlibrary.{songName}"))
                {
                    var newBundle = AssetBundle.LoadFromFile(Path.Combine(ModLoaderFolder, fileName));
                    newBundle.name = $"{fileName}";
                    bundles.AddIfNotContained(newBundle);
                }

                AudioClip clip = bundles.First(x => x.name.Equals(fileName)).LoadAsset<AudioClip>(songName);
                if (clip == null)
                {
                    Logger.LogError($"Could not load music from {fileName}/{songName}.");
                    return;
                }
                ready = SoundtrackModApi.WhenReady(() =>
                {
                    currentCustomSoundtracks.Add($"wizardlibrary.{songName}");
                    addedTracks.AddIfNotContained(SoundtrackModApi.RegisterTrack($"wizardlibrary.{songName}", clip));
                    AudioClip[] originals = SoundtrackModApi.GetOriginalTracks();
                    if (originals.Length > 0)
                        hiddenTrack = SoundtrackModApi.SuppressTrack(originals[0]);

                });
            }
            catch (Exception e)
            {
                Logger.LogInfo(e.ToString());
            }

            
        }

        [YarnCommand("ReturnToDefaultSoundtrack")]
        public void ReturnToDefaultSoundtrack()
        {
            if (addedTracks.IsEmpty())
            {
                Logger.LogError("No custom soundtrack playing - skipping.");
                return;
            }
            ready = SoundtrackModApi.WhenReady(() =>
            {
                foreach (var item in currentCustomSoundtracks)
                {
                    SoundtrackModApi.RemoveTrack(item);
                }
                foreach (var item in addedTracks)
                {
                    item.Dispose();
                }

                hiddenTrack.Dispose();
            });
        }
        */
        private void OnDestroy()
        {
            ready?.Dispose();
            hiddenTrack?.Dispose(); 
            foreach (var item in addedTracks)
            {
                item.Dispose();
            }
            foreach (var item in bundles)
            {
                item.Unload(false);
            }
        }

    }
}
