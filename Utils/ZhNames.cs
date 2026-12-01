using Camera2.Configuration;

namespace Camera2.Utils {
	/// <summary>
	/// 面向玩家的中文枚举名称（用于下拉框、场景勾选、相机详情等）。
	/// BSML 默认会直接显示枚举成员名，汉化后统一走这里。
	/// </summary>
	internal static class ZhNames {
		internal static string Of(CameraType type) {
			switch(type) {
				case CameraType.FirstPerson:
					return "第一人称";
				case CameraType.Attached:
					return "附着跟随";
				case CameraType.Positionable:
					return "可定位";
				default:
					return type.ToString();
			}
		}

		internal static string Of(WorldCamVisibility visibility) {
			switch(visibility) {
				case WorldCamVisibility.Visible:
					return "显示";
				case WorldCamVisibility.HiddenWhilePlaying:
					return "游玩时隐藏";
				case WorldCamVisibility.Hidden:
					return "隐藏";
				default:
					return visibility.ToString();
			}
		}

		internal static string Of(WallVisiblity visibility) {
			switch(visibility) {
				case WallVisiblity.Visible:
					return "显示";
				case WallVisiblity.Transparent:
					return "半透明";
				case WallVisiblity.Hidden:
					return "隐藏";
				default:
					return visibility.ToString();
			}
		}

		internal static string Of(NoteVisibility visibility) {
			switch(visibility) {
				case NoteVisibility.Hidden:
					return "隐藏";
				case NoteVisibility.Visible:
					return "显示";
				case NoteVisibility.ForceCustomNotes:
					return "强制使用自定义音符";
				default:
					return visibility.ToString();
			}
		}

		internal static string Of(AvatarVisibility visibility) {
			switch(visibility) {
				case AvatarVisibility.Hidden:
					return "隐藏";
				case AvatarVisibility.Visible:
					return "显示";
				case AvatarVisibility.ForceVisibleInFP:
					return "第一人称下强制显示";
				default:
					return visibility.ToString();
			}
		}

		internal static string Of(SceneTypes scene) {
			switch(scene) {
				case SceneTypes.Menu:
					return "主菜单";
				case SceneTypes.MultiplayerMenu:
					return "多人模式菜单";
				case SceneTypes.Playing:
					return "游玩中";
				case SceneTypes.Playing360:
					return "360°/90° 游玩";
				case SceneTypes.PlayingModmap:
					return "模组谱面游玩";
				case SceneTypes.PlayingMulti:
					return "多人游玩";
				case SceneTypes.SpectatingMulti:
					return "多人观战";
				case SceneTypes.Replay:
					return "回放";
				case SceneTypes.FPFC:
					return "FPFC";
				default:
					return scene.ToString();
			}
		}
	}
}
