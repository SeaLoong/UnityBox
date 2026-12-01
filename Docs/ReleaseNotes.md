# 发布与升级说明

## 2026-12-01 · ACC 0.6.2

可直接在 ACC 主面板调整三个配色阈值，支持保存和撤销。[主面板操作](AdvancedCostumeController.md#062-在主面板调整阈值)

## 2026-12-01 · ACC 0.6.1

服装分类现在支持实测包体与外观阈值。VPM 更新后，在 ACC 面板绑定对照记录并重新生成即可启用；已有分类继续沿用保存的设置。[操作说明](AdvancedCostumeController.md#061-配色对照与回退)

## 2026-11-30：ACC 0.6.0

VPM 更新后，在 ACC 面板可使用默认开启的「优化服装配色」。重新生成可共用兼容材质或生成遮罩；原有分类沿用已保存的设置。增加颜色与穿搭预设绑定，以及可选的 Windows D3D 重复图案块共享。[使用说明](AdvancedCostumeController.md#060-配色优化与预设)

## 2026-11-23：ASS 0.9.14 光源统计达到上限

0.9.13 让「最大粒子总数」「网格粒子三角形总数」达到 `int.MaxValue`，但游戏内实测「光源」
仍只有约一半。原因是 SDK 对每个粒子系统按 `min(maxParticles, maxLights)` 累加光源，而
拆分后的粒子系统 `maxParticles` 只有约半个上限。0.9.14 增加专用光载体系统（两个值均为
光源预算），主/子系统的 `maxLights` 归零避免重复。用真实 SDK 统计验证三项均达到
`int.MaxValue`。更新后重新构建即可。见[预算验证](Verification/ASSDefenseBudget/README.md)。

## 2026-11-20：ACC 0.5.5 实时材质预览

开启一次预览后，直接更换/清空“替换为”，或增删全局、精准槽位规则，场景立即更新，无需反复点击。Undo/Redo 同步刷新规则效果，空规则仍保持预览会话；同组状态/切换/本体停止入口保留。槽位选择读取原始材质，刷新先恢复再应用，不叠加上一个效果。更换本体、保存、分析/生成等边界仍结束预览以保护源配置。更新组件代码即可，无需迁移。操作见[ACC 手册](../Assets/UnityBox/AdvancedCostumeController/README.md#场景材质预览)，执行记录见[实时预览验证](Verification/ACCLiveVariantPreview/README.md)。

## 2026-11-20：ACC 0.5.4 同组材质变体预览（历史行为）

变体组件新增场景材质预览。同一服装本体的其它变体同步显示“正在预览 xxx 变体”并支持一键切换；本体的服装标记显示当前状态和停止预览。切换选择不丢失预览，停止后恢复原材质；保存、撤销、重载、播放切换和 ACC 分析/生成前先还原。预览不写规则或材质资源，也不改变服装/部件显隐。更新组件代码即可使用，无需迁移场景或重新生成已存 Controller。操作见[ACC 手册](../Assets/UnityBox/AdvancedCostumeController/README.md#场景材质预览)，执行范围见[预览验证](Verification/ACCVariantPreview/README.md)。

## 2026-11-20：ASS 0.9.13 防御预算各自独立

上传面板的「最大粒子总数」「网格粒子三角形总数」「光源」三项此前各自差一点到 `int.MaxValue`
且差值不同，原因是粒子预算被网格预算反推、光源预算复制粒子数。0.9.13 让三项各自计算预算，
并用「1 三角形 + 2 三角形」两段粒子计划使粒子数与网格三角形数同时精确达到上限。
更新后重新构建即可。实测见[预算验证](Verification/ASSDefenseBudget/README.md)。

## 2026-11-20：ASS 0.9.12 素材压缩（历史发布）

四个随包音频的 Vorbis Quality 调整为 **1%**，保留后台加载、GUID 与原 MP3 字节。
Logo PNG 无损重压：687,112 → 662,801 字节（减少 3.54%），保留原始 1638×1638 分辨率、
全部 RGBA 像素及元数据。现有贴图导入分辨率、Crunch 和 Streaming Mip Maps 不变。
源 PNG 缩小不等于头像上传贴图或显存同比缩小，低音频 Quality 也不改变解压 PCM 的内存规模。
更新后正常重导入/构建即可；执行记录见[素材压缩验证](Verification/ASSResourceCompression/README.md)。

## 2026-11-20：ASS 0.9.11 修正 Overlay Logo 流送配置（历史发布）

Logo 的 TextureImporter metadata 正式纳入发布，保留仓库已有 GUID，开启 Mip Maps 与
Streaming Mip Maps。修复构建生成 Overlay 后，SDK 因 Logo 含 mipmap 却未开启流送而阻止上传的问题。
更新至 **0.9.11** 后重新正常构建；不需要禁用 mipmap、修改 SDK，构建时也不改写用户贴图导入器。
添加生成头像全部 Renderer（含未激活对象）的贴图合规、原资源保全和违规/合规对照回归。
执行记录见[Logo 流送验证](Verification/ASSLogoStreaming/README.md)。

## 2026-11-20：ASS 0.9.10 修正时间行重复数值框（历史发布）

ASS 从 **0.9.9** 更新为 **0.9.10**。0.9.9 的滑块使用 `EditorGUI.Slider`，它自带一个数值框，
与右侧的延迟数值框叠加成两格。本版滑块改用 `GUI.HorizontalSlider`（无内建数值框），每行只保留
一个可精确输入的延迟数值框；动态滑块范围、同一提交路径、旧值只读绘制与 Undo/Redo 均不变。
0.9.9 的「禁用防御」默认关闭继续保留。

重新执行 core 与图形绘制范围，记录见[滑块与默认防御验证](Verification/ASSSliderDefense/README.md)。

## 2026-11-20：ASS 0.9.9 混合滑块与禁用防御默认值（历史发布）

ASS 从 **0.9.8** 更新为 **0.9.9**。手势时间三行改为滑块与数值框混合控件：拖动滑块连续
调整，数值框提交精确值，两者都走同一提交路径并保持Undo/Redo。滑块范围按当前保持/容错
动态取值（保持≥容错、容错≤保持、最大等待≥`max(1s, hold+tolerance+0.05s)`），拖动不会
再被规范化弹回。旧非法值仍按原值只读绘制，超出当前区间时停在滑块端点，显式“修正时间”
或编辑后才提交。

「禁用防御」恢复默认关闭：新建组件和显式Reset在「默认启用防御」关闭时生成受密码保护的
防御层，只有手动勾选才跳过防御生成。旧组件已保存的值不变；Standalone构建仍强制跳过防御。
两个改动的检查见[滑块与默认防御验证](Verification/ASSSliderDefense/README.md)。

## 2026-11-08：ASS 0.9.8 允许保持时间与容错相等

ASS 从 **0.9.7** 更新为 **0.9.8**。最小保持时间现在只需大于或等于容错时间，
移除0.01s间隔；Inspector、共享规范化与生成副本使用同一规则。0.3s/0.3s可直接用于生成，
旧0.15s/0.3s在独立构建副本中规范化为0.15s/0.15s。默认仍为0.5s/0.3s，
最大保持/等待维持`max(1s, hold+tolerance+0.05s)`至10s。

打开与绘制保留已有源字段；延迟编辑和显式“修正时间”继续支持Undo/Redo。
错误手势仍中断当前连续保持，恢复后从零计时；相等时间边界不改变已完成步骤的容错含义。
既有混淆、WD On、音频及脚本GUID保留，词池未改。
UI、源配置保全与原生Animator边界记录见[相等时间验证](Verification/ASSTimingEquality/README.md)。

## 2026-11-08：ASS 0.9.7 时间编辑约束与混淆输出（历史发布）

ASS 从 **0.9.6** 更新为 **0.9.7**。提交 Inspector 时间编辑时，最小保持时间至少比容错
长0.01s；容错上限随保持时间变化，最大保持/等待同时满足生成规则。默认仍为0.5s/0.3s。
打开旧非法配置时显示原值与“修正时间”，显式提交才修改并支持 Undo/Redo；导入和绘制不改写源字段。

词池和命名映射保持0.9.6原样，本次仅修复 UI 时间约束与混淆开关输出。
普通 Unity 的诱饵选项使用与 SDK 相同的生成实现，关闭主混淆时不生成诱饵。

SDK 与普通 Unity 在 ASS 原 Editor 程序集内共用 `ObfuscationGraph`，普通 Unity 的诱饵层/
状态选项现在实际参与生成。元数据曲线使用不存在的专属路径，避开真实 Avatar 对象。
普通 Unity 已分配生成 Controller 后再次 Build，会通过持久化的 ASS 专属默认状态 tag 识别并清理旧 ASS 层，
不受当前混淆或诱饵开关影响；反复生成不叠加，关闭选项后重建会移除旧诱饵并保留用户层。
混淆仅作用于构建副本；源项目中查看原名字属于正常行为。存在 Contact 时仍保留第三方
Playable 图的名称，ASS 自有图和诱饵继续生成。完整 NDMF 上传的 Playable 混淆
在晚期 SDK 回调执行；单独的 NDMF bake/preview 不额外执行全图改名。

新状态继续统一 WD On，用户原图、脚本 GUID、音频导入设置保持。更新后正常构建即可。
操作、输出和源码记录见[时间与混淆验证](Verification/ASSTimingObfuscation/README.md)。

## 2026-11-08：ASS 0.9.6 生成状态统一 WD On（历史发布）

ASS 从 **0.9.5** 更新为 **0.9.6**。全部新生成状态统一使用 WD On，覆盖密码、计时、音频、
生命周期、防御、混淆伪状态、诱饵及 ASS 新建的默认 Idle；用户原有状态的 WD 设置保留。
生成不匹配原 FX，也不增加 WD 选择项。历史隐藏 `writeDefaultsMode` 字段继续读取原值，
其值不控制新图的生成模式。

Unity 原生对照复现了面部残留：原 WD On 表情把权重设为 85 后切回空 Neutral，本来恢复为 0；
追加旧 ASS 的 WD Off 层后保持 85，仅把 ASS 新状态设为 On 后恢复为 0。
当前修复与密码、倒计时、重启及最终构建输出的记录见
[WD On 验证](Verification/ASSWriteDefaultsOn/README.md)。

本次回归还修复一个旧转场问题：Countdown 的 TimeUp→Release 原先既无 Exit Time 也无
条件，被 Unity 忽略；超时后 Restart 虽清除了 TimeUp，第二轮却不再计时。该转场现在
以 TimeUp 为条件，Countdown 与 Audio 层增加本地 Restart 优先返回 Remote 的路径，
恢复下一轮计时与警告音。此问题源于旧转场结构，与切换 WD On 分开修复。

实际退出对照同时检查了成功/超时后的进度默认值恢复、超时 Overlay 与音频对象关闭，
以及连续两轮超时和重启后的进度、声音恢复。

更新后正常构建，ASS 在独立副本中重新生成并清理旧 ASS 层。源 Controller、用户状态与
Scene/Prefab 保留，不在打开、导入时迁移资源；0.9.5 的音频 metadata 和开关含义继续使用。

## 2026-11-08：ASS 0.9.5 音频上传修复（历史发布）

ASS 从 **0.9.4** 更新为 **0.9.5**；其它七个插件保持当前版本与内容。

四个自带 MP3 补齐稳定 AudioImporter metadata，保留原音频内容并开启
**Load In Background**。旧包使用 Unity 默认导入设置，`Decompress On Load` 且未启用
后台加载会被 VRC SDK 的状态行为音频检查注册为错误，从而阻止上传。

“关闭警告音效”只关闭倒计时警告音，“关闭覆盖界面”只控制画面；密码成功音仍然生成，
因此两个选项同时关闭也曾触发这项错误。本次保持开关含义，修复自带音频的导入设置。
正常更新后重新发起构建即可；不增加启动/导入扫描，不改写用户场景或其它音频。
自定义的 Decompress On Load 音频可在 Inspector 启用后台加载，或使用 SDK 对应的 Fix。

本次音频导入、开关组合、真实 SDK 拒绝/允许对照和 NDMF 最终图的记录见
[音频上传验证](Verification/ASSAudioUpload/README.md)。

## 2026-11-08：一次确认升级整个 Assets 与 ACC 单入口（历史发布）

| 包 | 原版本 | 新版本 |
| --- | --- | --- |
| Advanced Costume Controller | 0.5.2 | 0.5.3 |
| Animator Optimizer | 0.3.2 | 0.3.3 |
| Avatar Security System | 0.9.3 | 0.9.4 |
| Viseme Blendshape Override | 0.2.2 | 0.2.3 |

从 `Tools/UnityBox/<插件菜单>/Upgrade Component References` 确认一次后，扫描整个 `Assets`，自动识别并恢复本插件的旧脚本引用。无需选择资源、打开恢复面板或逐 GUID 指定类型。
明确类型、已知 GUID 和 ACC 层级/Prefab 来源构成自动识别依据，同 GUID 的其它引用在本批关联。
原文件与 metadata 先备份；干净已保存的编辑上下文临时刷新后恢复，未保存状态、未知和重复组件保留。

ACC 与 AO 的主窗口入口移到同父菜单的 `Open`。ACC 移除普通 Controller 生成面板与输出选项，
保留一次完成动画、菜单、参数和 FX 安装的 Avatar 换装流程；缺少 SDK/MA 时提示安装依赖。
底层算法继续供 Avatar 生成与测试使用，已有生成资产、Runtime GUID、字段及原场景保持。

[当前操作与备份](ComponentReferences.md) · [变更与影响](RefactorChanges.md) · [执行证据](Verification/ComponentReferences/README.md)


## 2026-11-07：各插件内置组件恢复（历史发布）

| 包 | 原版本 | 新版本 |
| --- | --- | --- |
| Advanced Costume Controller | 0.5.1 | 0.5.2 |
| Animator Optimizer | 0.3.1 | 0.3.2 |
| Viseme Blendshape Override | 0.2.1 | 0.2.2 |
| Avatar Security System | 0.9.2 | 0.9.3 |

四个插件随正常更新内置手动组件恢复，编译在各自现有的 Unity-only Editor 程序集中。
在 Project 选择资源，通过 `Assets/UnityBox/<插件名>/Repair Component References` 打开
对应窗口，选择会自动带入；原 Tools 插件窗口入口保持。

每个窗口只处理所属插件的三种或一种组件。可先 Analyze，再一次执行
**Migrate Selected Assets**，无需逐项确认。ACC 的 Mode/GroupName 弱候选按旧 GUID
选择一次类型；重复、未知与打开资源/依赖（含未保存新引用）报告跳过。
源 SHA、目标脚本核对与本批全部备份完成后才改失效 GUID，不触发自动场景重载。
备份按各插件目录隔离，原字段、fileID、metadata、BOM 和换行保持。

菜单、范围和备份路径见[组件引用手册](ComponentReferences.md)。单包四组合、四包共同
安装及真实旧版本的检查见[验证记录](Verification/ComponentReferences/README.md)。
六种生产组件的类名、Runtime 程序集、字段和固定 GUID 保持，其余四个无自有组件的包
继续保留原版本与发布内容。

## 2026-11-07：手动组件引用迁移与源配置保全（历史发布）

| 包 | 原版本 | 新版本 |
| --- | --- | --- |
| Advanced Costume Controller | 0.5.0 | 0.5.1 |
| Animator Optimizer | 0.3.0 | 0.3.1 |
| Viseme Blendshape Override | 0.2.0 | 0.2.1 |
| Avatar Security System | 0.9.1 | 0.9.2 |

其余四包保持原版本与发布内容。八插件的组件矩阵确认六种自有 Avatar/Prefab 组件，
类名、Runtime 程序集、已发布字段和固定身份继续保留。旧 ACC/ASS/Viseme 发布 ZIP
缺少 `.meta`，AO 的相同问题来自早期 0.2 开发快照；AO 0.2 没有公开 VPM ZIP。

该次发布曾提供共用的 Component References 窗口：用户选择资源后一次手动批量迁移，
无逐项确认；歧义旧 GUID 只选择一次目标类型，未知、重复新旧组件及已打开资源/依赖
只报告跳过。分析不写文件，执行先备份本批原字节并校验源 SHA，再替换失效脚本 GUID，
保留其它字段、fileID、引用与 metadata，无启动、导入或场景重载触发。

该次发布使用过独立安装包；当前版本已改为对应插件内置的恢复入口。
当前操作、备份路径与六类固定身份见[组件引用说明](ComponentReferences.md)，
原生和真实旧版本回归见[执行记录](Verification/ComponentReferences/README.md)。

- ACC：取消材质变体 Inspector 打开时初始化；外部来源先保留临时选择，显式操作提交并可 Undo。
  无效材质槽和 Exclude 下的 GroupName 保留源值。
- AO：源 layerIndices、字符串和预算不在加载时改写，配置/Options 在副本中规范化。
- Viseme：加载、绘制和构建读取保留源 bindings；旧 Voice 与有效值在深拷贝计划中解析，
  Inspector 的 Edit settings 只添加选中的缺失行并支持 Undo；旧 authoring API 的显式调用
  保留编辑语义，调用方负责 Undo。
- ASS：继续保留无自动迁移、0.5s/0.3s 默认时值与构建副本规范化；旧引用由上述手动工具处理。

## 2026-11-07：ASS 0.9.1 撤回自动迁移（历史发布）

本版完整移除 0.9.0 的自动迁移实现、项目扫描、导入/移动时 GUID 改写、自动场景重载、
修复菜单和写入 API。打开项目、导入包和加载 Scene/Prefab 时保留源资源及已有配置。
组件不再通过 `OnValidate` 自动改写时值；有效时间约束在生成所用的配置副本中处理。
默认保持 0.5s、容错 0.3s 保持不变，新组件和显式 Reset 使用这些默认值。

已有 Scene/Prefab 中的 Missing Script 按该组件的 `m_Script` GUID、所属脚本及
Console 首条编译错误定位；该版不执行项目范围的引用替换。

Inspector 移除新增的顶部自动构建 HelpBox，恢复插件介绍和字段说明的呈现；
Avatar 锁定选项与手动 Generate 按钮继续移除。

0.9.0 已留下的 `UserSettings/UnityBox/ASSMigration/<id>/Assets/...` 记录继续保留。
它们只包含相应轮次写入前的 Scene/Prefab，不含旧脚本 metadata、包版本和后续修改；
需要恢复时先保全当前项目并逐文件比较，由用户明确选择内容。本版没有自动恢复步骤。

当前执行范围与源指纹见[导入安全记录](Verification/ASSImportSafety/README.md)。
自动构建、连续手势、WD Off、四语言和用户原 Controller/AOC 保留继续使用，
完整操作见[ASS 用户指南](../Assets/UnityBox/AvatarSecuritySystem/Editor/README.md)。

## 2026-11-07：ASS 0.9.0（历史发布）

0.9.0 曾通过启动和导入回调修复旧随机脚本 GUID，相关实现已于 0.9.1 撤回。
[历史三阶段归档](Verification/ASSUpgrade/README.md)保留合成工程上的旧行为记录，
用于追溯 0.9.0 的实现；当前版本的检查以源资源保全为目标。

### 自动构建与输入流程调整

ASS 0.9.0 移除 Avatar 对象锁定及对应选项，旧字段仅作隐藏的序列化兼容。
普通 Unity 在正常 Player 构建的场景副本中自动复制原 Controller/AOC、保留用户层和
WD 设置、清除旧 ASS 层（含遗留锁层），再添加手势、计时和反馈。Inspector 手动
Generate 按钮移除；新增 ASS 状态全部 WD Off，不写用户 Avatar 对象缩放。

默认保持 0.5s、容错 0.3s，并统一保证保持时间严格大于容错。正确姿势需连续达到保持
时长，错误中断后重新计时，容错过期清当前序列，重复位需要先换姿势释放；超时和
Restart 优先。0.9.0 曾在加载时把不满足关系的旧时值规范化，例如 0.15s / 0.3s
调整为 0.15s / 0.14s；0.9.1 只在构建配置副本中处理该约束，保留源字段。运行时使用 IsPasswordCorrect；IsUnlocked 继续作为同一密码结果的兼容别名。
仅启用诱饵状态、关闭诱饵层时仍声明条件参数；没有 Bool 池时添加本地布尔守卫，
使参数类型与生成的转移条件一致。Inspector 与校验说明覆盖英语、简体、繁体、日语，使用步骤见
[ASS 用户指南](../Assets/UnityBox/AvatarSecuritySystem/Editor/README.md)。

## 2026-11-05：八插件统一主分支（历史发布）

八个插件统一维护于 `master`。本次合并包含原 `refactor` 的七插件实现、
`feat/animator-optimizer` 的优化器，以及合并后的功能修复、测试和文档。
当前执行结果见[验证记录](VerificationResults.json)，全部测量见[性能报告](Performance.md)。

### 包版本

本轮按各包 `package.json` 独立升级版本，供 VCC/ALCOM 识别更新：

| 插件 | 原版本 | 新版本 |
| --- | --- | --- |
| Advanced Costume Controller | 0.4.13 | 0.5.0 |
| Animator Optimizer | 0.2.0 开发快照 | 0.3.0 首个公开包 |
| Avatar Collider Monitor | 0.1.0 | 0.2.0 |
| Avatar Security System | 0.7.24 | 0.8.0 |
| Blendshape Controller Generator | 0.1.1 | 0.2.0 |
| Build Pipeline Logger | 0.1.0 | 0.2.0 |
| Prefab Diff Patcher | 0.1.1 | 0.2.0 |
| Viseme Blendshape Override | 0.1.14 | 0.2.0 |

Unity 核心与可选 SDK/MA/NDMF 集成通过各自程序集启用。外部 Editor 扩展若引用旧程序集，
按[程序集与依赖映射](DependencyArchitecture.md)调整引用。现有脚本 GUID、序列化字段和
用户场景按原身份保留；旧 Voice 映射由显式序列化迁移处理。

### 本轮功能改进

- **Animator Optimizer**：自动推荐按真实 Mask、BlendMode 与状态标签分组，只有至少两个
  来源层的普通合并组才进入默认多层推荐。不同分组的单层保持原状态机和参数类型；
  手动明确转换和显式启用的 AAP 继续提供。NDMF 使用相同选择规则，并保留覆盖顺序约束。
- **Advanced Costume Controller**：整 Avatar 参数检查同时核对预算与同名类型冲突。
  失败时撤销本次场景安装，继续使用此前的 Controller、菜单和资产。
- **Blendshape Controller Generator**：多个 Renderer 共用一次生成事务；后续 Renderer
  失败或用户取消时，整批恢复旧安装与 Controller 引用，清理本批新 Build。
  成功后一次 Undo/Redo 对应整个批次。
- **Viseme Blendshape Override**：重生成从旧生成层的实际引用图回收资产，排除其它层仍
  使用的 Motion。共享 Clip/BlendTree 和仅名称相似的用户资产保留，重复生成的输出稳定。
- **Avatar Security System**：运行时只在参数赋值或本地输入判断需要时解析参数类型。
  音频动作支持根节点 AudioSource 的空相对路径，也继续支持子节点路径。
- **Prefab Diff Patcher**：输出路径同时避开 A/B 本身、A 的 Variant 祖先及嵌套来源，
  在写入前处理冲突，保持来源资产内容和 GUID。
- **Avatar Collider Monitor**：历史 JSON 完整解析成功后一次提交；后段数据错误时原历史、
  导出结果和比较缓存保持一致，追加和替换导入使用同一事务边界。
- **Build Pipeline Logger**：Player 准备阶段和 preprocess 使用同一次构建轨迹，
  LastCompleted 保留完整准备、场景、Linker 和完成顺序；下一次构建重新建立轨迹。

各包手册说明具体入口、配置、API 与迁移步骤；[变更与升级影响](RefactorChanges.md)
同时记录之前分支迭代的生成层、独立 Unity 工作流、Undo/Redo 和资源持久化改进。

### 场景和源码历史

`Assets/UnityBox.unity` 保留用户后来上传的 temp/refactor 场景原字节，来源提交
`409eb5b4fe6400a7306de9535a3be0dcc835fa90`，大小 2,924,530 bytes，SHA256 为
`97bd78f2791abea3c101fe99b4cba3becc301f0e1cf7cfe7f9cbb85755baa202`。
旧优化器分支的示例场景仍保留在 `53fa22fe453bb683928e88c1ce1aa4b83a6a6e9a` 历史中。
合并不混合两份场景的对象 ID，也不重写用户配置。

### 安装和验证

更新已有项目时先在 VCC/ALCOM 查看对应的新包版本，更新后按所需工作流重新生成输出；
此前生成资产继续供场景引用与 Undo 使用。程序集依赖、参数类型与生成路径的变化见
对应手册及升级说明。

仓库脚本支持纯 Unity、仅 SDK、完整 MA/NDMF、图标像素、真实 Linux Player 和串行
性能验证。逐帧输出、保存重载、Undo/Redo、失败回滚与源资产保留均由实际用例检查。
不同依赖范围重复执行核心用例，测试数分别记录。

向 `master` 推送触发 VPM 构建与 Pages 工作流。发布按各包清单版本生成归档；
历史版本和已发布的 ZIP 保持可下载，同版本的实际内容改变需要先升级版本。
新的 ZIP 使用确定的排序、时间戳和权限规则；相同内容可重复得到相同 SHA256。
旧 ZIP 经内容与 SHA256 核对后沿用原归档，保留既有版本身份。
