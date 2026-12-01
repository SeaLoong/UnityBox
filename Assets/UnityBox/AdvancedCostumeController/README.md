# Advanced Costume Controller（ACC）

ACC 从指定的**服装根节点（Costumes Root）**扫描服装，为 VRChat Avatar 生成动画、Modular Avatar 菜单、参数和 FX 安装。支持服装变体、部件独立控制、持久部件分组、材质变体、两种混搭模式（Custom Mixer）、网络参数压缩及自动菜单图标。

当前版本 **0.5.3**。

## 组件引用与源配置

旧组件升级工具处理的三个 Runtime 标记为 `ACCOutfitMarker`、`ACCPartGroupMarker` 和
`ACCVariantMaterialOverride`，本轮保留类名、程序集、字段和 0.5.0 起的固定脚本身份。
0.4.13 旧 ZIP 没有脚本 `.meta`，各项目生成的随机 GUID 可使用本包自带的升级命令重连。
点击 `Tools/UnityBox/Advanced Costume Controller/Upgrade Component References`，确认一次后
扫描整个 Assets，自动处理能确定身份的三种 ACC 标记，备份原文件并输出 Console 汇总。
无需选择资源或逐 GUID 选类型。Part Group 结合完整 schema、有效 Mode 及核实的
Outfit/Prefab 来源识别；未知引用保持原状，报告列出已识别类型的重复组件。升级只在用户点击并确认后执行。
范围、场景状态与备份规则见[组件引用手册](../../../Docs/ComponentReferences.md)。

打开或绘制 Inspector 保留原字段。材质来源先保存在 Editor 临时状态，显式分析、刷新或
应用时才提交并记录 Undo；无效材质槽在绘制时保留原值。PartGroup 切到 Exclude 保留
原 GroupName。新旧同类组件同时存在时由引用工具报告，保留原组件集合。

## 前置条件

ACC 换装面板需要以下依赖；组件引用升级命令与底层动画算法只依赖 Unity，可在安装 SDK/MA 前使用：

- Unity 2022.3、VRChat SDK Base/Avatars 3.7.3 或更高版本；
- Modular Avatar **1.18.0 或更高版本**；
- 服装根位于要处理的 Avatar 层级内。

完整使用手册与开发说明见 [Docs/AdvancedCostumeController.md](../../../Docs/AdvancedCostumeController.md)。

## 打开主面板

打开 **Tools > UnityBox > Advanced Costume Controller > Open**，配置服装后生成完整的
Avatar 换装功能：动画、菜单、参数与 FX 安装在一次流程中完成。缺少 SDK/MA 时，该入口
提示所需依赖；通过 VCC 安装后即可打开面板。

普通 Controller 生成面板及输出选项已移除。底层 Scanner、模型和动画生成算法继续供
Avatar 工作流和原生测试调用，已有生成资产及场景引用保留。

## Avatar 工作流快速开始

1. 打开 **Tools > UnityBox > Advanced Costume Controller > Open**。
2. 选择 Costumes Root，刷新预览并勾选服装、本体/变体和部件。
3. 按需启用部件控制、Custom Mixer、独立混搭参数、网络压缩和自动菜单图标。
4. 查看参数占用与压缩层数，点击生成并确认本次生成摘要。

**默认服装或变体**可以拖入服装本体、对象变体或材质变体；对象移出 Costumes Root 后
该输入清空。生成优先采用已启用的指定对象；没有有效指定对象时使用预览中第一个启用项。

ACC 在服装根下复用或创建 `ACC_Menu`，生成项沿用实际对象名和本地化默认节点名。
重新生成保留既有图标与自定义 Label，并按本次参数表重建控制逻辑。MA MenuInstaller、
MenuItem、MergeAnimator 和 Parameters 位于该菜单根，只更新 ACC 的声明。
Controller、Clip 和图标按场景、Avatar 与参数前缀写入独立 Build；旧结果保留供 Undo
恢复原引用，关闭自动图标时沿用既有图标。

## Avatar 工作流配置项

### 服装根节点

ACC 首先使用 ACC 自己的 `ACCOutfitMarker` 作为最高优先级服装声明；没有该标记时，再识别 `MA Outfit Root` 或其 `armatureRoot` 指向的骨架，然后识别服装骨架分支中的 `MA Merge Armature`，最后兼容原有的骨架加网格识别。对于原有识别到的独立骨架，如果尚未配置 MA Merge Armature，ACC 会在确认 Generate 后**直接调用 Modular Avatar 的 Setup Outfit**；Armature 目标、锁定模式、骨骼重命名和未来 MA 的逻辑更新均由 MA 自己处理。如果 MA 无法处理当前 Outfit 或未实际创建组件，ACC 才会以当前 MA 默认配置（Avatar Armature、`BaseToMerge`、默认名称处理）作为兜底，并输出警告。若对象没有独立骨架，或需要把一个容器明确声明为服装根，可添加 `ACCOutfitMarker`。上述显式组件都会阻止 ACC 继续向下把嵌套服装误识别成当前服装的变体。

### 参数前缀

参数前缀同时用于：

- 主服装选择参数；
- 混搭参数路径；
- Animator Layer 命名空间；
- 生成资产和 Controller 文件名。

同一个 Avatar 上的不同 ACC 实例必须使用不同前缀。前缀至少需要包含一个字母或数字。部件/混搭相对路径经字符清理后改变时，会追加稳定 SHA256 后缀，避免空格、标点被清理成同名参数；以窗口中的实际参数名为准。

### 部件控制

启用后，ACC 会为扫描到的部件生成独立 Toggle。部件可以通过 `ACCPartGroupMarker` 按持久分组组合，也可以使用窗口预览中的临时分组。`Exclude` 标记会排除当前对象或其所在自动部件，不生成部件控制。

在预览中填写临时分组、取消部件勾选或选择/取消选择服装对象后，可以点击服装预览末尾的**保存预览分组到服装**。保存会按当前勾选状态持久化：勾选部件写入 `Group` Marker，未勾选部件写入 `Exclude` Marker。确认窗口会列出将新增、更新、移除和设置为不控制的对象；确认后 ACC 使用 Undo 批量修改场景中的 `ACCPartGroupMarker`。预览与现有 Marker 完全一致时按钮保持禁用。

保存为 `Exclude` 后，该部件会进入已排除列表。启用部件控制时，已排除部件仍可重新勾选，预览会显示分组输入框并默认使用对象名；保存后会将原 `Exclude` Marker 更新为 `Group`。关闭部件控制时，已排除部件的勾选框保持禁用。

刷新预览、切换 **Costumes Root** 或保存分组后都会重建预览并清空临时编辑。若存在未保存的服装/变体/部件勾选或临时分组，ACC 会先弹出确认；选择取消不会丢失当前编辑，选择丢弃并继续才会刷新。保存某一套服装时，如果其他服装仍有未保存编辑，也会单独提示确认。

部件预览会为每个分组显示颜色标记：相同分组名使用同色，未分组的自动部件按对象路径分别分配颜色，便于快速检查分组是否一致。
预览中的只读部件会显示禁用的勾选框占位；启用部件控制时，Exclude 部件的勾选框可用于恢复为 Group，关闭部件控制时才会显示禁用占位。
预览中的服装对象和部件按它们在 Avatar Hierarchy 中的实际顺序显示，不会因为分组顺序重新排列。点击服装对象或部件名称会选中对象、Ping 并按对象及其子 Renderer 的实际世界 Bounds 聚焦 Scene 视图，方便从预览反查层级对象。

### 混搭模式

混搭（Custom Mixer）要求启用部件控制。启用后可以选择两种部件参数策略；面板中的**使用独立部件参数**默认关闭。

关闭**使用独立部件参数**时，混搭会复用普通部件菜单已经生成的 Bool 参数：

- 混搭仍然是主服装参数的一个特殊值；
- 进入混搭后打开所有已选中的基础服装组；
- 各服装组的部件由原有普通部件 Bool 参数控制，不新增 `Mixer/...` 槽位参数；
- 混搭菜单中的“共享部件 / Shared Parts”项目与普通部件菜单使用同一参数，并使用 Parts 默认图标；
- 服装组有多个已选对象时，在服装组菜单内与 Shared Parts 同级额外生成一个整体变体选择域，统一选择该组的 Base/Variant；两值时直接使用同步 Bool，多值关闭压缩时为同步 Int，开启压缩时编码为同步 Bool 位；只有一个已选对象时不生成变体参数；
- 该模式主要用于减少同步参数，不再为每个部件槽位分别生成变体 Int；部件开关仍使用普通 Bool 参数。

启用**使用独立部件参数**时，使用完整的槽位候选模式：本体候选沿用当前预览的勾选和临时分组，已取消的本体/变体不会回到候选中，空候选槽位不生成。ACC 会为每种部件/分组生成一个选择参数：`0` 表示关闭，`1..N` 表示某个本体或变体提供的部件；这样不同服装组的部件可以自由组合，材质变体候选只会对当前部件应用材质替换。此时不再使用共享模式的服装组整体变体参数。

进入独立参数混搭时，ACC 会先保留**默认服装**：默认服装组的每个槽位会选择默认服装对应的候选，并严格沿用普通 `Parts` 菜单的初始 `activeSelf` 状态；其它服装组的槽位为 Off。切换到其它服装候选后，动画只打开该候选的部件，不会把同一槽位的其它版本部件一起打开。

主服装参数取值连续排列：

- 服装/变体使用 `0` 到 `服装对象数量 - 1`；
- 混搭使用 `服装对象数量`。

例如有 3 个服装对象时，普通选择值为 `0`、`1`、`2`，混搭值为 `3`。没有变体的部件槽位只有 `0/1` 两个值，会直接使用 Bool；有多个版本候选时使用 `0..N` 的 Int，启用参数压缩后再编码为 Bool 位。

共享模式进入混搭后激活所有基础服装组，各组的整体变体 `Simple1D` 先选择 Base/Variant，再由普通部件 Bool 控制部件。独立参数混搭不会默认激活所有服装组。ACC 使用一个合并的 `Direct BlendTree` 管理每个槽位：某组任一槽位为非零时激活该组，槽位的 `Simple1D` 子树只打开当前值对应的候选部件；全部槽位回到 `0`，或退出混搭后，该组会关闭。两种模式的普通部件和混搭部件树现在共用一个 `Parts` State；独立参数模式由主服装参数外层 `Simple1D` 选择 Normal 或混搭子树，共享模式则在混搭分支中叠加各服装组的整体变体树。

### 自动生成菜单图标

启用后，Generate 会为 ACC 生成的服装、变体、部件和混搭入口/服装项生成图标；部件菜单文件夹使用 ACC 预置的空白图标，部件控制项优先拍摄其自身网格：

- 在隐藏的 Unity Preview Scene 中克隆完整 Avatar，并保留原始 `SkinnedMeshRenderer`、材质和骨骼引用；
- 为当前目标 Renderer 临时设置专用渲染 Layer，Camera 只通过 `cullingMask` 渲染该 Layer：服装图标只展示该服装，部件/分组图标只展示该控制项包含的对象，Avatar 身体、其他服装和场景内容不会进入画面；
- 所有服装/变体先合并当前 ACC 实际拍摄目标的 Renderer Bounds，使用同一个联合中心、比例和相机位置；因此 ACC 用于发型、眼睛等局部区域时，会以该区域的整体范围取景，而不是按整个人物中心缩小；部件则按自身 Bounds 独立特写；
- 根据 Avatar 实际朝向自动从正面使用正交相机取景；
- 使用透明背景导出 256×256 PNG；
- 即使拍摄结果完全透明或空白，也会保存 PNG 并作为该菜单项的图标，不会跳过或继承无关图标；
- 混搭入口会在所有服装组启用的状态下拍摄组合图标；
- 部件菜单文件夹使用 `Resources/OutlineBlank2.png`；开启自动图标后部件控制项拍摄自身控制对象，关闭自动图标时不向部件子项补预置图标；根菜单默认使用 `Resources/OutlineClothing2.png`；
- 材质变体图标会应用全局规则和精准槽位覆盖；
- 父级子菜单没有独立目标时，会继承第一个有图标的后代图标。

图标保存到本次 `Build[ n]/MenuIcons/`，每个 Build 保留独立 PNG，菜单 Undo 可重新引用旧图。关闭自动图标时复用原图标；Parts 文件夹继续使用 `OutlineBlank2`，部件子项保留其原有展示。

ACC 输出目录按场景名、Avatar 名和 Parameter Prefix 的稳定文件名隔离；名称清理或截断后追加原文哈希。Root Menu Name 不参与目录。相同场景名、相同 Avatar 名及相同 Prefix 仍可能共用输出，因此不同实例应使用不同 Prefix 或 Output Folder。

实现参考了 [ParameterIconGenerator](https://github.com/Narazaka/ParameterIconGenerator) 的“原始 Renderer + 专用 Layer + Camera.cullingMask + Camera.Render”方案，以及 Unity `PreviewRenderUtility` 的预览场景做法。参考项目通过 Play Mode 与 Av3Emulator 驱动参数，而 ACC 因为已知每个生成菜单项的目标对象，采用无外部依赖的 Preview Scene 离线渲染；不再调用 `SkinnedMeshRenderer.BakeMesh`，避免导入服装的补偿性 Transform 导致网格坐标被重复解释。

## 参数压缩

**启用参数压缩**默认关闭。两值选择域（包括两套服装的主切换和无变体部件槽位）直接使用同步 Bool；多值域关闭压缩时使用同步 `Int`，每个 `Int` 占用 8 bit，开启压缩后编码为若干同步 Bool 位。

启用后，每个多值 ACC 选择域会生成：

- 一个仅本地使用的 `Int`，供多值菜单输入与同步编码逻辑使用；
- 表示该选择域的最少数量同步 `Bool` 位；
- 由所有有效选择域共用的编码/解码 Animator Layer。

多值表达式菜单仍写入离散 `Int` 值；生成的 Animator Controller 会以同名 `Float`
参数读取这些整数值。这样 `Simple1D` 和 `Direct BlendTree` 的输入始终符合 Unity/VRCFury
对 Float 权重参数的要求，不会被后处理器替换为其他内部 Float 参数。

恰好只有两个取值的选择域直接使用表达式 `Bool`；Animator 内部仍使用数值 `Float` 读取其 `0/1` 值，不额外创建本地 Int 或压缩位。

选择域有 $N$ 个可用值时，同步位数为：

$$
\lceil \log_2(N) \rceil \text{ bit}
$$

启用独立部件参数时，混搭有 $N$ 个候选还包含一个“未选择”值，因此按 $N+1$ 个值计算；共享普通部件参数模式不生成混搭槽位选择域，但每个有多个对象的服装组会使用一个整体变体选择域。

共享压缩 Layer 内，每个选择域仍有自己的状态、Driver 与精确 AnyState 条件；本地编码状态和远端解码状态分开，且默认 `Idle` 状态不写入任何参数：

- 本地客户端根据本地 `Int` 编码同步 Bool 位；
- 其他客户端根据同步 Bool 位解码本地 `Int`；
- `IsLocal` Animator 参数用于区分本地菜单输入和远端位同步；`localOnly=false` 的 Driver 是“本地和远端都可执行”，因此解码状态只有在 `IsLocal=false` 的转移条件满足时才会进入。

压缩会新增同步 Bool 位参数、本地 Int 参数，以及一个由所有有效选择域共用的编码/解码 Animator Layer。只有启用独立部件参数时，混搭槽位才会作为压缩选择域计入；共享模式的整体变体也会按选择域规则参与压缩。预览区第一行显示 `动画层(N)。主选择(Int/Bool) + 部件(Int/Bool) + 混搭槽位(Int/Bool) + 混搭变体(Int/Bool) = 总 bit`，占用为 0 的分类会省略；全 0 时显示“无同步参数占用”。启用参数压缩后，第二行显示各分类的 `本地 Int → 同步 Bool` 压缩方式，并在存在 local-only 参数时追加 `本地参数(Int + Bool + Float)`；生成确认仍会显示完整的计算明细。

## 参数占用示例

| 选择域 | 未压缩 | 压缩后 |
|---|---:|---:|
| 1 个固定主服装选择（无混搭） | 0 bit | 0 bit |
| 8 个主服装选择 | 8 bit | 3 bit |
| 16 个主服装选择 | 8 bit | 4 bit |
| 4 个混搭候选（含未选择共 5 值） | 8 bit | 3 bit |

普通部件 Toggle 本身已经是 Bool，不会再被重复压缩。

只有一个实际可选服装对象且未启用混搭时，主选择没有需要同步的信息。ACC 会保留一个 local-only 参数供菜单和 Animator 内部使用，但无论是否启用参数压缩都不会占用 VRChat 同步 bit。若存在变体或启用混搭，主选择域有多个有效值，仍需要同步。

## ACC 组件帮助

### `ACCOutfitMarker`

将当前对象明确声明为服装根，适用于没有独立骨架的服装或需要指定容器根的场景。支持自动部件菜单名称格式化：

- 移除统一前缀；
- 移除统一后缀；
- 使用正则表达式和替换文本修改显示名称。

### `ACCPartGroupMarker`

- `Group`：相同分组名称的对象共用一个部件开关；
- `Exclude`：排除当前对象及其所在自动部件；
- 分组名称为空时使用当前对象名称。

### 组件操作与 Undo/Redo

ACC 的三个组件都使用 Unity Undo：

- `ACCOutfitMarker` 的前缀、后缀和正则格式化字段支持逐次撤销和重做；
- `ACCPartGroupMarker` 的 `Mode` 和 `Group Name` 修改作为独立编辑记录。切换到 `Exclude` 时保留原分组名；Undo 恢复字段，组件继续保留；
- `ACCVariantMaterialOverride` 的 `Outfit Base`、全局规则、精准槽位覆盖、刷新和自动分析支持撤销和重做；
- “保存预览分组到服装”、完整预制件转换和生成操作会分别作为一个可撤销的操作，批量编辑多个对象也会合并为一次记录；
- 在 Prefab 实例中修改 ACC 组件、菜单项或参数组件时，ACC 会登记 Prefab 覆盖，保存场景后修改不会丢失；
- 通过 Unity 添加或移除 ACC 组件仍遵循 Unity 自身的组件 Undo 记录。刚添加组件后修改字段时，第一次 Undo 会先撤销字段修改，下一次才撤销组件添加；
- 材质变体首次打开 Inspector 只显示原配置；显式应用来源、分析或刷新生成的规则形成独立 Undo 记录；
- 每次生成保留独立 Controller、AnimationClip 和 PNG；重新生成支持一次 Undo/Redo 切换完整菜单、参数和 Controller 引用。生成失败时撤回本次场景操作并删除本次未完成 Build。

### `ACCVariantMaterialOverride`

将组件添加到材质变体对象并指定 `OutfitBase`。打开 Inspector 不会自动分析或改写已有规则；显式设置本体、分析或刷新才更新配置。Inspector 提供两种互补方式：


- **全局替换**：`Source → Replacement` 应用于所有匹配槽位；
- **精准覆盖**：指定 Renderer 槽位，优先于全局规则。

点击**分析当前对象**会按 Renderer 相对路径比较材质：多数映射生成全局规则，少数映射生成精准覆盖。

Inspector 中的**刷新本体材质**只读取 `OutfitBase` 的 Renderer 材质并刷新全局材质列表，即使当前变体已经转换并清空了层级也可以使用；**分析当前对象**才会读取当前变体层级并生成替换规则。

显式分析、应用外部来源和菜单转换共用同一套分析逻辑；结果保留本体的全部 `Source` 条目，未替换项的 `Replacement` 为空。

如果当前变体已被转换并清空层级，可在 Inspector 的**外部材质来源**选择另一份完整变体。选择先保留为 Editor 临时状态；点击相应的分析/应用操作后，结果写入当前组件并记录 Undo，来源只读；没有匹配槽位时保留已有规则。

如果服装作者提供了两套完整预制件，只需选中要转换的变体并使用 **GameObject > AdvancedCostumeController > 转换成服装变体**。ACC 会从同级对象中自动识别唯一/最佳匹配的 Outfit Base，确认后添加或更新组件并生成最优规则。转换前先检查匹配材质槽位；匹配失败时保留来源对象。转换成功后会清除来源的组件和子对象，只留下材质规则；需要保留完整对照预制件时先复制。场景转换支持 Undo。

#### 场景材质预览

在变体组件顶部点击**预览变体**，即可在场景中的服装本体上查看替换效果，无需生成 Controller 或进入 Play Mode：

- 同一个 `OutfitBase` 实例的变体组件都显示**正在预览 xxx 变体**；其它变体提供**切换预览到 xxx**，当前变体提供**停止预览**。
- 如果本体带有 `ACCOutfitMarker`，其 Inspector 同样显示当前变体，并提供**停止预览**，恢复本体原材质。
- 切换 Hierarchy 选择或锁定多个 Inspector 不会结束预览。组身份按本体对象引用区分，同名服装不会串组。全局同时只预览一个变体；预览另一组会先还原上一组。
- 全局替换和精准覆盖与生成动画使用同一规则；每次切换先恢复原始材质，不在上一个变体上叠加。不改材质资源、规则、部件显隐或服装激活状态；本体须在场景中可见。
- 保存 Scene/Prefab、切换 Play Mode、脚本重载，以及 ACC 分析/刷新本体材质/扫描/生成、更换本体时会结束预览。停止后还原原材质，不产生预览 Undo 记录。Undo/Redo 则按已撤销/重做的规则刷新，保留有效预览。
- 仅支持 Edit Mode 下同一场景中的有效本体和变体（包括打开的 Prefab 编辑上下文），不直接预览 Project 中的 Prefab 资源。其它工具占用 Unity AnimationMode 时先停止其预览，ACC 不会抢占。
- **实时试材质**：只需开启一次预览，然后反复把候选材质拖入“替换为”。更换或清空 Replacement、添加/删除规则、调整精准 Renderer/槽位都会立即刷新，无需重复点预览。全部规则清空时显示本体原材质，但仍在预览模式，下次添加规则立即生效。
- 材质槽位菜单和自动填入的 Source 显示/读取原始材质，而不是临时替换结果。预览不自动初始化或分析规则；显式修改的规则照常支持 Undo 和保存。编辑其它变体不会自动切换当前预览，须点击该变体的切换按钮。

生成时材质曲线会合并到服装/变体切换动画中，不会额外生成材质 Layer。

## 可重复生成的颜色与穿搭预设

在分类根（例如服装或头发）添加 `ACCChoiceProfile`。每行的 Target 指向扫描所得的本体或变体 GO。MenuName、MenuGroup、MenuIcon 记录这个选项的名称、组与图标，更换显示名时可以保留模型层级路径。分类根的部件与压缩设置用作面板初始值。

MaterialAnimation 使用相对分类根的 AnimationClip。ACC 读取其中的 Renderer 材质槽和 `material.*` 属性曲线，与本次生成的显隐曲线合并。每个出现在模板里的渲染器应在模板中写全所需的材质槽切换及属性。普通材质变体继续从本体和 Renderer/slot 替换表生成。该入口复用已经做好的遮罩贴图、材质和配色片段。

一键穿搭使用 MA Merge Animator 时，把它所在的 GO 填入 PresetAnimator，PresetLayer 填图层名，再在各选项的 PresetStates 中选择该颜色应当对应的状态名称。当前支持该层直属状态中的单个 Set 驱动。生成器从当前选项索引表取值，必要时派生一份控制器并接回该实例，保留其他分类及配件的驱动。取消勾选仍被穿搭使用的选项会报告预设名和选项名，便于重选或更新源配置。

### 从作者材质自动生成换色遮罩

在 ACC 面板开启 **优化服装配色 / Optimize Color Variants**，再点击生成。新分类默认启用，已有分类会读回上次保存的开关。生成时将选择保存到分类根的 `ACCChoiceProfile.GenerateColorMasks`。保留作者的 `ACCVariantMaterialOverride` 替换表和本体材质，按原方式生成。匹配到的颜色选项可以留空 MaterialAnimation。ACC 按每个 Renderer 槽收集此次选中的材质，核对 Shader、贴图、UV、渲染设置和变化属性。结果随本次 Build 保存。重新生成时先恢复该分类上次转换的源槽；关闭这个选项后再生成即可恢复常规材质切换。

- 相同主图的 lilToon 双染色层可以从材质读取两层遮罩和颜色；标准、黑色等最多两种遮罩布局合成一张线性 RGBA 贴图。只变颜色及支持的光照色时，直接生成材质颜色曲线即可。
- 对不同主图，逐像素拟合「基础 RGB × 从白色到目标染色的插值」，反推每个像素的权重。逐像素核对透明度，在采样色彩空间内验证量化后的重建结果（单通道最大误差 0.015，RGB 均方根误差 0.003）。能复用的权重共用通道，各色最多合用一张四通道遮罩。相同的原有叠加图可以继续由 lilToon 绘制。
- 同一栏混用不同主图和材质染色时，ACC 会把主图、叠加贴图、UV、渲染状态等均相同的选项再分组。每组生成一份材质，沿用 lilToon 的二层、三层、阴影和描边，服装切片驱动颜色与主图 HSVG。色相在主图采样后计算，即使项目关闭 lilToon 的全局主图调色开关也会生效。使用渐变或带局部调色遮罩的 HSVG 会保留作者材质；其余独立印花仍可与已合并颜色在同一菜单切换。
- 对不同主图的拟合会检查全部像素的 RGB，包括 alpha 为零的位置。当前不透明 Outline 可以在这些位置显示 RGB。验收用同一套 SDK、纹理压缩和预设打两份本地包，按包内纹理对象去重统计。颜色在优化后按采样计算，经过贴图烘焙、压缩和过滤的印花边缘可能有少量差别，需用同灯光的包内画面核对。
- 内置渲染管线的 lilToon 完整版可生成遮罩。适配不透明、Cutout、Transparent、OnePassTransparent、TwoPassTransparent 五种模式，每种均有普通和 Outline 版。按原模式使用对应的渲染队列、前向、附加光源、描边及投影通道。裁切和透明主图需有相同的 alpha 覆盖。
- 其他 Shader 可以沿用原 Shader 共用材质。单材质槽中，仅颜色属性变化，所有贴图及 UV、其他属性、关键词、渲染队列、标签和通道状态相同时，ACC 只写有变化的 RGBA 曲线。需要 Thry 锁定的材质使用派生副本标记可动画属性。原本已锁定或改名的动画属性沿用作者切换。此方法可减少材质数量，原本共用的主图仍只有一份。
- 不同 UV、法线、渲染模式、不匹配的图案或超过遮罩通道容量的选项保留原切换。混搭模式、作者已有材质属性曲线优先。Console 的 `[ACC masks]` 日志标明生成结果与主要回退原因。
- 生成后用 Windows SDK 本地包核对运行时材质和纹理数量，按实际预设检查正面、背面、印花边缘及透明细节。项目内源素材和上一次 Build 均可保留作对照。

#### 按实测外观和包体收益决定是否优化

每个服装分类可以在「优化服装配色」下绑定独立的「实测阈值判定」。从 Assets 的 Create → UnityBox → ACC → Color Optimization Comparison 创建记录。准备同一头像、同平台、相同 LAC 与灯光的两份 SDK 构建，唯一变量为该分类的配色优化。对每个预设按相同姿势、机位和纯色背景各拍一张 PNG，两个目录使用相同文件名，左下角保留背景色。在记录的 Inspector 点击「读取配对构建与 PNG」，依次选择作者包、优化包和两个图片目录。

ACC 读取实际文件字节数，并对每对 PNG 的前景并集比较。默认至少节省 1 MiB；每个视角的平均 RGB 通道绝对差最多为 1（0–255），任一 RGB 或 alpha 通道差超过 16 的像素最多占前景 0.1%。记录取各视角的最差值，三个门槛均可直接在 ACC 主面板的「实测阈值判定」下输入，按 Enter 或移出输入框即可保存并刷新判定结果。修改的是当前选中的对照记录；共用该记录的分类共用新阈值。绑定后，重新生成分类时，只要有一项未达标或没有测量，ACC 就保留作者材质；通过后仍会逐槽检查 Shader、UV、动画及遮罩拟合兼容性。保留空引用的旧分类沿用原生成方式。记录保存两份包的 SHA-256 与测量结果，换素材、LAC 或构建平台后须用新配对更新记录。

### 把多套主图拆成共用底图与图案块

对于共用 UV 且条纹、印花或 alpha 有局部差异的材质，可在头像变体添加 **UnityBox → ACC Shared Albedo Regions**。将使用这组主图的 Renderer 加入 Targets，填写 Material Slot（从 0 开始）。MewHouse 普通版选 Bra 和 Underwear 的槽 0。两个 Renderer 仍各自接受 ACC 的常规换色动画。移除组件后重新构建即可使用原材质。

NDMF 在 LAC 压缩后、AAO 前读取实际使用的默认材质和动画引用。它把第一张主图作为底图，逐个比较所有 mip 的 4×4 DXT5 压缩块。各色用一张带 mip 的地址遮罩选择底图或图案图集。字节相同的图案块只存一份。RGB 和 alpha 使用已压缩的原始数据。着色器在块边界跨块过滤，并用一个 16×16 的小纹理读取 GPU 的 mip 过滤权重。材质的阴影、描边、色相及 ACC 属性动画沿用各自设置。

此实现供 Windows x64 的 Direct3D 构建使用。输入须为同尺寸的正方形 2 的幂、可读 sRGB DXT5，使用完整 mip 链、Repeat、Bilinear、零 mip 偏移和不高于 1 的材质各向异性。图案块路径支持 `Hidden/lilToonOutline` 与 `UnityBox/ACC/Color Palette Outline`；其他 Shader 的图案沿用原贴图。启用了额外主色图层、视差、独立贴图动画的组沿用作者主图。构建器会比较整个图集、遮罩和 mip 过滤纹理的开销，只写入有净节省的组。

这种做法增加每像素查遮罩与取图案的成本。验证时从本地包还原各色的全部 mip 并比对压缩字节，再用相同滤波、光照和机位近拍条纹，远拍 mip 过渡，分别操作内衣和内裤。记录纹理占用、包体和采样耗时，供不同头像选择。

## 扫描与菜单规则


- ACC 会跳过已被识别为嵌套服装的层级，避免重复控制。
- 同级 `ACCOutfitMarker`/`MA Outfit Root` 对象保留为独立服装；无明确独立归属的同级网格对象可被识别为服装变体；`ACCVariantMaterialOverride` 可显式声明材质变体归属。
- 主服装切换和混搭槽位候选使用 `Simple1D BlendTree`，Animator 中使用 Float 数值参数读取离散选择；表达式参数两值域用 Bool，多值域用 Int 或压缩位，所有树保留手工阈值。
- 有可控制部件时，服装选择会进入一层子菜单，其中包含服装对象和 Parts 菜单；没有可控制部件且只有一个已选对象时不会额外创建“变体/部件”层；如果存在多个已选 Base/Variant，仍保留服装组这一层并在其中放置对象选择项，但不创建 Parts 菜单。服装控件名称使用本地化的“启用 + 对象名”，普通一级服装菜单仍直接使用对象名。
- 主服装与混搭启用项使用 Toggle 持久写入离散 Int 值；Button 是松开后恢复的瞬时控件，不适合服装状态。独立部件参数模式的混搭槽位候选同样使用 Toggle，使再次点击当前候选可回到合法的 Off 值 0；共享模式的混搭部件项目复用普通 Parts 的 Bool Toggle。
- 普通部件和所有混搭槽位共用一个 `Parts Control` Layer 与 `Parts` State；独立参数模式由外层 `Simple1D` 选择 Normal/Mixer，再用 `DirectBlendTree` 和嵌套 `Simple1D BlendTree` 处理 Off/On 与候选选择，共享模式直接复用普通部件树。
- 混搭服装组激活 Clip 只负责根对象、变体和非槽位部件；槽位候选部件只由对应槽位子树负责，避免合并后同一属性被重复加权。
- 所有参数压缩选择域共用一个事件分发状态机 Layer；每个域仍有自己的状态、Driver 与 AnyState 条件，因此域间不会共享参数写入。
- 可视控制状态使用 Write Defaults On；纯参数压缩 Layer 使用 Write Defaults Off，避免 Driver 状态重置动画绑定。所有 AnyState Transition 都禁止过渡到当前状态自身；压缩 Encode/Decode 状态执行一次后回到无 Driver 的 Idle，若位仍未同步则从 Idle 重新检查，避免在当前状态内反复执行 Driver。Idle 不需要空白 AnimationClip。
- 共享容器中含其他独立服装时，每套服装回退到各自 Base 作为组根，菜单保留真实目录，选中服装时恢复必要祖先。菜单名称中的 `/` 按字面处理，但 Unity 动画绑定仍有路径分隔符限制；需动画控制的对象应避免 `/` 和同级重名。
- 重新生成会复用 `ACC_Menu` 根节点的展示属性，例如图标；因此可在首次生成后直接为 `ACC_Menu` 设置图标，后续生成不会丢失。旧子菜单控件会被清理，ACC 控制节点会直接在 `ACC_Menu` 下重建，参数声明位于同一 `ACC_Menu` 的 `ModularAvatarParameters` 中；旧菜单项的 `Parameter`、`Value`、子参数和菜单来源绝不会复用。


## 常见问题

### 为什么压缩后仍有本地 Int？

本地 Int 用于保持菜单和现有 Animator 的离散选择语义，不占同步 bit；真正同步的是 `Bits/*` Bool 参数。

### 为什么压缩会增加 Animator Layer？

所有选择域在一个事件分发状态机中完成本地编码和远端解码。每个 AnyState 转移均带有域专属参数和 bit 条件，状态只承担一次该域的 Driver 写入，不需要表示全部域的组合；预览和生成确认会显示压缩 Layer 数量及 Controller 总 Layer 数。

独立参数混搭的服装组激活、普通部件和所有混搭槽位共用一个 `Parts Control` Layer；其中使用 `DirectBlendTree` 叠加服装组激活 Clip 和槽位子树，槽位候选使用嵌套的 `Simple1D BlendTree`，不再为每个槽位创建独立 Layer。共享普通部件参数模式则在混搭入口激活基础服装组，直接复用普通部件树，不创建槽位参数。

### 什么时候不要启用压缩？

如果优先保证结构简单、便于调试，或项目已有足够同步参数预算，可以保持关闭。压缩主要用于同步参数较多，尤其是混搭槽位较多的 Avatar。

## Avatar 工作流的输入与摘要

- 参数前缀必须包含字母或数字，并在同一 Avatar 上保持唯一；
- 输出目录必须是 `Assets` 下的安全相对路径；
- 混搭必须同时启用部件控制；
- 服装对象数量必须在 VRChat `Int` 可表达范围内；
- 生成前的确认窗口显示新 Build 的 Controller 路径、保留旧资产的行为、参数成本与压缩结构；安装时通过 NDMF ParameterInfo 校验整个 Avatar 的256bit预算。


## 升级与验证

含空格、标点等字符的旧参数名及输出目录可能改变。更新后重新 Generate，并检查原有自定义参数引用；VRChat 保存的相关菜单选择可能重置。旧目录不会自动迁移或删除，确认无引用后再清理。

`UnityBox.AdvancedCostumeController.Core` 包含真实扫描、完整动画生成、模型、选择算法、命名/路径及组件引用升级。完整 Avatar 面板调用这一核心；普通 Controller 生成面板已移除。`Tests/Core/Editor` 覆盖规则、扫描、真实资产、真实 Animator 的 Parts 与两种 Mixer。Standalone Player 探针运行普通选择、Mixer 与返回选择序列。性能场景测量2/8/24套服装的资产生成与逐帧 Animator.Update，详见 [性能记录](../../../Docs/Performance.md)。

`UnityBox.AdvancedCostumeController.VRChat` 仅在真实 SDK Avatars >= 3.7 时启用，处理 Avatar 根识别和 Parameter Driver。完整 Avatar 编辑器、MA 扫描适配与`Tests/Editor` 的菜单、压缩、安装、预算、Undo/Redo及真实图标渲染用例还要求 SDK Base/Avatars >= 3.7.3 与 MA >= 1.18。MA 使用的双参数 `VRCConstraintSource` 构造函数从 SDK 3.7.3 才可用；3.7.0～3.7.2 不满足这条集成路径。Runtime 标记始终可用；SDK Base 存在时才实现其真实 `IEditorOnly`，没有替代 SDK 类型。

`Models`、`Scanner`、`AnimationBuilder`、`Localization` 和 `ChoiceParameterLayout` 的公开类型移到 Core；外部自定义 asmdef 如直接使用这些类型，需要添加 `UnityBox.AdvancedCostumeController.Core` 引用。Runtime MonoBehaviour 的类名、程序集、字段和已发布固定 `.meta` 保留；旧安装的随机 GUID 通过上述手动工具处理。已有 Avatar 项目继续保留 SDK/MA；移除普通 Controller 面板不会删除已有输出或 MA 组件。

在 Test Runner 的 EditMode 运行测试；VPM 安装时将本包名加入项目 manifest 的 `testables`。核心套件评估真实 Animator，Avatar 套件运行 MA 安装、预算和压缩参数流，图形套件读取实际渲染图标；各程序集与图形运行结果见[验证结果](../../../Docs/VerificationResults.json)。

批处理使用 `Generator.Execute(outfits, indexMap, defaultOutfit, false)` 执行同一完整安装流程。图形测试通过真实相机生成256×256红/绿变体PNG并读取像素，性能测试按预热和多次采样记录时延。执行结果与复现命令统一收录在 [测试指南](../../../Docs/Testing.md) 和 [性能记录](../../../Docs/Performance.md)。

## 参数冲突与恢复

Avatar 生成同时检查整 Avatar 的参数类型与256bit预算。其它控件已声明同名但不同类型的参数时，生成结果明确列出冲突名称，保留原安装与旧 Build，删除本次未完成的 Build；修改前缀或统一参数类型后再生成。

整 Avatar 冲突检查使用参数提供组件的归属，重映射后的参数名也参与检查。重新生成保留服装根上用户已有的同类型共享声明；旧版迁移只移除实际迁入菜单的声明，已有菜单中的同名项不会导致根上的用户声明被删除。
