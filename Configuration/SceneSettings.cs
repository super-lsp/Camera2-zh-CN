using Camera2.Managers;
using Camera2.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Camera2.Configuration {
	public enum SceneTypes {
		Menu,
		MultiplayerMenu,
		Playing,
		Playing360,
		PlayingModmap,
		PlayingMulti,
		SpectatingMulti,
		Replay,
		FPFC
	}

	class ScenesSettings {
		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public Dictionary<SceneTypes, List<string>> scenes = new Dictionary<SceneTypes, List<string>>();

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public Dictionary<string, List<string>> customScenes = new Dictionary<string, List<string>>();

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public Dictionary<KeyCode, string> customSceneBindings = new Dictionary<KeyCode, string>();

		public bool autoswitchFromCustom = false;
		private bool wasLoaded = false;

		public void Load() {
			if(File.Exists(ConfigUtil.ScenesCfg)) {
				try {
					JsonConvert.PopulateObject(File.ReadAllText(ConfigUtil.ScenesCfg), this, JsonHelpers.leanDeserializeSettings);
				} catch(Exception ex) {
					if(!wasLoaded) {
						Plugin.Log.Error($"Failed to load Scenes config, it has been reset:");
						Plugin.Log.Error(ex);

						if(File.Exists($"{ConfigUtil.ScenesCfg}.corrupted"))
							File.Delete($"{ConfigUtil.ScenesCfg}.corrupted");

						File.Move(ConfigUtil.ScenesCfg, $"{ConfigUtil.ScenesCfg}.corrupted");
					} else {
						System.Threading.Tasks.Task.Run(() => WinAPI.MessageBox(IntPtr.Zero, "你的 Scenes.json 格式有误，未能加载。\n\n如果实在不知道怎么修复，直接删掉它即可，下次加载时会重新生成", "Camera2", 0x30));
						return;
					}
				}
			}

			// Populate missing Scenes if the Scenes cfg was outdated
			foreach(SceneTypes foo in Enum.GetValues(typeof(SceneTypes)))
				if(!scenes.ContainsKey(foo))
					scenes.Add(foo, new List<string>());

			wasLoaded = true;
#if !DEV
			Save();
#endif

			// AAaaaa I hate this being here. This needs to go to some better place IMO
			UI.SpaghettiUI.scenesSwitchUI.Update();

			ScenesManager.LoadGameScene(forceReload: true);
		}

		public void Save() {
			if(wasLoaded)
				File.WriteAllText(ConfigUtil.ScenesCfg, JsonConvert.SerializeObject(this, Formatting.Indented));
		}
	}
}
