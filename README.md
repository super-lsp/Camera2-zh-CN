# Camera2（简体中文汉化版）

> 本汉化版替换官方 **Camera2**：插件 `id` 保持 `Camera2` 以兼容其他模组，游戏内显示名/主菜单按钮为「相机2」；安装与注意事项见 [docs/安装说明.md](docs/安装说明.md)。

[Camera Plus](https://github.com/Snow1226/CameraPlus) 的从零重写版，重点是更干净、更优化的代码基础。

关于如何正确使用 / 配置 Camera2，请参阅 [**Wiki**](https://github.com/kinsi55/CS_BeatSaber_Camera2/wiki)。

想快速上手、了解 Camera2 大部分能力的“快速入门指南”，请看 [Fefeland 的视频](https://www.youtube.com/watch?v=1ZJFyVqOIrY)！

每个 Release 标题里都会注明它兼容的游戏版本（显然，如果版本刚发布不久，最新版可能还没支持）。如果你需要旧版本游戏的插件——下载一个适配对应版本的旧 Release 就好 🤯

#### 最新下载地址永远在 [Releases 页面](https://github.com/kinsi55/CS_BeatSaber_Camera2/releases)

![设置界面截图](Screenshots/settings.jpg)

#### 汉化界面预览

| 可见性 | 平滑 |
| --- | --- |
| ![可见性](Screenshots/zh-visibility.jpg) | ![平滑](Screenshots/zh-smoothing.jpg) |

| 模组谱面 | 场景 |
| --- | --- |
| ![模组谱面](Screenshots/zh-modmaps.jpg) | ![场景](Screenshots/zh-scenes.jpg) |

| 特效 | 杂项 |
| --- | --- |
| ![特效](Screenshots/zh-effects.jpg) | ![杂项](Screenshots/zh-misc.jpg) |

| 显示 | |
| --- | --- |
| ![显示](Screenshots/zh-display.jpg) | |


### 新功能 / 改进（除非特别说明，所有项目都可以按相机单独配置）

#### 通用
- **开箱即用支持回放（Replays）与 FPFC / FPFC 切换**
- 明显的性能提升，尤其是在墙体密集的谱面上
- FPS 上限（以及未连接头显时的全局 FPS 限制）
- 更多控制物体显示 / 隐藏的选项
	- 墙体可以完全隐藏，而不只是变透明（侧机位很好用）
	- **玩模组谱面时，墙体可以自动变为可见**
	- 可以隐藏地板、音符、粒子等等
- 每个第三人称相机都可以选择跟随或忽略 360° 世界旋转，它不再是一个特殊相机类型

#### 第一人称相机
- 位置平滑会忽略模组谱面施加的旋转，因此[快速旋转的谱面也终于能看了](https://www.youtube.com/watch?v=Nt7ZL50dYpI)
- “强制保持竖直”会尊重谱面旋转：如果谱面把你转成倒立，你的视角相对世界旋转仍然是竖直的

#### 第三人称相机
- 可以选择始终可见 / 隐藏，或仅在游玩时隐藏
- 游戏内预览尺寸可自定义

### 变更

#### 通用
- 配置方案的实现方式改了

在 Camera Plus 里有“配置档（profiles）”，相机隶属于配置档；现在变成了“场景（scenes）”，你可以按场景单独启用或禁用任意相机。场景包括：主菜单、游玩中、观看回放中等等。场景的更多细节见[这里](https://github.com/kinsi55/CS_BeatSaber_Camera2/wiki/Scenes)

#### 第三人称相机
- 移动第三人称相机时，预览会变大，方便你更准确地摆位置。
- 运镜脚本
	- 运镜脚本的格式改了，现在更准确地表达它本来的含义——一组关键帧，而不是一组移动。Camera Plus 的运镜脚本仍然可用，第一次使用时会被自动转换
	- 谱面旋转（360° / 模组谱面）会叠加到运镜脚本上，得到最终的合成运动
	- 一个相机可以指定多个运镜脚本，Camera2 每次会随机挑一个不同的

### 暂未实现的功能（“暂时”™）
- 多人模式相关功能
