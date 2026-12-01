using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.Util;
using IPA.Utilities.Async;
using System;
using System.Linq;
using System.Threading.Tasks;
using TMPro;

namespace Camera2.Utils {
	/// <summary>
	/// 中文字体兜底。
	///
	/// BSML 1.12.x 在初始化时会把游戏自带的中日韩 fallback 字体
	/// （NotoSansJP / NotoSansKR / SourceHanSansCN）从主字体上移除，只补一个
	/// Segoe UI；而 Segoe UI 不含中文字形。结果是插件界面里的中文会变成方块。
	///
	/// 这里在系统字体加载完成、主菜单出现之后，把 Windows 自带的中文字体
	/// （微软雅黑 / 宋体等）挂到 BSML 主字体的 fallback 链上，保证中文可显示。
	/// 任何一步失败都只写日志，绝不抛异常、不影响插件加载。
	/// </summary>
	internal static class CjkFontFallback {
		private static readonly string[] CandidateFamilies = {
			"Microsoft YaHei UI",
			"Microsoft YaHei",
			"Microsoft JhengHei UI",
			"SimSun",
		};

		private const int MaxAttempts = 300;
		private const int RetryDelayMs = 100;

		internal static void Init() {
			Task.Run(ApplyWhenReadyAsync);
		}

		private static async Task ApplyWhenReadyAsync() {
			try {
				await FontManager.AsyncLoadSystemFonts();
			} catch(Exception ex) {
				Plugin.Log?.Warn($"CJK font fallback: 系统字体加载失败：{ex.Message}");
				return;
			}

			try {
				await MainMenuAwaiter.WaitForMainMenuAsync();
			} catch(Exception ex) {
				Plugin.Log?.Warn($"CJK font fallback: 等待主菜单失败：{ex.Message}");
				return;
			}

			// BSML 在主菜单初始化后才会把 MainTextFont 赋值，这里轮询等它就绪。
			for(int attempt = 0; attempt < MaxAttempts; attempt++) {
				try {
					bool done = await UnityMainThreadTaskScheduler.Factory.StartNew(ApplyOnMainThread);
					if(done)
						return;
				} catch(Exception ex) {
					Plugin.Log?.Warn($"CJK font fallback: 应用字体失败：{ex.Message}");
					return;
				}

				await Task.Delay(RetryDelayMs);
			}

			Plugin.Log?.Warn("CJK font fallback: 超时仍未拿到 BSML 主字体，已放弃");
		}

		/// <summary>必须在主线程调用。返回 true 表示不再需要重试。</summary>
		private static bool ApplyOnMainThread() {
			TMP_FontAsset mainFont = BeatSaberUI.MainTextFont;
			if(mainFont == null)
				return false;

			var fallbacks = mainFont.fallbackFontAssetTable;
			if(fallbacks == null)
				return true;

			int added = 0;
			foreach(string family in CandidateFamilies) {
				try {
					if(!FontManager.TryGetTMPFontByFamily(family, out TMP_FontAsset font) || font == null)
						continue;

					if(fallbacks.Any(x => x != null && x.name == font.name))
						continue;

					fallbacks.Add(font);
					added++;
				} catch(Exception ex) {
					Plugin.Log?.Warn($"CJK font fallback: 加载字体 \"{family}\" 失败：{ex.Message}");
				}
			}

			if(added > 0)
				Plugin.Log?.Info($"CJK font fallback: 已挂载 {added} 个中文字体到 BSML 主字体");
			else
				Plugin.Log?.Warn("CJK font fallback: 没有找到可用的中文字体（可能需要安装微软雅黑）");

			return true;
		}
	}
}
