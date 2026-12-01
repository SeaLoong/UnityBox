# Changelog

## [0.6.2] - 2026-12-01

- ACC 主面板可直接编辑当前对照记录的三个阈值，支持撤销、重做，确认输入后立即刷新实测判定。

## [0.6.1] - 2026-12-01

- 服装分类可绑定配色对照记录。生成时按实测下载包节省量、平均颜色误差和局部超差像素占比决定是否采用优化。任一条件未满足时沿用作者材质。

## [0.6.0] - 2026-11-30

- ACC 面板新增默认开启的「优化服装配色」。兼容选项可共用材质，或从作者主图生成染色遮罩。关闭后重新生成可恢复作者材质切换；已有分类保留保存的选择。
- 支持完整 lilToon 的不透明、裁切和透明模式（含描边、单遍及双遍透明），并能在仅颜色属性变化的单槽 Renderer 上保留原 Shader。兼容的 Thry 材质使用独立副本保存动画标记。
- 分类配置可记录菜单名称、图标、手工动画与穿搭预设的对应关系。重新生成时按实际保留的选项回填预设驱动值。
- 新增可选的 Windows D3D 图案块共享组件，可按构建后实际纹理复用 DXT5 底图、图案块和区域遮罩。

## [0.5.5] - 2026-11-20

### Changed

- 开启预览后，在变体 Inspector 更换、清空、添加或删除全局/精准规则会立即刷新场景，不必重复点击预览；空规则仍保留预览会话。
- Undo/Redo 会按撤销/重做后的规则实时重采样；修改非当前变体或多选规则不会抢走当前预览。更换本体、保存、分析/扫描/生成等安全边界仍会停止预览。
- 材质槽位菜单和自动填入的 Source 始终读取预览前的原始材质，不会把上一帧替换结果误存成 Source；每次刷新先还原再重新应用规则。

## [0.5.4] - 2026-11-20

### Added

- 材质变体 Inspector 增加场景材质预览；同一 Outfit Base 实例的其它变体显示“正在预览 xxx 变体”，可一键切换，本体 ACCOutfitMarker 显示状态和停止预览按钮。
- 预览独立于选择/Inspector 生命周期；切换前先还原，精准槽位覆盖与全局规则沿用生成器相同逻辑，不改写规则、材质资源或激活状态。
- 预览使用 Unity AnimationMode 临时属性，停止、保存、Undo/Redo、切换播放模式与脚本重载时恢复原材质；分析、刷新、扫描和生成前先停止预览。不抢占其它工具的动画预览。

## [0.5.3] - 2026-11-08

### Changed

- 组件升级改为 `Tools/UnityBox/Advanced Costume Controller/Upgrade Component References`：一次确认后自动扫描整个 Assets、备份并修复能确定身份的三种 ACC 标记，Console 显示报告；无需选择资源、打开恢复面板或逐 GUID 指定类型。
- Part Group 通过完整 schema、有效 Mode 与已核实的 Outfit/Prefab 来源识别，再关联同旧 GUID 的引用；未知及其它类型保持原状，已识别类型的重复组件保留并报告。
- 显式升级针对相关资源暂时卸载干净且已保存的 Scene/Prefab Stage，完成后恢复；dirty、未命名场景与它们的依赖保留并跳过，不自动保存。
- 主面板统一为 `Tools/UnityBox/Advanced Costume Controller/Open`，一次完成 Avatar 动画、菜单、参数和 FX 安装；缺少 SDK/MA 时提示安装依赖。
- 移除普通 Controller 生成面板、Unity Assets 菜单与输出选项。保留底层动画算法、原 Avatar 配置和已有生成资产。

## [0.5.2] - 2026-11-07（历史发布）

### Component references

- 组件恢复随 ACC 正常更新交付，编译在原 Unity-only Core Editor 程序集中，只处理三种 ACC 标记。
- Project 资源入口：`Assets/UnityBox/Advanced Costume Controller/Repair Component References`，打开时带入当前选择；一次手动执行整批，无逐项确认。
- ACC Part Group 的 Mode/GroupName 弱候选按旧 GUID 选择一次类型；重复组件、打开资源和未保存编辑依赖报告跳过。
- 本包批次备份位于 `UserSettings/UnityBox/AdvancedCostumeController/ComponentReferenceMigration/<id>/Assets/...`，原 Tools 窗口入口和生产组件身份保持。

## [0.5.1] - 2026-11-07（历史发布）

### Fixed

- 打开材质变体 Inspector 不再触发延迟初始化；选择外部来源只更新 Editor 临时状态，显式应用/分析/刷新才写入并支持 Undo。
- 材质槽位暂时无效时保留原存储值；PartGroup 切换到 Exclude 时保留 GroupName。
- 三种 Runtime 标记的类名、程序集、字段与已发布固定 GUID 保持不变。

### Component references

- 0.4.13 旧 ZIP 缺少 metadata 的随机 GUID 由独立 Component References 工具处理；选资源后一次手动批量迁移，无启动/导入触发和逐项确认。
- 全八插件引用矩阵与当前操作见仓库 `Docs/ComponentReferences.md`；真实升级及源字段保全记录见 `Docs/Verification/ComponentReferences/README.md`。

## [0.5.0] - 2026-11-05

以下条目保留 0.5.0 发布时的行为；当前使用方式以 README 和使用手册为准。

### Runtime, generation and performance iteration

- 生成时识别整个 Avatar 中与 ACC 同名但类型不同的表达式参数，包括重映射名称；冲突列出具体参数名，并完整恢复原菜单、Controller 与资产引用。
- 旧版参数迁移只从来源移除实际迁入菜单的声明，保留服装根上的用户共享参数；目的菜单已有同名项时不会再静默删除来源声明。

- Avatar 生成改为每次写入独立 Build，Controller、Clip 与图标共同保留；重新生成支持完整菜单和 Controller 引用的 Undo/Redo。
- 安装按整个 Avatar 的 NDMF 参数查询校验256bit预算，超额时撤回场景并清理当前 Build。
- 生成层显式设置独立同步索引，普通 Unity 的 Parts、共享 Mixer 和独立 Mixer 以真实 Animator 和 Standalone Player 参数序列运行。
- 生成前的动画目标名称检查使用一次层级遍历和哈希集合，消除同级对象重复遍历。
- 增加2/8/24套服装的资产持久化及 Animator.Update 测量，以及256×256材质变体图标渲染与像素回归。
- 编辑器组件创建直接使用 Unity Undo.AddComponent，统一用户操作对应的 Undo 记录。

### Fixed

- 多套服装共享容器时以各自 Base 保持身份，保留真实菜单目录并启用所需祖先，避免去重遗漏、路径合并和选中服装不可见。
- 独立 Mixer 使用当前预览的部件选择/临时分组，排除未选版本及零候选槽位；同显示名部件保留独立菜单项。
- 参数和生成资产清理名称后使用稳定哈希区分，避免空格、标点造成覆盖。
- 材质变体转换先检查匹配槽位，没有匹配时保留来源对象。

### Changed

- 将完整 Scanner、Models、AnimationBuilder、Localization 和选择算法迁入 SDK/MA 独立 Core。新增普通 Unity 扫描/生成窗口，实际生成切换、Parts、两类 Mixer 与材质曲线；Avatar 生成继续调用同一核心。无 SDK 时明确拒绝网络压缩。
- SDK Descriptor 与 Parameter Driver、MA 扫描/菜单/安装各自留在真实可选适配器；Runtime 标记保持原路径/GUID，无 SDK 可用，有 SDK 时实现真实 `IEditorOnly`。包不再强制安装 SDK/MA，Avatar 工作流需另行安装。
- Core 覆盖规则、扫描、实际生成和真实 Animator；SDK/MA 集成覆盖菜单、参数、Undo、编码/解码和图标。公开模型、Scanner、AnimationBuilder 等移至 Core，自定义 asmdef 需要相应引用。

- 最低 Modular Avatar 版本修正为 1.18.0，以匹配现用 API。
- MA 集成要求 SDK Base/Avatars >= 3.7.3，以匹配 `VRCConstraintSource(Transform, float)`；独立 SDK 适配器仍支持 3.7.0。
- 文档同步扫描、独立 Build 输出、混搭选择值、材质转换和升级步骤；集成用例使用真实 SDK/MA。
- 含被清理字符的旧参数名或输出目录可能改变，需重新生成并检查保存值和旧引用。

## [0.4.13] - 2026-08-08

### Fixed

- 修复自动生成菜单图标时强制启用所有部件的问题；现在会按照服装默认 `activeSelf` 状态拍摄，仅包含默认启用的部件。

## [0.4.12] - 2026-08-08

### Fixed

- 修复未启用部件控制但存在多个已选 Base/Variant 时菜单层级被扁平化的问题；现在仍会保留服装组菜单层，仅省略 Parts 子菜单。

## [0.4.11] - 2026-08-08

### Fixed

- 修复服装容器直接包含共享骨架、而本体和各变体作为子对象的层级识别问题；当本体或材质变体存在 ACC 显式归属标记时，ACC 会优先以标记组成服装组，正确使用容器作为 `OutfitObject`，并避免把容器误识别为其他服装的变体。
- 强化 ACC 显式结构对 `MA Outfit Root`、`MA Merge Armature` 和自动 Mesh 识别的优先级；带有 ACC 归属声明的本体可从父级共享骨架获取 `ArmatureObject`。

## [0.4.10] - 2026-08-06

### Fixed

- 修复仅依赖 `MA Merge Armature` 识别时把骨架对象或上层组织容器误当成 `OutfitBase` 的问题；现在会使用骨架所属的服装父节点，并保留正确的 `ArmatureObject` 归属。
- 修复 `Costumes Root` 直下服装的同级变体无法被识别的问题；同时避免在补全 `MA Merge Armature` 时重复添加已有组件。

## [0.4.9] - 2026-08-05

### Changed

- 优化 ACC 中文文案与术语：用户可见自然语言统一使用“混搭”和“对象”，保留必要的英文产品名、API 和参数路径。
- 明确服装识别优先级：`ACCOutfitMarker` 优先于 `MA Outfit Root`、`MA Merge Armature` 和自动骨架识别。

### Fixed

- 支持 `MA Outfit Root.armatureRoot` 作为服装骨架归属，并强化 `MA Merge Armature` 的归属判断，减少骨架未识别和子对象误判为变体。
- 默认服装输入和生成摘要的中文描述与新的“第一个启用对象所属服装”规则保持一致。

## [0.4.8] - 2026-08-05

### Added

- Custom Mixer 新增默认关闭的“使用独立部件参数”选项。关闭时 Mixer 复用普通部件 Bool 参数，不再生成额外的 Mixer 槽位参数；开启时保留本体/变体候选槽位选择和原有参数压缩行为。
- 共享部件菜单现在使用 Parts 默认图标；拥有多个已选对象的服装组会在服装组菜单内与该菜单同级使用一个整体变体选择域选择 Base/Variant，且遵循参数压缩设置；只有一个对象时不生成该参数。
- 默认服装预览现在显示服装组和对象/变体；未指定默认对象时使用第一个启用的 GameObject 所属服装。
- 支持 `MA Outfit Root` 作为服装识别信号，并强化已有 `MA Merge Armature` 的归属判断，避免骨架分支未识别或嵌套子对象误判为变体。

### Changed

- 合并 `Parts Control` 的 Normal/Mixer 状态为单一 `Parts` State；独立参数模式使用主服装参数外层 `Simple1D` 选择普通部件树或 Mixer 部件树，共享参数模式直接复用普通部件树。

### Fixed

- 修复共享 Mixer 的变体项目误生成在 `Shared Parts` 菜单内部的问题；变体现在与 `Shared Parts` 同级，后者只包含部件控制项。
- 修复独立 Mixer 中同名变体复用同一菜单节点，以及展示属性/图标稳定键未区分实际唯一节点的问题。
- 修复没有可控制部件的服装仍生成额外“变体/部件”菜单层的问题；移出 `Costumes Root` 的默认服装输入现在会自动清空。
- 默认服装未指定或指定对象未启用时，现在使用第一个启用的 GameObject 所属服装；生成摘要同时显示服装组、对象/变体和来源。

## [0.4.7] - 2026-08-05

### Fixed

- 修复参数压缩层允许 AnyState 过渡到当前 Encode/Decode 状态自身，导致 Parameter Driver 反复执行的问题。压缩状态现在执行一次后返回无 Driver 的 Idle，再按需重新检查；不再依赖自循环或空白 AnimationClip。

## [0.4.6] - 2026-08-04

### Changed

- 移除材质变体 Inspector 的规则摘要和外部来源辅助提示，保留必要的操作与错误反馈。
- 手动刷新、拖入来源分析和菜单转换统一使用相同的完整材质列表与替换分析逻辑。

## [0.4.5] - 2026-08-03

### Added

- 材质变体 Inspector 支持拖入外部 GameObject 或 Prefab 作为只读材质来源，并将分析结果应用到当前组件；已清空的变体也可重新分析。
- 精准覆盖的材质槽位改为按目标 Renderer 材质列表选择的下拉框。

### Changed

- 变体转换会先完全解压来源，再生成规则并清理来源的其他组件和子对象；同级本体识别按层级顺序取第一个符合条件的对象。
- 分离“刷新本体材质”和“分析当前对象”，精简材质变体 Inspector 文案与操作区。

### Fixed

- 修复已转换且层级为空时无法刷新 Outfit Base 材质的问题；无匹配槽位的外部分析不会清空已有规则。

## [0.4.4] - 2026-08-03

### Changed

- 保存预览分组现在按部件勾选状态写入 `Group` 或 `Exclude` Marker；刷新预览、切换服装根节点、窗口重新启用和保存分组前会提示未保存的临时编辑。
- 预览中的服装对象和部件改为按 Hierarchy 实际顺序显示；点击名称可选中、Ping 并定位对应的场景对象。
- 修复预览定位偶发使用旧选择边界的问题；现在按对象及其子 Renderer 的世界 Bounds 显式聚焦 Scene 视图。
- 优化服装/变体图标取景：使用当前 ACC 所有拍摄目标的联合 Bounds 作为统一中心和尺度，局部用途（如发型）不再按整个人物中心拍摄。
- Exclude 部件在启用部件控制时可重新勾选并保存为 Group，默认分组名为对象名；关闭部件控制时仍显示禁用占位。

## [0.4.3] - 2026-08-02

### Fixed

- 修复 ACC 标记组件 Inspector 的 Undo 可能与刚添加组件合并的问题；修改 `ACCPartGroupMarker` 的 `Mode` 或 `Group Name` 后，Undo 会先恢复字段，不会直接回退到组件不存在。
- 修复材质变体转换、自动分析、预览分组持久化和生成过程中的组件修改没有统一 Undo 边界的问题；备用 `AddComponent` 路径现在也会注册 Undo。
- 修复生成或持久化分组异常时 Undo group 未收口的问题；普通服装嵌套菜单父级也会使用稳定语义键恢复展示属性。
- 修复图标、Mixer 菜单项和 Merge Animator 在 Prefab 实例上的修改未登记覆盖的问题。
- 修复普通服装嵌套父级菜单展示属性在跨语言重新生成时无法稳定恢复的问题。

### Changed

- 统一三个 ACC 组件、批量编辑和自动分析的 Undo/Redo 行为；同一次用户操作会合并为一个可理解的 Undo 记录。
- ACC 组件 Inspector 文档补充字段编辑、组件创建、自动初始化和生成资产清理的 Undo 范围说明。
- 预览界面为只读和 Exclude 部件补充禁用勾选框占位，保持部件名称、来源和分组列对齐。
- 统一菜单入口文档为 `GameObject > AdvancedCostumeController`，并更新开发结构、Prefab 覆盖和生成清理说明。

## [0.4.2] - 2026-08-02

### Added

- 默认服装现在可以直接指定 Outfit Base、对象变体或材质变体；指定的已选变体会作为普通服装和 Mixer 的初始选择。
- 参数占用预览和生成摘要现在显示同步 `Int/Bool` 数量及 `Int × 8 + Bool × 1` 的计算式；本地 `Int/Bool/Float` 参数会单独标注且不计入同步预算。

### Changed

- ACC 主窗口改为紧凑的两行参数摘要：第一行显示动画层和非零同步分类，第二行在启用压缩时显示各分类的 `本地 Int → 同步 Bool`，并在存在 local-only 参数时显示 `Int + Bool + Float`；全 0 时显示无同步参数占用。部件预览为同名分组复用文本颜色、为自动部件分别分配文本颜色；材质变体、服装标记和部件标记 Inspector 增加摘要、折叠列表与配置状态提示。
- 编辑器窗口标题、状态日志和新增 UI 提示统一跟随 ACC 的中英文语言设置。

## [0.4.1] - 2026-08-02

### Added

- ACC 面板新增“自动生成菜单图标”；生成时在隐藏 Preview Scene 中离线拍摄 256×256 透明 PNG，并为服装、变体、部件和 Mixer 菜单项赋图标。
- 图标渲染支持自动 Renderer 隔离、Bounds 取景、材质变体预览，以及父级子菜单继承首个后代图标。

### Changed

- 单一固定主服装选择在未压缩模式下也改为 local-only，不再占用 8 bit 同步 Int。
- 生成目录改为 `{OutputFolder}/{SceneName}/{AvatarName}/{ParameterPrefix}`；Root Menu Name 不再参与路径，避免 `Costumes/Costumes`。
- 图标拍摄改为克隆完整 Avatar，保留外部骨骼引用；服装/变体使用共享 Bounds 与 Avatar 朝向统一构图，部件/分组仅显示自身控制对象并独立特写。
- 图标拍摄改为保留原始 SkinnedMeshRenderer，通过专用 Layer 与 Camera.cullingMask 隔离目标并直接 Camera.Render；移除 BakeMesh 静态网格路径，避免补偿性服装 Transform 导致错位或透明图标。
- 部件菜单/部件控制项与根菜单新增仅缺省时写入的 ACC 预置图标；透明拍摄结果也会保存；Mixer 入口改为拍摄所有服装组启用时的组合图标。
- 普通服装子菜单项改为直接使用服装对象名，不再添加“启用 / Enable”前缀；该前缀仅保留给 Mixer 启用入口。
- 部件控制项改为独立拍摄其控制对象，不再使用 Parts 文件夹图标；Mixer 每种部件/分组使用一个候选参数，本体/变体作为候选，材质变体随候选切换材质。
- 两值主服装切换、普通部件和无变体 Mixer 槽位的表达式参数优化为 Bool；多值 Mixer 槽位继续使用 Int，启用压缩后编码为 Bool 位。
- 正常模式的 `Parts/部件` 文件夹保留 `OutlineBlank2`；部件子项不因关闭自动图标而被补预置图标。
- 关闭自动图标时不再给正常模式部件子项或 Mixer 部件候选补 `OutlineBlank2`；该预置仅用于 Parts 文件夹。
- 修复 Mixer 图标：部件项现在独立拍摄实际部件；每个服装组文件夹和版本项使用明确目标；连续拍摄不同材质变体前会恢复原始材质，避免所有变体图标变成同一套。
- 修复关闭自动图标后重新生成会删除 `MenuIcons` 资产的问题；现在仅清理 Controller/Animations，已有菜单图标会继续保留。
- 修复从 Custom Mixer 切回普通服装后，有变体服装的共同父节点仍保持 inactive，导致服装子对象无法显示的问题；普通切换动画现在会显式恢复选中服装组根节点。
- 修复 Mixer 变体部件因不同包装层级或名称格式化导致候选槽位匹配失败的问题；同名部件现在会正确映射到 B1/B2 的对应候选，且每个服装组只生成一份激活动画。
- 修复 Mixer 部件候选动画误写整套材质曲线的问题；材质变体现在只作用于当前部件槽位，开启一个部件不会再重染整套服装。
- 修复有材质变体的服装在 Mixer 中部件候选不稳定的问题；材质变体继续作为候选参与槽位选择，但其材质替换按当前部件范围应用。
- 新建 `ACC Variant Material Override` 后会自动执行一次材质对照并刷新 Inspector；已有非空用户规则不会被该初始化流程覆盖。

## [0.4.0] - 2026-08-01

### Added

- 材质变体新增精准 Renderer 材质槽位覆盖；全局 `Source → Replacement` 快捷规则继续保留，精准规则优先。
- 材质变体 Inspector 支持自动对照 Outfit Base 与完整变体预制件，只生成实际材质差异槽位。
- 新增 **GameObject > AdvancedCostumeController > 转换成服装变体**，支持通过本体和完整预制件一键生成材质变体配置。
- ACC 预览中的临时分组可在确认预览后持久化为 `ACCPartGroupMarker`。

### Changed

- 材质变体 Inspector 改为默认展开的本地化卡片布局；刷新、分析、转换与持久化分组均支持 Undo/Redo。
- 只有一个固定服装选择且未启用 Mixer 时，主选择参数改为 local-only；无论是否启用参数压缩均不占用同步 bit。

## [0.3.25] - 2026-07-30

### Fixed

- 修复参数压缩层将本地编码和全局解码 Driver 放在同一状态的问题；现在以无 Driver 的 `Idle` 状态启动，并仅在 `IsLocal=false` 时进入解码状态，避免加载或本地初始化时错误改写选择参数。

## [0.3.24] - 2026-07-30

### Changed

- 优化嵌套服装菜单名称：启用部件控制或存在变体时，服装选择项按当前语言显示为“启用 + 对象名”或 `Enable + ObjectName`；Mixer 启用项显示为“启用混搭”或 `Enable Custom Mix`，自定义 Mixer 名称也会参与显示。

## [0.3.23] - 2026-07-30

### Fixed

- 修复主服装和 Mixer Enable 使用 VRChat `Button` 导致松开菜单后参数恢复、服装只能在按住期间生效的问题；现在改用持久的 `Toggle`。

## [0.3.22] - 2026-07-30

### Fixed

- 修复复用 `ACC_Menu` 时保留同名菜单项 `Parameter`、`Value`、子参数或外部菜单源的问题。现在只复用菜单根的展示属性；控制字段和 ACC 子菜单会直接在 `ACC_Menu` 下重建。
- ACC 创建的菜单、Animator 和参数组件统一保留在 `ACC_Menu`；仅按精确 ACC 参数名清理旧声明，保留无关手工 MA 参数。移除错误引入的 `__ACC_Generated_Menu` 与 `__ACC_Generated_Parameters` 层级节点，并在下次生成时自动迁移已有节点。

### Added

- 扫描器支持将服装骨架分支中的 `MA Merge Armature` 作为明确的服装识别信号。原有骨架识别命中但未配置该组件时，确认生成后会直接调用 MA `Setup Outfit`，避免复制或落后于 MA 的实现逻辑。
- `ACC_Menu` 会保留图标等展示属性；用户可在首次生成后自行设置图标，后续重新生成不会覆盖它们。
- 重新生成会保留 ACC 子菜单项的图标和自定义 Label；对象/部件的默认名称仍会随当前层级名称更新，旧 Parameter、Value 等控制数据不会复用。
- 除根菜单外，生成菜单项默认使用空 Label 并直接显示自身 GameObject 名称；Mixer、Parts、Enable 与槽位名称不再通过硬编码本地化 Label 覆盖对象名。
- Custom Mixer Name 现在直接作为 Mixer 节点对象名；窗口提示和生成摘要明确显示该节点名，而非误导为固定的菜单 Label。
- Parts、默认 Mixer 与 Enable 节点改为直接使用当前编辑器语言的对象名（部件/混搭/启用或 Parts/Custom Mix/Enable）；语言切换后仍能保留这些节点的自定义 Label 与图标。
- 修复 3 个及以上离散选择值时 Unity 自动重算 `Simple1D BlendTree` 阈值，造成中间服装或 Mixer 候选无法切换的问题；ACC 现在保留所有手工离散阈值。
- 主服装、Mixer Enable 和 Mixer 槽位候选改用 Button 写入共享离散参数，避免多个 Toggle 相互取消时将选择值回写为 0。
- 修复进入 Mixer 后服装全消失：默认服装组及默认对象会保持激活；默认服装的 Mixer 槽位默认值与普通 Parts 的初始 On/Off 状态一致。
- MA `Setup Outfit` 无法处理服装或未实际创建 Merge Armature 时，使用与当前 MA 默认配置一致的最小兜底，并输出 Warning。
- 主服装与 Mixer Enable 保持 Button 互斥选择；Mixer 槽位候选改为 Toggle，使点击已选候选可回到槽位 Off 值 0。
- 所有压缩选择域共用一个事件分发 Animator Layer。每域仍保留独立状态、Driver 与精确 AnyState 条件，减少 Layer 数但不减少同步域或转换条件。

## [0.3.15] - 2026-07-29

### Fixed

- 修复主服装与 Mixer 槽位的 `Int` Animator 参数被作为 BlendTree 权重读取时，VRCFury 会替换为 Controller 首个 Float 参数的问题；选择值现在在 Animator 内部使用 Float，避免被替换为 Modular Avatar 的 `__MA/Internal/MMDNotActive`。
- 不再复用 Unity 默认 `Base Layer` 作为 ACC 首层，避免首层特殊语义与 MA MMD Relay 的层序处理影响服装树。
- 修复将多个参数压缩选择域错误置于同一状态机的问题；每个选择域现在有独立的合并编码/解码 Layer，可独立同步。
- Mixer 服装组激活不再直接以槽位选择编号作为 Direct BlendTree 权重，改为 $0/1$ 门控，避免候选编号大于 1 时产生过量权重。
- 重新生成时会同步更新已存在 MA 参数的 `syncType`，避免旧生成配置保留过期参数类型。

## [0.3.14] - 2026-07-28

### Fixed

- 修复 AAO 合并 `Parts Control` 后 Custom Mixer 候选部件可能被错误加权的问题：服装组激活 Clip 不再写入 Mixer 槽位候选部件，候选部件只由对应的 Simple1D 槽位子树控制。
- 修复服装本体直接位于 CostumesRoot 下且存在同级网格时，根结点本身被识别为服装（OutfitObject 取到根结点）的问题；根结点一级不再做父级变体分组。
- 确认 `__MA/Internal/MMDNotActive` 属于 Modular Avatar 的 MMD Relay 内部参数；后续 0.3.15 修复了旧 ACC BlendTree 使用 Int 权重时被构建器误替换为该参数的问题。

## [0.3.13] - 2026-07-28

### Changed

- 将主服装切换和 Mixer 槽位候选全部改为 `Simple1D BlendTree`。
- 普通部件、Mixer 槽位和 Mixer 服装组激活统一到一个 `Parts Control` Layer。
- 所有参数压缩域共用一个根 StateMachine Layer，并增加值/位变化保护，减少重复 Transition。
- 生成状态统一使用 Write Defaults On，AnyState Transition 禁止过渡到自身；首个 ACC Layer 复用 Base Layer。
- 修复 Custom Mixer 激活 Clip 与槽位候选子树重复写入候选部件 `m_IsActive`，避免 AAO 合并 DirectBlendTree 后候选部件被错误加权。

## [0.3.12] - 2026-07-28

### Changed

- 将所有参数压缩选择域合并到一个共享 Animator Layer。
- 将普通部件和所有 Custom Mixer 槽位合并到一个 `Parts Control` Layer。
- 移除独立 `Parts Init` Layer，普通部件通过嵌套 `Simple1D BlendTree` 同时处理 Off/On 状态。
- 复用 Animator 必须存在的 Base Layer 作为首个 ACC Layer，不再留下空 Base Layer。
- 所有生成状态启用 Write Defaults，并禁止 AnyState Transition 过渡到自身。
- 生成摘要现在显示真实的压缩选择域数量、共享压缩 Layer 数量和 Controller 总 Layer 数。
- 将 Mixer 服装组激活进一步并入统一 `Parts Control` Layer，避免额外的 Mixer 激活 Layer。

## [0.3.11] - 2026-07-27

### Changed

- 参数压缩选项移动到混搭模式下方；参数预算改为直接显示各类别的最终 bit 总数。
- 合并参数压缩的编码层和解码层，每个有效选择域只新增一个 Animator Layer。
- Mixer 使用连续的服装数量作为入口值，不再使用固定的 `CustomMixerIndex`。
- 补充完整中文 README、组件帮助链接和 Runtime 组件双语 Tooltip。
- 统一服装标记 Inspector 中自动、持久分组、临时分组和排除状态的说明。
- 优化 Custom Mixer：入口默认关闭所有服装组，仅在该组至少一个部件槽位被选择时激活对应服装根对象和变体。
- 将 Custom Mixer 的服装组激活 Layer 合并为一个 `Direct BlendTree` Layer，减少按服装组重复创建的 Layer。
- 将主服装切换和 Mixer 槽位候选切换改为 `Simple1D BlendTree`，减少状态和 Transition 数量。

## [0.3.7] - 2026-07-26

### Fixed

- 生成菜单时，若父路径上已存在 `ModularAvatarMenuInstaller`，也会跳过挂载，避免嵌套 Modular Avatar 层级下产生重复 Installer。

## [0.3.6] - 2026-07-26

### Fixed

- 生成菜单时若根节点已存在 `ModularAvatarMenuInstaller`，将直接复用现有组件，不再重复创建并覆盖。

## [0.3.2] - 2026-07-26

### Added

- 新增 `ACCPartGroupMarker`，支持以持久化 Group Name 将任意部件或容器组合为一个开关控制项。
- `ACCPartGroupMarker` 新增 `Exclude` 模式，可显式排除不应由 ACC 控制的部件。
- `ACCOutfitMarker` 新增持久化自动部件菜单名称格式化，支持移除统一前缀/后缀及正则替换和 Inspector 预览。
- Outfit、Part Group、Material Variant 组件新增与 ACC 主窗口一致的 Auto 中英 Inspector 界面。

## [0.3.1] - 2026-07-26

### Added

- 新增 `ACCOutfitMarker`，支持将任意对象显式识别为服装根，包括没有独立骨架或网格的原版服装容器。

## [0.3.0] - 2026-07-26

### Added

- 生成菜单根节点会添加 `ModularAvatarMenuInstaller`。
- 新增 `ACCVariantMaterialOverride`，支持为对象变体或无 Mesh 材质变体生成材质替换曲线。
- 新增部件分组、Custom Mixer 部件隔离和 Auto / English / 中文编辑器界面语言。

### Changed

- 服装扫描改为基于骨架与网格结构，不再使用 Ignore Names 名称过滤。
- `Parameter Prefix` 现同时作为主服装 Int 参数、Animator Layer 和生成资产的唯一命名空间。
- 生成资产输出改为按 Avatar 与 Parameter Prefix 隔离，并在重新生成当前命名空间时清理旧资产。
- Custom Mixer 现在要求启用 Parts Control，且进入混搭时显式激活服装本体。
- 材质替换曲线合并进服装与 Mixer 变体切换 Clip，不再创建单独材质 Layer。
- 修复仅勾选变体时主参数默认值与 Animator 默认状态不一致的问题。
- 修复层级中同名 Mixer 变体组的 Layer / AnimationClip 命名冲突。
- 输出目录现仅接受安全的 `Assets/...` 相对路径，防止生成清理越界。
- 拒绝不含字母或数字的 Parameter Prefix，以及空的 Custom Mixer Name。
- 修复对象名称含 `/` 时菜单节点在重新生成中被误当作层级路径的问题。

## [0.2.1] - 2026-06-16

### Changed

- 当时不再生成 `ModularAvatarMenuInstaller` 组件（已在 0.3.0 恢复）
- 生成的 Animator Controller 文件名改为跟随服装根对象名称
- 参数前缀默认改为跟随服装根对象名称
- 服装切换参数名默认改为跟随服装根对象名称

## [0.2.0] - 2026-02-23

### Added

- 生成路径自动追加当前 Avatar 名称作为子目录，防止切换不同 Avatar 生成时互相覆盖

## [0.1.1] - 2026-02-23

### Fixed

- 修复服装变体未能正确识别的问题：移除 `Scanner.FindOutfits` 中对兄弟节点的 `HasMeshChild` 额外检查，恢复与原始实现一致的变体检测逻辑。深层嵌套 Mesh 的变体现在可以被正确发现。

## [0.1.0] - Initial Release

### Added

- 从 CostumesRoot 层级结构自动扫描服装、变体和部件
- 编辑器窗口预览与勾选控制
- 自动生成 Modular Avatar 菜单和 Animator Controller
- 部件独立开关控制（Parts Control）
- 混搭模式（Custom Mixer）
- 默认服装自动识别（按关键词匹配）
- 忽略名称过滤
