# 功能、Player、图形与性能测试

本指南使用 `master` 的同一个 checkout，执行八个插件的核心、平台、图形、Player 与性能测试。

## ACC 0.6.2 主面板阈值编辑

完整集成工程复用 0.6.1 的 EditMode 命令。`PanelThresholdEditsPersistSupportUndoAndUpdateDecision` 检查面板写入、判定翻转、撤销、重做、卸载重读以及输入范围。[测试记录](VerificationResults.json)

## ACC 0.6.1 配色阈值

沿用 0.6.0 的隔离 core 与完整 SDK 工程，在 D3D11 运行全部非性能 EditMode 用例。完整工程的 `MeasuredComparisonRequiresSavingsAndAllAppearanceLimits` 分别检查无样本、恰好达标、节省不足、平均误差和局部误差过大。[结果与源指纹](VerificationResults.json)

## ACC 0.6.0 配色生成

Windows D3D11 的 core 范围通过 77/77 项；SDK、MA、NDMF 与 lilToon 完整组合通过 125/125 项，包含 core。另将区域 Shader 放在 `Assets` 源码目录，两个前向通道的编译检查均通过。按默认开启 → 关闭并重新生成 → 切换分类 → 再开启检查作者材质、曲线与设置的恢复。[命令与证据](Verification/ACCColorOptimization/README.md)

## 环境和结果索引

配置另一台云机器时，直接使用[可复制的安装与测试提示词](UnityCloudSetupPrompt.md)。

固定 Editor **2022.3.22f1**、UTF **1.1.33**、NUnit **1.0.6**；完整依赖组合为真实
SDK Base/Avatars **3.8.2**、MA **1.18.0**、NDMF **1.11.0**。当前云工具链使用
共享 XDG `/workspace/unitybox-setup/unity/interactive`；机器授权与 Hub 复用见[环境流程](UnityEnvironment.md)。

当前六类组件的真实升级、手动迁移和源配置保全检查见
[Component References 记录](Verification/ComponentReferences/README.md)；
[ASS 0.9.1 导入安全记录](Verification/ASSImportSafety/README.md)保留该历史版本的范围。
[验证结果](VerificationResults.json)记录当前插件的功能、程序集、Player、图形和退出码；
[原生结果](UnityNativeResults.json)保留 NUnit 运行与源内容指纹；
[性能报告](Performance.md)和[原始测量](PerformanceResults.json)记录规模与串行样本。
每个依赖范围是一次独立执行，同一核心用例在不同范围重复运行；按各次运行记录计数。

## ACC 0.5.5 实时规则预览

验证连续更换/清空全局 Replacement、精准规则增删/改槽/跨 Renderer 与空槽重采样、空规则会话保留、原始材质拷贝隔离、规则 Undo/Redo、实际 Inspector 提交（包括非当前变体和多选）与多 Inspector 重绘。复跑 ACC 完整 core、真实 SDK/MA/NDMF 集成和图形/Prefab Stage 范围；保存/还原/源字节保全保持覆盖。新旧版本的实际执行身份分别保留，命令见[实时预览验证](Verification/ACCLiveVariantPreview/README.md)。

## ACC 0.5.4 材质变体预览（历史执行）

使用真实 Renderer / AnimationMode 验证全局与精准覆盖、空槽、先还原再切换、同名分组隔离、选择变化、外部 AnimationMode 保护、Undo/Redo、Scene/Prefab 保存重载与字节/metadata/配置保全。图形范围打开同组变体和本体 Inspector，验证绘制不结束共享会话；Prefab Stage 单独检查实际保存。隔离工程命令与本机真实依赖范围见[预览验证记录](Verification/ACCVariantPreview/README.md)。不将历史 Player/性能计数记为本次执行。

## ASS 0.9.14 防御预算

`GeneratedDefenseBudgetKeepsEachStatisticAtItsOwnCap` 改为调用真实 SDK
`AvatarPerformance.CalculatePerformanceStats`，断言「最大粒子总数」「网格粒子三角形总数」
「光源」三项均精确等于 `int.MaxValue`。此前的自检按 `lights.maxLights` 直接累加，漏掉了
SDK 的 `min(maxParticles, maxLights)` 口径，导致游戏内光源数未达标而测试误报通过。
0.9.14 增加专用光载体系统修正。系统 TEMP 下统一 scratch 根中的独立工程用反射探针调用
真实 SDK 统计复验三项，见[预算验证](Verification/ASSDefenseBudget/README.md)。

## ASS 0.9.13 防御预算（历史发布）

三项预算各自独立，粒子数与网格三角形数用两段粒子计划同时达到上限；光源预算当时挂在拆分
系统首个系统上，受 `min(maxParticles, maxLights)` 限制只到约一半，见 0.9.14 修正。

## ASS 0.9.12 素材压缩（历史发布）

四个随包音频导入测试增加 Vorbis / Quality=0.01 断言，保留后台加载、样本和加载类型检查。
重跑 core 与 SDK/NDMF 功能范围，包括 Logo 流送和 SDK 音频上传校验。PNG 优化核对原始
1638×1638 RGBA 像素、非 IDAT metadata、TextureImporter 和 GUID 不变；四个 MP3 源字节不变。
真实结果及发布 ZIP 检查见[素材压缩验证](Verification/ASSResourceCompression/README.md)。

## ASS 0.9.11 Overlay Logo 流送

Logo metadata 正式纳入发布并同时开启 Mip Maps / Streaming Mip Maps；现有 GUID 保持。
新增 4 组生成回归覆盖 SDK/NDMF 标记路径与 Overlay 激活/未激活组合：确认材质真实引用 Logo，
遍历全部 Renderer 贴图并检查 `!mipmapEnabled || streamingMipmaps`，比较源图片、GUID 与 metadata。
另用隔离贴图验证非流送负例会被发现、启用流送后通过，不修改源 Logo 或用户资源。
执行命令、依赖范围、实际结果与发布 ZIP 校验见[验证记录](Verification/ASSLogoStreaming/README.md)。

## ASS 0.9.10 时间行数值框修正

0.9.9 的滑块使用自带数值框的 `EditorGUI.Slider`，每行显示两个数值框；0.9.10 改用
`GUI.HorizontalSlider`，只保留一个延迟数值框。动态范围、提交路径、旧值只读绘制与
禁用防御默认关闭均保持。执行与源码指纹见
[滑块与默认防御验证](Verification/ASSSliderDefense/README.md)。

## ASS 0.9.9 混合滑块与禁用防御默认值（历史发布）

0.9.9 首次把手势时间三行改为滑块与延迟数值框，并恢复「禁用防御」默认关闭：新建组件/Reset
生成受密码保护的防御层，旧组件已存值不变。滑块当时使用 `EditorGUI.Slider`，与延迟数值框
叠加成两个数值框，0.9.10 修正。

| ASS 0.9.9 专项范围 | 实际结果 |
| --- | --- |
| core | 116 用例：114 通过，2 个预先存在的 Windows `MAX_PATH` 迁移用例失败（`a1930d6` 基线同样失败） |
| graphics | 1/1 通过，真实窗口绘制旧值不写回 |
| SDK（VRChat + NDMF） | 48/48 通过 |

## ASS 0.9.8 相等时间边界

当前时间规则为保持不短于容错，允许0.3s/0.3s等相等配置。Inspector提交编辑与生成副本
使用同一规则；默认仍为0.5s/0.3s，旧源字段绘制时保留，显式修正支持Undo/Redo。
原生Animator覆盖60/90/120Hz下的连续保持、错误中断重计和短保持遍历；
执行与源码指纹见[相等时间验证](Verification/ASSTimingEquality/README.md)。
普通小型粒子的SDK统计探针另行记录4种对象/激活组合，源字段保持；该探针不计入NUnit用例数。

## ASS 0.9.8 专项执行结果

| ASS 专项范围 | 实际结果 |
| --- | --- |
| ass-equal-core | 108/108 通过，1 个测试程序集 |
| ass-equal-sdk | 151/151 通过，2 个测试程序集 |
| ass-equal-full | 156/156 通过，3 个测试程序集 |
| ass-equal-graphics | 3/3 通过，1 个测试程序集 |
| ass-equal-serial | 8/8 通过，1 个测试程序集 |
| Linux Player | 2 个场景、252 帧、13 次输出检查通过；源配置 1 个保留 |
| 打包工具 | 23/23 通过；8 个当前 ZIP 与源码及 metadata 一致 |

## ASS 0.9.7 时间 UI 与混淆输出（历史发布）

该版执行见[时间与混淆验证](Verification/ASSTimingObfuscation/README.md)：提交时间约束与Undo、
旧值绘制保全、Standalone/SDK/NDMF的真实诱饵开关、Contact保护、最终回调、图形和运行输出。
词池保持0.9.6原样。

## ASS 0.9.7 专项执行结果

| ASS 专项范围 | 实际结果 |
| --- | --- |
| ass-obfuscation-core | 102/102 通过，1 个测试程序集 |
| ass-obfuscation-sdk | 145/145 通过，2 个测试程序集 |
| ass-obfuscation-full | 150/150 通过，3 个测试程序集 |
| ass-obfuscation-graphics | 3/3 通过，1 个测试程序集 |
| ass-obfuscation-serial | 8/8 通过，1 个测试程序集 |
| Linux Player | 2 个场景、252 帧、13 次输出检查通过；源配置 1 个保留 |
| 打包工具 | 23/23 通过；8 个当前 ZIP 与源码及 metadata 一致 |

## ASS 0.9.6 WD On 与表情复位

该版专项记录见[ASS WD On 验证](Verification/ASSWriteDefaultsOn/README.md)。全部新状态固定
On，不匹配原 FX；原用户状态及源资源保留。回归覆盖表情85→空 Neutral复位、原 Off 图保持、
显式归零、NDMF最终图、密码/超时/Restart、实际Player与串行性能。

## ASS 0.9.5 音频上传基线

该版专项执行记录见[ASS 音频上传校验](Verification/ASSAudioUpload/README.md)，包含真实 SDK
校验的拒绝/允许对照、两个开关的全部组合及 NDMF 最终图。音频导入 metadata 随插件发行，
原 MP3、Runtime 脚本身份、场景及其它插件保持。

## ASS 0.9.5 专项执行结果

| ASS 专项范围 | 实际结果 |
| --- | --- |
| ass-audio-core | 80/80 通过，1 个测试程序集 |
| ass-audio-sdk | 121/121 通过，2 个测试程序集 |
| ass-audio-full | 123/123 通过，3 个测试程序集 |
| Linux Player | 2 个场景、252 帧、13 次输出检查通过；源配置 1 个保留 |
| 打包工具 | 23/23 通过；8 个当前 ZIP 与源码及 metadata 一致 |

## ASS 0.9.6 专项执行结果

| ASS 专项范围 | 实际结果 |
| --- | --- |
| ass-wdon-core | 87/87 通过，1 个测试程序集 |
| ass-wdon-sdk | 128/128 通过，2 个测试程序集 |
| ass-wdon-full | 132/132 通过，3 个测试程序集 |
| ass-wdon-serial | 7/7 通过，1 个测试程序集 |
| Linux Player | 2 个场景、252 帧、13 次输出检查通过；源配置 1 个保留 |
| 打包工具 | 23/23 通过；8 个当前 ZIP 与源码及 metadata 一致 |

## 执行结果与归档

`7cd4b40` 的八插件完整基线（ASS0.9.4，各依赖范围分别计数）：

| 范围 | 实际结果 |
| --- | --- |
| 纯 Unity 核心 | 417/417 通过 |
| SDK | 498/498 通过 |
| 完整 MA/NDMF | 597/597 通过 |
| 图形与 Prefab Stage | 10/10 通过 |
| 独立串行性能 | 40/40 通过，61 条测量 |
| Linux Player | 构建与运行通过；13 个场景、1,557 帧、4,807 次输出检查；源配置 3 个保留 |
| Python 工具与打包 | 44/44、21/21 通过 |
| 真实旧资源全 Assets 升级 | 五种消费者通过；一次确认、取消保全、所属类型恢复和逐批备份通过 |


[验证结果](VerificationResults.json)记录本轮最终源码的实际通过数、测试程序集、运行标识、
命令、退出码和源文件指纹。关键 NUnit XML 使用标准 gzip 归档，Player 的构建、执行与
流水线 JSON 一起保存在 `Docs/Verification/`，索引记录归档路径和 SHA256。

功能、图形、Player 和串行基准分别执行。纯 Unity、SDK 和完整 MA/NDMF 范围会重复执行
核心用例，各范围分别计数。历史数据通过原提交和运行标识定位；重新准备工程后按新快照
执行并生成新结果。

## 当前整项目升级与源配置检查

ACC0.5.3、AO0.3.3、ASS0.9.8、Viseme0.2.3 的 Tools 菜单确认一次后扫描整个 Assets，
自动匹配所属组件；取消时不扫描或写入。恢复使用原有 Editor 程序集，测试不注入额外模块。
检查无选区限制、自动类型/GUID关联、陌生/重复组件保留、全部备份与 GUID 字节跨度。
干净已保存 Scene/Prefab Stage 在操作后恢复；未保存编辑及依赖保持。

ACC 保留完整 Avatar 面板；检查单一菜单入口、核心动画行为、MA 安装、参数预算与 Undo/Redo。
全库功能、图形、Player 与性能执行记录见[验证索引](VerificationResults.json)及
[当前升级证据](Verification/ComponentReferences/README.md)。历史 selected-resource API 记录按原版本保留。

## ASS 0.9.1 导入与配置保全（历史发布）

该版移除旧 ASS 自动迁移器、启动/导入扫描、GUID 改写、场景重载及修复菜单/API，并停止
组件加载时的 OnValidate 参数纠正。测试在隔离工程比较导入、打开前后的 Scene/Prefab
字节、脚本 GUID、既有字段及编辑状态；生成图的规范化只在配置副本中发生。
该版执行命令、退出码、用例数和源指纹单列于[ASS 导入安全记录](Verification/ASSImportSafety/README.md)。

Missing Script 的排查记录应包括组件实际 `m_Script` GUID、脚本路径、所属包和
Console 首条编译错误。导入保全测试只对隔离 fixture 操作，原项目资源留在原处。

## 0.9.0 全库基线（历史快照）

以下为 2026-11-07、`036062d` 发布快照的执行结果；三个功能范围分别计数，
这些数字不作为 0.9.1 改动后的执行数量：

| 范围 | 实际结果 |
| --- | --- |
| 纯 Unity 核心 | 352 / 352，通过 8 个测试程序集 |
| SDK | 431 / 431，通过 13 个测试程序集 |
| 完整 MA/NDMF | 528 / 528，通过 19 个测试程序集 |
| 图形 | 1 / 1，实际渲染像素与图标输出通过 |
| 独立串行性能 | 36 / 36，八插件共 57 条测量记录 |
| Linux Player | 构建和运行成功；13 个场景、1,557 帧、4,807 次输出检查通过；源场景 3 个编辑配置保留 |

全部用例均无失败或跳过。手势输入的 Player 稳态更新中位数为 0.031083 ms；
该历史快照的生成成本及其它插件对照见[当时的性能报告](https://github.com/SeaLoong/UnityBox/blob/036062df594fe3c1d575d600aec68bc5f79f85be/Docs/Performance.md)。

该快照的实际测试程序集、UTC 运行标识和源码指纹集中于[历史验证结果](https://github.com/SeaLoong/UnityBox/blob/036062df594fe3c1d575d600aec68bc5f79f85be/Docs/VerificationResults.json)。
纯 Unity、SDK、完整 MA/NDMF 各范围重复核心用例，分别计数；图形、Player 和串行性能
使用独立记录。2026-11-05 的主分支基线结果保存在 `827b865` 提交，0.9.0 结果按其源码
快照记录，原始 NUnit gzip、Player/构建 JSON 与工具输出保存在该提交的 `Docs/Verification/`；
当前目录保存本轮记录。

0.9.0 当时的 ASS 检查包括（自动迁移实现现已撤回）：

- 真实旧随机 GUID 的 Scene/Prefab 升级、stripped 引用及后续导入，检查配置、组件 fileID、
  资产 GUID、音频、Prefab 覆盖和修复前字节备份；未保存修改延后、重复修复幂等。
- Player 构建场景自动生成 Animator 和输入组件；源场景配置和源 Controller/AOC 的用户图
  与 WD 保留，旧 ASS 层在副本中清理，新增 ASS 状态 WD Off，用户对象缩放保持。
- 连续正确 Holding、快速遍历拒绝累积、中断重计、重复位释放、容错与超时边界、Restart；
  默认保持 0.5s、容错 0.3s；0.9.1 将时间规范化限定于生成配置副本，源字段不在加载时改写。
- 仅启用诱饵状态、关闭诱饵层及无 Bool 参数池的混淆组合，检查声明的参数与转移条件类型。
- 英语、简体、繁体和日语界面/校验说明，SDK/NDMF 真实构建与最终提交。

Player 继续检查编辑配置从产物移除、运行时输入/状态动作保留。Build Pipeline Logger 的
完成轨迹覆盖 PrepareForBuild、preprocess、场景与 Linker，实际顺序见归档 JSON。
图形运行设备、逐场景性能收益与开销、计数 API 的具体字段定义见[性能报告](Performance.md)。

### 历史自动迁移归档

[0.9.0 三阶段记录](Verification/ASSUpgrade/README.md)保存旧包、故障复现及已撤回自动
迁移器的执行证据，仅用于追溯旧实现。当前包的验收要求源资源保全，不继续运行旧自动
修复断言，也不在用户工程中重现该旧迁移流程。

## 准备独立工程

测试工程位于 checkout 外，复制当前源包及真实依赖，保留 metadata 和测试。
准备标记记录来源、提交、实际复制的内容 SHA256、依赖和预期测试程序集。

```sh
python3 scripts/unity/test_project.py prepare \
  --repo /workspace/UnityBox \
  --project /workspace/unitybox-setup/unity/projects/master-core \
  --profile core --offline
```

完整依赖使用另一个目录，选择 `--profile vrc --offline`，再加
`--dependency nadena.dev.ndmf --dependency nadena.dev.modular-avatar`。
普通核心由 Unity 和 UTF/NUnit 组成。只检查 SDK 回退时使用 `--profile vrc --offline`；
完整集成再显式加入上述 NDMF/MA 依赖。平台入口随实际安装的包启用。

完整八插件平台范围示例：

```sh
python3 scripts/unity/test_project.py prepare \
  --repo /workspace/UnityBox \
  --project /workspace/unitybox-setup/unity/projects/master-full \
  --profile vrc --offline \
  --dependency nadena.dev.ndmf --dependency nadena.dev.modular-avatar
```

省略 `--package` 时准备 `master` 的全部八包；按需重复传 `--package` 选择具体插件。
每次源码快照使用独立输出目录。缺少缓存依赖时先运行 `fetch_dependencies.py`；
准备工具仅更新自己拥有的输出目录。

## 功能测试

```sh
python3 scripts/unity/test_project.py run \
  --project TEST_PROJECT \
  --xdg-root /workspace/unitybox-setup/unity/interactive \
  --exclude-category 'UnityBoxPerformance;UnityBoxGraphics' \
  --timeout 1200
python3 scripts/unity/test_project.py report --project TEST_PROJECT
```

将 `TEST_PROJECT` 替换为准备的目录。运行器显式传递本仓库测试程序集，实际执行
`-batchmode -nographics -runTests -testPlatform EditMode`；每次结果存入独立
`.unitybox-test-results/<run_id>/`。报告读取真实退出码、XML、程序集及输出断言。

功能范围包括 Animator 优化的参数/WD/Mask/状态历史与最终图、服装/Parts/Mixer、
组合 Blendshape、ASS 连续手势与自动构建、口型/Voice、Prefab 重载与 Variant、碰撞体历史/几何、
日志和 Linker。平台范围追加真实 SDK、MA 与 NDMF 的安装、预算、回调和最终 Controller 交接。

具体生成、迁移和恢复操作见 [变更清单](RefactorChanges.md)。

## 独立 Linux Player

```sh
python3 scripts/unity/verify_player.py \
  --project TEST_PROJECT \
  --xdg-root /workspace/unitybox-setup/unity/interactive \
  --timeout 1200
```

工具在隔离工程注入验证脚本，创建真实场景，以 Linux Mono Release 构建，并运行产出的
Player。场景提供者生成自己的持久化 Controller、Clip、Mesh 和对象；测试按步骤写输入、
手动推进 Animator、检查 Transform/可见性/Blendshape/参数输出。每个选中的运行时插件
提供对应 hook，组合工程核对提供者和场景覆盖。报告包含构建结果、实际输出检查、逐
Animator 稳态耗时、运行包大小和构建轨迹，存入 `.unitybox-player-results/<run_id>/`。

ASS 构建回调先在场景副本自动复制原 Controller 并生成手势图，再移除编辑配置；AO 与
口型配置同样从构建副本移除。产物保留 Animator、ASS 运行时输入和状态动作。构建后重载保存的源场景，核对场景字节和配置组件保留；Player 再检查配置已移除。
输出断言完成后，每个 Animator 先预热50次，再采集11组、每组200次更新；这项计时描述
最后一组输入下的稳态 `Animator.Update` 成本。托管堆是整个 Player 的保留堆大小；
采集器不提供有效分配或 Controller 内存计数时，报告用 `-1` 标记该计数字段。

## 图形输出

图标用例属于 `UnityBoxGraphics`，使用已有私有桌面的 DISPLAY/Xauthority 启动：

```python
import subprocess
import sys
sys.path.insert(0, '/workspace/unitybox-setup/desktop')
from desktop_session import environment
subprocess.run([
    sys.executable, 'scripts/unity/test_project.py', 'run',
    '--project', 'TEST_PROJECT', '--graphics',
    '--test-category', 'UnityBoxGraphics',
    '--xdg-root', '/workspace/unitybox-setup/unity/interactive'
], env=environment(), check=True)
```

该范围读取自己创建的 Camera/Texture 像素并检查图标内容。平台测试工程装入所需 MA/SDK，
图形范围通过独立命令执行。

## 串行性能基准

```sh
python3 scripts/unity/test_project.py run \
  --project TEST_PROJECT --benchmark \
  --xdg-root /workspace/unitybox-setup/unity/interactive \
  --timeout 1200
```

`--benchmark` 选择 `UnityBoxPerformance`，读取真实 `UNITYBOX_BENCHMARK` JSON 行。
每个场景先预热再重复采样，记录规模、样本数、中位数、p95、最小/最大耗时和正确性检查。
生成/持久化与 Animator 更新使用独立场景；缓存路径与参考路径保留各自测量项。
基准阶段关闭其它测试 Editor，串行使用一个 Editor；Player 也独立执行。
图标的渲染与导入成本使用图形场景单独采样。字段单位、输入规模和数据表见
[性能报告](Performance.md)。

## 工具、归档与已有项目

共享脚本要求 Python 3.12，源场景与已知 metadata 在准备前后核对：

```sh
python3 -m unittest discover -s scripts/unity -p 'test_*.py' -v
python3 -m unittest discover -s .github/scripts -p 'test_*.py' -v
```

本地 VPM 工作流在一次性 staging 重建 ZIP，并检查内容、CRC、SHA256、metadata 与 listing。
已有 UPM/VPM 项目在 manifest 的 `testables` 加入待测包，随后从 Test Runner 选择对应
EditMode、Graphics 或 Performance 范围。依赖、激活和环境复用见
[Unity 环境](UnityEnvironment.md)及[测试 skill](../.agents/skills/unitybox-testing/SKILL.md)。

## 生成结果文档

源码冻结并完成各范围运行后，使用真实报告生成当前文档和归档。工具记录项目、包版本、
实际导入程序集、源码及 GUID 指纹，重新读取 XML、日志和 Player JSON 后再写入结果。
`--tooling` 指向 JSON 报告，其 `checks` 数组每项包含 `name`、`command` 参数数组、
`exit_code` 和 `log` 路径；测试数从成功的 unittest 摘要读取。
`--vpm` 指向本次本地发布工作流报告，工具从对应 site 重验当前版本 ZIP 的每个文件、
manifest、CRC 和 listing SHA256。将 `UNITYBOX_VPM_REPORT` 设为该报告的实际路径。

```sh
python3 scripts/unity/capture_evidence.py --repo /workspace/UnityBox \
  --run core=/workspace/unitybox-setup/unity/master-final-core-result.json \
  --run sdk=/workspace/unitybox-setup/unity/master-final-sdk-result.json \
  --run full=/workspace/unitybox-setup/unity/master-final-full-result.json \
  --graphics graphics=/workspace/unitybox-setup/unity/master-final-graphics-result.json \
  --benchmark benchmark=/workspace/unitybox-setup/unity/master-final-benchmark-result.json \
  --player linux=/workspace/unitybox-setup/unity/master-final-player-result.json \
  --tooling /workspace/unitybox-setup/unity/master-final-tooling-result.json \
  --vpm "$UNITYBOX_VPM_REPORT"
```

当前 XML、Player、工具日志与 VPM 报告按索引归档；旧运行通过 Git 历史保留。
本地工作流检查与 GitHub Actions 部署分别记录，推送后继续核对实际部署结果。
